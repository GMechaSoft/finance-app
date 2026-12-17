import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    output,
    signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { fieldError, errorMessage } from '../../core/errors';
import { todayIso, optionalText, ACCOUNT_TYPE } from '../../core/format';
import { Account, FinancialInstitution } from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { Notes } from '../../services/notes';

/** Moves money from an account to another one of the user; towards a card or a loan it is a payment. */
@Component({
    selector: 'app-transfer-form',
    imports: [ReactiveFormsModule],
    templateUrl: './transfer-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TransferForm {
    private readonly notes = inject(Notes);
    private readonly fb = inject(FormBuilder);

    readonly source = input.required<Account>();
    /** Every account of the user. */
    readonly accounts = input.required<Account[]>();
    readonly institutions = input.required<FinancialInstitution[]>();
    /** The transfer was stored, so the balances changed. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    /** The other accounts in the same currency. Names may repeat, so the institution and the type tell them apart. */
    protected readonly destinations = computed(() =>
        this.accounts()
            .filter((c) => c.id !== this.source().id && c.currency === this.source().currency)
            .map((c) => ({
                id: c.id,
                label: [
                    c.name,
                    ...this.institutions()
                        .filter((e) => e.id === c.financialInstitutionId)
                        .map((e) => e.name),
                    ACCOUNT_TYPE[c.type],
                ].join(' · '),
            })),
    );
    protected readonly form = this.fb.group({
        destinationAccountId: this.fb.control<string | null>(null, Validators.required),
        amount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        date: this.fb.nonNullable.control(todayIso(), Validators.required),
        comment: this.fb.nonNullable.control('', Validators.maxLength(500)),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { destinationAccountId, amount, date, comment } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (destinationAccountId === null || amount === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.notes
            .transfer({
                sourceAccountId: this.source().id,
                destinationAccountId,
                amount,
                date,
                comment: optionalText(comment),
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
