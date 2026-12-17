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
import { formatDate, todayIso, optionalText } from '../../core/format';
import { Purchase, Card } from '../../core/models';
import { twoDecimals, requiredText } from '../../core/validators';
import { CategoriesAndConcepts } from '../../services/classification';
import { Purchases } from '../../services/purchases';
import { ClassificationFields } from '../accounts/classification-fields';

/** Registers a purchase or a cash advance of a card, or corrects one. */
@Component({
    selector: 'app-purchase-form',
    imports: [ClassificationFields, ReactiveFormsModule],
    templateUrl: './purchase-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PurchaseForm implements OnInit {
    private readonly purchases = inject(Purchases);
    private readonly fb = inject(FormBuilder);

    readonly accountId = input.required<string>();
    readonly card = input.required<Card>();
    readonly classification = input.required<CategoriesAndConcepts>();
    /** Purchase to correct; `null` to register one. Read once: create the component again for another one. */
    readonly purchase = input<Purchase | null>(null);
    /**
     * Fixes whether it is a cash advance, so the form does not ask it again: the user already chose
     * "Avance" or "Compra". `null` shows the choice, which is what correcting a purchase needs.
     */
    readonly advance = input<boolean | null>(null);
    /** The purchase was stored, so the balance of the card changed. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    protected readonly form = this.fb.group({
        date: this.fb.nonNullable.control(todayIso(), Validators.required),
        description: this.fb.nonNullable.control('', [requiredText, Validators.maxLength(500)]),
        amount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        instalmentCount: this.fb.control<number | null>(1, [
            Validators.required,
            Validators.min(1),
            Validators.max(120),
        ]),
        isAdvance: this.fb.nonNullable.control(false),
        monthlyRate: this.fb.control<number | null>(null, [Validators.required, Validators.min(0)]),
        filingNumber: this.fb.nonNullable.control('', Validators.maxLength(50)),
        categoryId: this.fb.control<string | null>(null),
        conceptId: this.fb.control<string | null>(null),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;

    /** Says which purchase is corrected: the form opens away from its row. */
    protected heading(): string {
        const purchase = this.purchase();
        const subject = (purchase?.isAdvance ?? this.advance()) ? 'avance' : 'compra';
        if (purchase === null) return subject === 'avance' ? 'Nuevo avance' : 'Nueva compra';
        const detail = [formatDate(purchase.date), purchase.description].filter(
            (part) => part !== null,
        );
        return `Corregir ${subject}: ${detail.join(' · ')}`;
    }

    ngOnInit(): void {
        const purchase = this.purchase();
        if (purchase !== null) {
            this.form.reset({
                ...purchase,
                description: purchase.description ?? '',
                filingNumber: purchase.filingNumber ?? '',
            });
        }
        const advance = this.advance();
        if (advance !== null && purchase === null) this.form.controls.isAdvance.setValue(advance);
        // A new one, or a debit registered as a plain movement: it takes the rate of the card.
        if (this.form.value.monthlyRate === null) this.takeRateFromCard();
    }

    /** Purchases and advances have different rates. */
    protected takeRateFromCard(): void {
        const { purchaseRate, advanceRate } = this.card();
        const rate = this.form.getRawValue().isAdvance ? advanceRate : purchaseRate;
        this.form.controls.monthlyRate.setValue(rate.monthly);
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { amount, instalmentCount, ...rest } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (amount === null || instalmentCount === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.purchases
            .save(
                this.accountId(),
                { ...rest, amount, instalmentCount, filingNumber: optionalText(rest.filingNumber) },
                this.purchase()?.id,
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
