import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LOAN_MOVEMENT_KINDS, LoanMovementKind } from '../../core/loan-movements';
import { Account, NoteType } from '../../core/models';
import { CategoriesAndConcepts } from '../../services/classification';
import { PaymentForm } from '../card/payment-form';
import { NoteForm } from './note-form';

/**
 * New movement of a loan. The user says whether it is a payment or a rise of the debt, so nobody has to
 * know whether "debit" adds or subtracts.
 */
@Component({
    selector: 'app-loan-movement-form',
    imports: [FormsModule, NoteForm, PaymentForm],
    templateUrl: './loan-movement-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoanMovementForm {
    readonly account = input.required<Account>();
    /** Every account of the user, to choose where a payment comes from. */
    readonly accounts = input.required<Account[]>();
    readonly classification = input.required<CategoriesAndConcepts>();
    /** The movement was stored, so the balance changed. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    protected readonly kinds = LOAN_MOVEMENT_KINDS;
    protected readonly Kind = LoanMovementKind;
    protected readonly NoteType = NoteType;
    protected readonly kind = signal<LoanMovementKind>(LoanMovementKind.Payment);
    protected readonly effect = computed(
        () => this.kinds.find((kind) => kind.value === this.kind())?.effect,
    );
}
