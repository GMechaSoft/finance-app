import type { NoteType } from './note-type';

export interface Note {
	readonly id: string;
	readonly amount: number;
	readonly type: NoteType;
	/** ISO date (`YYYY-MM-DD`). */
	readonly date: string;
	/** `null` when there is no comment. */
	readonly comment: string | null;
	readonly accountId: string;
	/** `null` when the note is not classified. */
	readonly categoryId: string | null;
	/** Concept of that category; `null` when there is none. */
	readonly conceptId: string | null;
	/** Same value in the two notes of a transfer; `null` when it is not part of one. */
	readonly transferId: string | null;
	/** Account of the other note of the transfer. */
	readonly counterpartAccountId: string | null;
	/** Instalments of a card purchase, which is always a debit; `null` in any other note. */
	readonly instalmentCount: number | null;
}
