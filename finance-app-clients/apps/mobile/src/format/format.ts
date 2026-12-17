import { DomainError, Currency, AccountType, NoteType } from '@finance/core';
import type { Account, Note, Person } from '@finance/core';

export const ACCOUNT_TYPE_LABEL: Readonly<Record<AccountType, string>> = {
	[AccountType.Debit]: 'Debit',
	[AccountType.Credit]: 'Credit',
	[AccountType.Debt]: 'Debt',
	[AccountType.Investment]: 'Investment',
	[AccountType.Wallet]: 'Wallet',
};

export const NOTE_TYPE_LABEL: Readonly<Record<NoteType, string>> = {
	[NoteType.Debit]: 'Debit',
	[NoteType.Credit]: 'Credit',
};

export const CURRENCY_LABEL: Readonly<Record<Currency, string>> = {
	[Currency.USD]: 'USD',
	[Currency.COP]: 'COP',
};

export function fullName(person: Person): string {
	return [person.name, person.middleName, person.firstSurname, person.secondSurname]
		.filter((part): part is string => part !== null && part.trim() !== '')
		.join(' ');
}

/** Text of an optional field as the API expects it: blank means "no value", which is `null`, never `''`. */
export function optionalText(text: string): string | null {
	return text.trim() === '' ? null : text;
}

export function formatMoney(amount: number, currency: Currency): string {
	return `${amount.toFixed(2)} ${CURRENCY_LABEL[currency]}`;
}

/** Signed amount of a note as the user reads it: credits add (+), debits subtract (−). */
export function formatNote(note: Note, currency: Currency): string {
	const sign = note.type === NoteType.Credit ? '+' : '−';
	return `${sign}${formatMoney(note.amount, currency)}`;
}

export function accountLabel(account: Account): string {
	return `${account.name} · ${ACCOUNT_TYPE_LABEL[account.type]}`;
}

export function todayIso(now: Date = new Date()): string {
	const month = String(now.getMonth() + 1).padStart(2, '0');
	const day = String(now.getDate()).padStart(2, '0');
	return `${now.getFullYear()}-${month}-${day}`;
}

const ISO_DATE = /^\d{4}-\d{2}-\d{2}$/;

export function isIsoDate(text: string): boolean {
	if (!ISO_DATE.test(text)) return false;
	const date = new Date(`${text}T00:00:00Z`);
	return !Number.isNaN(date.getTime()) && date.toISOString().startsWith(text);
}

/** Parses a decimal typed by the user (comma or dot). Returns `undefined` when it is not a number. */
export function parseAmount(text: string): number | undefined {
	const clean = text.trim().replace(',', '.');
	if (!/^-?\d+(\.\d+)?$/.test(clean)) return undefined;
	return Number(clean);
}

/** Text to show for any thrown value; validation errors list every message the API returned. */
export function errorMessage(error: unknown): string {
	if (error instanceof DomainError && 'validations' in error) {
		const validations = (error as { validations: readonly string[] }).validations;
		if (validations.length > 0) return validations.join('\n');
	}
	if (error instanceof Error && error.message !== '') return error.message;
	return 'Something went wrong.';
}
