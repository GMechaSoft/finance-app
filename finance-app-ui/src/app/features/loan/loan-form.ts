import {
    ChangeDetectionStrategy,
    Component,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorMessage, fieldError } from '../../core/errors';
import {
    AMORTIZATION_METHOD,
    DAY_COUNT_BASIS,
    LOAN_TYPE,
    options,
    RATE_INDEX,
    RATE_TYPE,
} from '../../core/format';
import {
    Account,
    AmortizationMethod,
    Currency,
    DayCountBasis,
    Loan,
    LoanType,
    RateIndex,
    RateType,
} from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { Loans } from '../../services/loans';

/**
 * Conditions of a loan: amount, dates, term, method and rate. The rate is typed as EA, MV or NMV and the API
 * computes the others; the rules that compare fields (dates, payment day) are the API's.
 */
@Component({
    selector: 'app-loan-form',
    imports: [ReactiveFormsModule],
    templateUrl: './loan-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoanForm implements OnInit {
    private readonly loans = inject(Loans);
    private readonly fb = inject(FormBuilder);

    readonly account = input.required<Account>();
    /** Current conditions; `null` the first time. Read once. */
    readonly loan = input<Loan | null>(null);
    readonly saved = output<Loan>();
    readonly cancelled = output<void>();

    protected readonly form = this.fb.group({
        type: this.fb.nonNullable.control<LoanType>(LoanType.Personal),
        principal: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        disbursementDate: this.fb.nonNullable.control('', Validators.required),
        firstPaymentDate: this.fb.nonNullable.control('', Validators.required),
        paymentDay: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(1),
            Validators.max(31),
        ]),
        instalmentCount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(1),
            Validators.max(480),
        ]),
        method: this.fb.nonNullable.control<AmortizationMethod>(AmortizationMethod.FixedInstalment),
        rate: this.fb.control<number | null>(null, [Validators.required, Validators.min(0)]),
        rateType: this.fb.nonNullable.control<RateType>(RateType.EffectiveAnnual),
        isVariableRate: this.fb.nonNullable.control(false),
        rateIndex: this.fb.nonNullable.control<RateIndex>(RateIndex.Ibr),
        spread: this.fb.control<number | null>(null),
        dayCountBasis: this.fb.nonNullable.control<DayCountBasis>(DayCountBasis.Thirty360),
        roundingDecimals: this.fb.nonNullable.control(0),
    });
    protected readonly isVariableRate = toSignal(this.form.controls.isVariableRate.valueChanges, {
        initialValue: false,
    });
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly loanTypes = options(LOAN_TYPE);
    protected readonly methods = options(AMORTIZATION_METHOD);
    protected readonly rateTypes = options(RATE_TYPE);
    protected readonly indexes = options(RATE_INDEX);
    protected readonly bases = options(DAY_COUNT_BASIS);
    protected readonly roundings = ROUNDINGS;
    protected readonly errorOf = fieldError;

    ngOnInit(): void {
        const loan = this.loan();
        if (loan === null) {
            // A bank in pesos rounds to the peso; one in dollars, to the cent.
            this.form.controls.roundingDecimals.setValue(
                this.account().currency === Currency.COP ? 0 : 2,
            );
            return;
        }
        this.form.patchValue({
            ...loan,
            rate: loan.rate.effectiveAnnual,
            rateType: RateType.EffectiveAnnual,
            rateIndex: loan.rateIndex ?? RateIndex.Ibr,
        });
    }

    /** The payment day is usually the day of the first instalment. */
    protected suggestPaymentDay(): void {
        const date = this.form.controls.firstPaymentDate.value;
        if (date !== '' && this.form.controls.paymentDay.value === null)
            this.form.controls.paymentDay.setValue(Number(date.slice(8)));
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { principal, paymentDay, instalmentCount, rate, rateType, ...rest } =
            this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (principal === null || paymentDay === null || instalmentCount === null || rate === null)
            return;

        this.submitting.set(true);
        this.error.set(null);
        this.loans
            .save(this.account().id, {
                ...rest,
                principal,
                paymentDay,
                instalmentCount,
                rate: { value: rate, type: rateType },
                // Index and spread only go with a variable rate; a missing spread reaches the API's validation.
                rateIndex: rest.isVariableRate ? rest.rateIndex : null,
                spread: rest.isVariableRate ? rest.spread : null,
            })
            .subscribe({
                next: (loan) => this.saved.emit(loan),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.submitting.set(false);
                },
            });
    }
}

const ROUNDINGS = [
    { value: 0, label: 'Al peso (sin decimales)' },
    { value: 2, label: 'A centavos (2 decimales)' },
];
