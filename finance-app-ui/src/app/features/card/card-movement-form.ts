import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CARD_MOVEMENT_KINDS, CardMovementKind } from '../../core/card-movements';
import { Account, Card, NoteType } from '../../core/models';
import { CategoriesAndConcepts } from '../../services/classification';
import { NoteForm } from '../accounts/note-form';
import { PaymentForm } from './payment-form';
import { PurchaseForm } from './purchase-form';

/**
 * New movement of a credit card. The user says what it is (purchase, advance, payment or refund) and
 * the form that fits it opens, so nobody has to know whether "debit" adds or subtracts.
 */
@Component({
    selector: 'app-card-movement-form',
    imports: [FormsModule, NoteForm, PaymentForm, PurchaseForm, RouterLink],
    templateUrl: './card-movement-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CardMovementForm {
    readonly account = input.required<Account>();
    /** Every account of the user, to choose where a payment comes from. */
    readonly accounts = input.required<Account[]>();
    /** `null` while the card has no data: purchases need it, and the rest do not. */
    readonly card = input.required<Card | null>();
    readonly classification = input.required<CategoriesAndConcepts>();
    /** URL segment of the account, to link to the data of the card. */
    readonly slug = input.required<string>();
    /** The movement was stored, so the balance changed. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    protected readonly kinds = CARD_MOVEMENT_KINDS;
    protected readonly Kind = CardMovementKind;
    protected readonly NoteType = NoteType;
    protected readonly kind = signal<CardMovementKind>(CardMovementKind.Purchase);
    protected readonly effect = computed(
        () => this.kinds.find((kind) => kind.value === this.kind())?.effect,
    );
    /** Purchases and advances are the only ones that need the data of the card. */
    protected readonly needsCardData = computed(
        () =>
            this.card() === null &&
            (this.kind() === CardMovementKind.Purchase || this.kind() === CardMovementKind.Advance),
    );
}
