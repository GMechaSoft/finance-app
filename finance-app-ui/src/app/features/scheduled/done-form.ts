import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorMessage, fieldError } from '../../core/errors';
import { ACCOUNT_TYPE, formatDate, SCHEDULED_KIND, todayIso } from '../../core/format';
import { Account, ScheduledMovement, ScheduledMovementKind } from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { ScheduledMovements } from '../../services/scheduled-movements';

/**
 * Marks a plan done with the real values: the amount and the date may differ from the planned ones, and the
 * accounts must be chosen if the plan does not have them yet. Its category, concept and comment go to the movement.
 */
@Component({
    selector: 'app-done-form',
    imports: [ReactiveFormsModule],
    templateUrl: './done-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DoneForm implements OnInit {
    private readonly service = inject(ScheduledMovements);
    private readonly fb = inject(FormBuilder);

    readonly plan = input.required<ScheduledMovement>();
    /** Every account of the user. */
    readonly accounts = input.required<Account[]>();
    /** The movement was stored, so a balance changed. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    protected readonly form = this.fb.group({
        amount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        date: this.fb.nonNullable.control(todayIso(), Validators.required),
        accountId: this.fb.control<string | null>(null, Validators.required),
        destinationAccountId: this.fb.control<string | null>(null),
    });
    protected readonly isTransfer = computed(
        () => this.plan().kind === ScheduledMovementKind.Transfer,
    );
    protected readonly accountLabel = computed(() => {
        switch (this.plan().kind) {
            case ScheduledMovementKind.Income:
                return 'Cuenta donde entró';
            case ScheduledMovementKind.Transfer:
                return 'Cuenta de origen';
            default:
                return 'Cuenta de donde salió';
        }
    });
    protected readonly accountOptions = computed(() =>
        this.accounts().map((a) => ({ id: a.id, label: `${a.name} · ${ACCOUNT_TYPE[a.type]}` })),
    );
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;

    protected heading(): string {
        const plan = this.plan();
        const detail = [SCHEDULED_KIND[plan.kind], formatDate(plan.date), plan.comment].filter(
            (part) => part !== null,
        );
        return `Marcar como efectuado: ${detail.join(' · ')}`;
    }

    ngOnInit(): void {
        const plan = this.plan();
        this.form.patchValue({
            amount: plan.amount,
            accountId: plan.accountId,
            destinationAccountId: plan.destinationAccountId,
        });
        if (this.isTransfer())
            this.form.controls.destinationAccountId.addValidators(Validators.required);
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { amount, date, accountId, destinationAccountId } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (amount === null || accountId === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.service
            .markDone(this.plan().id, {
                amount,
                date,
                accountId,
                destinationAccountId: this.isTransfer() ? destinationAccountId : null,
            })
            .subscribe({
                next: () => this.saved.emit(),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.submitting.set(false);
                },
            });
    }
}
