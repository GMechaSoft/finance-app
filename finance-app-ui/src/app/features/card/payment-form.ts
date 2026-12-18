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
import { fieldError, errorMessage } from '../../core/errors';
import { formatDate, formatMoney, todayIso } from '../../core/format';
import { Account, Statement, AccountType } from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { Notes } from '../../services/notes';

/** Pays a debt (a card, one of its statements or a loan): a transfer from another account of the user. */
@Component({
    selector: 'app-payment-form',
    imports: [ReactiveFormsModule],
    templateUrl: './payment-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentForm implements OnInit {
    private readonly notes = inject(Notes);
    private readonly fb = inject(FormBuilder);

    /** Card or loan that is paid. */
    readonly debt = input.required<Account>();
    /** What is paid, as in "Pagar la tarjeta". */
    readonly subject = input('la tarjeta');
    /** Every account of the user. */
    readonly accounts = input.required<Account[]>();
    /** Statement being paid; `null` for a payment of the card in general. */
    readonly statement = input<Statement | null>(null);
    /** The transfer was stored. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    /** Accounts with own money in the currency of the debt. */
    protected readonly sources = computed(() =>
        this.accounts()
            .filter((c) => c.currency === this.debt().currency && !DEBTS.includes(c.type))
            .map((c) => ({
                id: c.id,
                label: `${c.name} · ${formatMoney(c.balance, c.currency)}`,
            })),
    );
    protected readonly form = this.fb.group({
        sourceAccountId: this.fb.control<string | null>(null, Validators.required),
        amount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        date: this.fb.nonNullable.control(todayIso(), Validators.required),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;

    ngOnInit(): void {
        const statement = this.statement();
        if (statement !== null) this.form.controls.amount.setValue(statement.pending);
        const sources = this.sources();
        if (sources.length === 1) this.form.controls.sourceAccountId.setValue(sources[0].id);
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { sourceAccountId, amount, date } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (sourceAccountId === null || amount === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.notes
            .transfer({
                sourceAccountId,
                destinationAccountId: this.debt().id,
                amount,
                date,
                comment: this.comment(),
            })
            .subscribe({
                next: () => this.saved.emit(),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.submitting.set(false);
                },
            });
    }

    /** What the movements of both accounts say. */
    protected heading(): string {
        return this.statement() ? 'Pagar el extracto' : `Pagar ${this.subject()}`;
    }

    private comment(): string {
        const statement = this.statement();
        return statement === null
            ? `Pago ${ofThe(this.subject())}`
            : `Pago del extracto del ${formatDate(statement.closingDate)}`;
    }
}

const DEBTS: readonly AccountType[] = [AccountType.Credit, AccountType.Debt];

/** "de" before a subject with its article, contracted as Spanish requires: "del préstamo", "de la tarjeta". */
function ofThe(subject: string): string {
    return subject.startsWith('el ') ? `del ${subject.slice(3)}` : `de ${subject}`;
}
