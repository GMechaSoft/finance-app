import { Note, NoteType } from './models';

/** What a movement of a loan is, as the user knows it. */
export const LoanMovementKind = { Payment: 'payment', Increase: 'increase' } as const;
export type LoanMovementKind = (typeof LoanMovementKind)[keyof typeof LoanMovementKind];

/** Kinds that can be registered, with what each one does to the debt. */
export const LOAN_MOVEMENT_KINDS: readonly {
    readonly value: LoanMovementKind;
    readonly label: string;
    readonly effect: string;
}[] = [
    {
        value: LoanMovementKind.Payment,
        label: 'Pago del préstamo',
        effect: 'Reduce tu deuda. El dinero sale de otra cuenta tuya.',
    },
    {
        value: LoanMovementKind.Increase,
        label: 'Aumento de la deuda',
        effect: 'Aumenta tu deuda: un nuevo desembolso, intereses o un cargo.',
    },
];

/**
 * Name of a movement of a loan in its list. The API has no kind: a credit lowers the debt, so it is a
 * payment, and a debit raises it. A debit that is a transfer took money out of the loan into another
 * account: a disbursement.
 */
export function describeLoanMovement(note: Note): string {
    if (note.prepaymentEffect !== null) return 'Abono a capital';
    if (note.type === NoteType.Credit) return 'Pago';
    return note.transferId === null ? 'Aumento de la deuda' : 'Desembolso';
}
