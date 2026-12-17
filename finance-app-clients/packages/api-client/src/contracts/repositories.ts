import type { Category, Concept, Account, FinancialInstitution, Note, Person } from '@finance/core';

/** Fields the client sends to create or update a record; the id is assigned by the server. */
export type PersonInput = Omit<Person, 'id'>;
/** `balance` is the opening balance on create; afterwards it only moves through notes. */
export type AccountInput = Omit<Account, 'id' | 'initialBalance'>;
export type NoteInput = Omit<Note, 'id' | 'transferId' | 'counterpartAccountId' | 'instalmentCount'>;

export interface TransferInput {
	readonly sourceAccountId: string;
	readonly destinationAccountId: string;
	readonly amount: number;
	/** ISO date (`YYYY-MM-DD`). */
	readonly date: string;
	readonly comment: string | null;
}

/** The debit note in the origin and the credit note in the destination. */
export interface Transfer {
	readonly source: Note;
	readonly destination: Note;
}

export interface PersonsRepository {
	list(signal?: AbortSignal): Promise<Person[]>;
	get(id: string, signal?: AbortSignal): Promise<Person>;
	create(person: PersonInput, signal?: AbortSignal): Promise<Person>;
	update(id: string, person: PersonInput, signal?: AbortSignal): Promise<Person>;
	delete(id: string, signal?: AbortSignal): Promise<void>;
	listAccounts(id: string, signal?: AbortSignal): Promise<Account[]>;
}

export interface AccountsRepository {
	list(personId?: string, signal?: AbortSignal): Promise<Account[]>;
	get(id: string, signal?: AbortSignal): Promise<Account>;
	create(account: AccountInput, signal?: AbortSignal): Promise<Account>;
	update(id: string, account: AccountInput, signal?: AbortSignal): Promise<Account>;
	delete(id: string, signal?: AbortSignal): Promise<void>;
	listNotes(id: string, signal?: AbortSignal): Promise<Note[]>;
	/** Sets the balance to the opening balance plus the sum of its notes. */
	recalculateBalance(id: string, signal?: AbortSignal): Promise<Account>;
}

/** Read-only catalog, ordered by type and then by name. */
export interface FinancialInstitutionsRepository {
	list(signal?: AbortSignal): Promise<FinancialInstitution[]>;
}

/** Categories and concepts of the user, active or not, ordered by name. */
export interface ClassificationRepository {
	listCategories(signal?: AbortSignal): Promise<Category[]>;
	listConcepts(signal?: AbortSignal): Promise<Concept[]>;
}

export interface NotesRepository {
	list(accountId?: string, signal?: AbortSignal): Promise<Note[]>;
	get(id: string, signal?: AbortSignal): Promise<Note>;
	create(note: NoteInput, signal?: AbortSignal): Promise<Note>;
	transfer(transfer: TransferInput, signal?: AbortSignal): Promise<Transfer>;
	/** In a transfer, the amount, the date and the comment also change in the other note. */
	update(id: string, note: NoteInput, signal?: AbortSignal): Promise<Note>;
	/** In a transfer, the other note is deleted as well. */
	delete(id: string, signal?: AbortSignal): Promise<void>;
}
