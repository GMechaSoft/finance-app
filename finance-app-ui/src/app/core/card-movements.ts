import { Note, NoteType, Purchase } from './models';

/** What a movement of a credit card is, as the user knows it. */
export const CardMovementKind = {
    Purchase: 'purchase',
    Advance: 'advance',
    Payment: 'payment',
    Refund: 'refund',
} as const;
export type CardMovementKind = (typeof CardMovementKind)[keyof typeof CardMovementKind];

/** Kinds that can be registered, with what each one does to the debt. */
export const CARD_MOVEMENT_KINDS: readonly {
    readonly value: CardMovementKind;
    readonly label: string;
    readonly effect: string;
}[] = [
    {
        value: CardMovementKind.Purchase,
        label: 'Compra',
        effect: 'Aumenta tu deuda. Puedes diferirla en cuotas.',
    },
    {
        value: CardMovementKind.Advance,
        label: 'Avance en efectivo',
        effect: 'Aumenta tu deuda y genera intereses aunque sea a una cuota.',
    },
    {
        value: CardMovementKind.Payment,
        label: 'Pago de la tarjeta',
        effect: 'Reduce tu deuda. El dinero sale de otra cuenta tuya. Lo que pase de lo facturado abona a capital de las compras más antiguas y les quita cuotas.',
    },
    {
        value: CardMovementKind.Refund,
        label: 'Devolución',
        effect: 'Reduce tu deuda. Úsala cuando un comercio te devuelve dinero.',
    },
];

/**
 * Name of a movement of a card in its list. The API has no kind: a debit that is not in the purchases
 * is the interest of a statement, and a credit that is not part of a transfer is a refund.
 */
export function describeCardMovement(note: Note, purchase: Purchase | undefined): string {
    if (note.transferId !== null) return note.type === NoteType.Debit ? 'Transferencia' : 'Pago';
    if (note.type === NoteType.Credit) return 'Devolución';
    if (purchase !== undefined) return purchase.isAdvance ? 'Avance' : 'Compra';
    return 'Cargo';
}
