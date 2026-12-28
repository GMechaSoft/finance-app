import {
    ChangeDetectionStrategy,
    Component,
    computed,
    DestroyRef,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorMessage, fieldError } from '../../core/errors';
import {
    ACCOUNT_TYPE,
    formatDate,
    optionalText,
    options,
    SCHEDULED_KIND,
    todayIso,
} from '../../core/format';
import { Account, AccountType, ScheduledMovement, ScheduledMovementKind } from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { CategoriesAndConcepts } from '../../services/classification';
import { ScheduledMovements } from '../../services/scheduled-movements';
import { ClassificationFields } from '../accounts/classification-fields';

/**
 * Creates a scheduled movement, or changes a pending one. Its accounts are optional: they can be chosen when it is
 * marked done.
 */
@Component({
    selector: 'app-scheduled-form',
    imports: [ClassificationFields, ReactiveFormsModule],
    templateUrl: './scheduled-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduledForm implements OnInit {
    private readonly service = inject(ScheduledMovements);
    private readonly fb = inject(FormBuilder);
    private readonly destroyRef = inject(DestroyRef);

    /** Every account of the user. */
    readonly accounts = input.required<Account[]>();
    readonly classification = input.required<CategoriesAndConcepts>();
    /** Plan to change; `null` for a new one. Read once: create the component again for another one. */
    readonly plan = input<ScheduledMovement | null>(null);
    /**
     * Account the new plan is made from: it comes chosen and cannot be changed. A card or a loan starts as the
     * destination of a transfer (a payment); any other account is the one of the movement, or its origin.
     */
    readonly fromAccount = input<Account | null>(null);
    /** Day a new plan starts on; today when it is missing. */
    readonly defaultDate = input<string | null>(null);
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    protected readonly form = this.fb.group({
        kind: this.fb.nonNullable.control<ScheduledMovementKind>(ScheduledMovementKind.Expense),
        amount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        date: this.fb.nonNullable.control(todayIso(), Validators.required),
        isEstimate: this.fb.nonNullable.control(false),
        isPreviousMonth: this.fb.nonNullable.control(false),
        accountId: this.fb.control<string | null>(null),
        destinationAccountId: this.fb.control<string | null>(null),
        categoryId: this.fb.control<string | null>(null),
        conceptId: this.fb.control<string | null>(null),
        comment: this.fb.nonNullable.control('', Validators.maxLength(500)),
    });
    private readonly kind = toSignal(this.form.controls.kind.valueChanges, {
        initialValue: this.form.controls.kind.value,
    });
    protected readonly isTransfer = computed(() => this.kind() === ScheduledMovementKind.Transfer);
    protected readonly accountLabel = computed(() => {
        switch (this.kind()) {
            case ScheduledMovementKind.Income:
                return 'Cuenta donde entra';
            case ScheduledMovementKind.Transfer:
                return 'Cuenta de origen';
            default:
                return 'Cuenta de donde sale';
        }
    });
    /** Names may repeat, so the type tells them apart. */
    protected readonly accountOptions = computed(() =>
        this.accounts().map((a) => ({ id: a.id, label: `${a.name} · ${ACCOUNT_TYPE[a.type]}` })),
    );
    protected readonly kinds = options(SCHEDULED_KIND);
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;

    protected heading(): string {
        const plan = this.plan();
        if (plan === null) return 'Programar movimiento';
        const detail = [formatDate(plan.date), plan.comment].filter((part) => part !== null);
        return `Cambiar movimiento programado: ${detail.join(' · ')}`;
    }

    ngOnInit(): void {
        const plan = this.plan();
        if (plan !== null) {
            this.form.reset({ ...plan, comment: plan.comment ?? '' });
            return;
        }
        const date = this.defaultDate();
        if (date !== null) this.form.controls.date.setValue(date);
        const account = this.fromAccount();
        if (account === null) return;
        const isLiability =
            account.type === AccountType.Credit || account.type === AccountType.Debt;
        if (isLiability) this.form.controls.kind.setValue(ScheduledMovementKind.Transfer);
        this.lockAccount(account.id, isLiability);
        this.form.controls.kind.valueChanges
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(() => this.lockAccount(account.id, isLiability));
    }

    /** Puts the account in the field it has for the chosen kind and disables it; the other one stays free. */
    private lockAccount(id: string, isLiability: boolean): void {
        const { kind, accountId, destinationAccountId } = this.form.controls;
        const isDestination = isLiability && kind.value === ScheduledMovementKind.Transfer;
        const [locked, free] = isDestination
            ? [destinationAccountId, accountId]
            : [accountId, destinationAccountId];
        free.enable();
        if (free.value === id) free.setValue(null);
        locked.setValue(id);
        locked.disable();
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { amount, comment, destinationAccountId, ...rest } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (amount === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.service
            .save(
                {
                    ...rest,
                    amount,
                    comment: optionalText(comment),
                    // Only a transfer has a destination.
                    destinationAccountId: this.isTransfer() ? destinationAccountId : null,
                },
                this.plan()?.id,
            )
            .subscribe({
                next: () => this.saved.emit(),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.submitting.set(false);
                },
            });
    }
}
