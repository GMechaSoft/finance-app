import {
    ChangeDetectionStrategy,
    Component,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { fieldError, errorMessage } from '../../core/errors';
import { options, RATE_TYPE } from '../../core/format';
import { Account, Card, RateType } from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { Cards } from '../../services/cards';

/** Days, credit limit and rates of a card. Each rate is typed as annual or monthly; the API computes the other. */
@Component({
    selector: 'app-card-form',
    imports: [ReactiveFormsModule],
    templateUrl: './card-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CardForm implements OnInit {
    private readonly cards = inject(Cards);
    private readonly fb = inject(FormBuilder);

    readonly account = input.required<Account>();
    /** Current data; `null` the first time. Read once. */
    readonly card = input<Card | null>(null);
    readonly saved = output<Card>();
    readonly cancelled = output<void>();

    protected readonly form = this.fb.group({
        closingDay: this.fb.control<number | null>(null, DAY),
        paymentDueDay: this.fb.control<number | null>(null, DAY),
        creditLimit: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        purchaseRate: this.fb.control<number | null>(null, RATE),
        purchaseRateType: this.fb.nonNullable.control<RateType>(RateType.EffectiveAnnual),
        advanceRate: this.fb.control<number | null>(null, RATE),
        advanceRateType: this.fb.nonNullable.control<RateType>(RateType.EffectiveAnnual),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly types = options(RATE_TYPE);
    protected readonly errorOf = fieldError;

    ngOnInit(): void {
        const card = this.card();
        if (card === null) {
            // The account already has a statement date.
            this.form.controls.closingDay.setValue(Number(this.account().cutoffDate.slice(8)));
            return;
        }
        this.form.patchValue({
            closingDay: card.closingDay,
            paymentDueDay: card.paymentDueDay,
            creditLimit: card.creditLimit,
            purchaseRate: card.purchaseRate.effectiveAnnual,
            advanceRate: card.advanceRate.effectiveAnnual,
        });
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { closingDay, paymentDueDay, creditLimit, ...rates } = this.form.getRawValue();
        const { purchaseRate, advanceRate } = rates;
        // Already validated as required; the check is for the compiler.
        if (closingDay === null || paymentDueDay === null || creditLimit === null) return;
        if (purchaseRate === null || advanceRate === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.cards
            .save(this.account().id, {
                closingDay,
                paymentDueDay,
                creditLimit,
                purchaseRate: { value: purchaseRate, type: rates.purchaseRateType },
                advanceRate: { value: advanceRate, type: rates.advanceRateType },
            })
            .subscribe({
                next: (card) => this.saved.emit(card),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.submitting.set(false);
                },
            });
    }
}

const DAY = [Validators.required, Validators.min(1), Validators.max(31)];
const RATE = [Validators.required, Validators.min(0), Validators.max(100)];
