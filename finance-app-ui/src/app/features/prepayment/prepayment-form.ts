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
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { merge } from 'rxjs';
import { errorMessage, fieldError } from '../../core/errors';
import { formatDate, formatMoney, todayIso } from '../../core/format';
import {
    Account,
    AccountType,
    PlanOutlook,
    PrepaymentEffect,
    PrepaymentOptions,
    Purchase,
} from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { Prepayments } from '../../services/prepayments';

/**
 * Pays principal early, of a card purchase or of a loan. First it shows what each way of applying it
 * leaves, then it stores the chosen one.
 */
@Component({
    selector: 'app-prepayment-form',
    imports: [ReactiveFormsModule],
    templateUrl: './prepayment-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PrepaymentForm implements OnInit {
    private readonly prepayments = inject(Prepayments);
    private readonly fb = inject(FormBuilder);
    private readonly destroyRef = inject(DestroyRef);

    /** Card or loan that is paid. */
    readonly debt = input.required<Account>();
    /** Every account of the user. */
    readonly accounts = input.required<Account[]>();
    /** Card purchase that is paid; `null` on a loan. */
    readonly purchase = input<Purchase | null>(null);
    /** The payment was stored. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    protected readonly sources = computed(() =>
        this.accounts()
            .filter((c) => c.currency === this.debt().currency && !DEBTS.includes(c.type))
            .map((c) => ({
                id: c.id,
                label: `${c.name} · ${formatMoney(c.balance, c.currency)}`,
            })),
    );
    protected readonly heading = computed(() => {
        const purchase = this.purchase();
        return purchase === null
            ? 'Abonar a capital'
            : `Abonar a ${purchase.description ?? 'la compra'}`;
    });
    protected readonly form = this.fb.group({
        sourceAccountId: this.fb.control<string | null>(null),
        amount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        date: this.fb.nonNullable.control(todayIso(), Validators.required),
        effect: this.fb.nonNullable.control<PrepaymentEffect>(PrepaymentEffect.ReduceTerm),
    });
    protected readonly options = signal<PrepaymentOptions | null>(null);
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;
    protected readonly Effect = PrepaymentEffect;

    protected readonly comparison = computed(() => {
        const options = this.options();
        if (options === null) return null;
        const money = (amount: number): string => formatMoney(amount, this.debt().currency);
        const column = (outlook: PlanOutlook) => ({
            instalmentsLeft: outlook.instalmentsLeft,
            nextInstalment: money(outlook.nextInstalment),
            remainingInterest: money(outlook.remainingInterest),
            lastDate: outlook.lastDate === null ? '—' : formatDate(outlook.lastDate),
        });
        return {
            available: money(options.available),
            current: column(options.current),
            reduceTerm: column(options.reduceTerm),
            reduceInstalment: column(options.reduceInstalment),
        };
    });

    ngOnInit(): void {
        const purchase = this.purchase();
        if (purchase !== null) this.form.controls.amount.setValue(purchase.prepayableAmount);
        // The comparison is of a value on a date: changing either one makes it stale.
        merge(this.form.controls.amount.valueChanges, this.form.controls.date.valueChanges)
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(() => this.options.set(null));
    }

    protected submit(): void {
        this.form.markAllAsTouched();
        const { sourceAccountId, amount, date, effect } = this.form.getRawValue();
        // The amount is validated as required; the check is for the compiler.
        if (this.form.invalid || this.submitting() || amount === null) return;

        this.submitting.set(true);
        this.error.set(null);
        const input = { purchaseId: this.purchase()?.id ?? null, amount, date };
        const failed = (error: unknown): void => {
            this.error.set(errorMessage(error));
            this.submitting.set(false);
        };
        if (this.options() === null) {
            this.prepayments.preview(this.debt().id, input).subscribe({
                next: (options) => {
                    this.options.set(options);
                    this.submitting.set(false);
                },
                error: failed,
            });
        } else {
            this.prepayments
                .register(this.debt().id, { ...input, effect, sourceAccountId })
                .subscribe({ next: () => this.saved.emit(), error: failed });
        }
    }
}

const DEBTS: readonly AccountType[] = [AccountType.Credit, AccountType.Debt];
