import { Currency, AccountType, NoteType, ValidationError } from '@finance/core';
import { describe, expect, it } from 'vitest';
import {
	isIsoDate,
	accountLabel,
	formatMoney,
	formatNote,
	todayIso,
	errorMessage,
	fullName,
	optionalText,
	parseAmount,
} from './format';

describe('format', () => {
	it('fullName_WhenOptionalPartsAreMissing_ShouldSkipThem', () => {
		expect(
			fullName({
				id: '1',
				name: 'Ana',
				middleName: null,
				firstSurname: 'Paz',
				secondSurname: null,
			}),
		).toBe('Ana Paz');
	});

	it.each(['', '   '])('optionalText_WhenBlank_ShouldBeNull (%j)', (text) => {
		expect(optionalText(text)).toBeNull();
	});

	it('optionalText_WhenGiven_ShouldKeepIt', () => {
		expect(optionalText('Ana')).toBe('Ana');
	});

	it('formatMoney_WhenGivenAmount_ShouldUseTwoDecimalsAndCurrency', () => {
		expect(formatMoney(10, Currency.COP)).toBe('10.00 COP');
	});

	it.each([
		[NoteType.Credit, '+5.50 USD'],
		[NoteType.Debit, '−5.50 USD'],
	])('formatNote_WhenNoteTypeIs%i_ShouldShowSign', (type, expected) => {
		expect(
			formatNote(
				{
					id: '1',
					amount: 5.5,
					type,
					date: '2026-12-06',
					comment: null,
					accountId: 'c',
					categoryId: null,
					conceptId: null,
					transferId: null,
					counterpartAccountId: null,
					instalmentCount: null,
				},
				Currency.USD,
			),
		).toBe(expected);
	});

	it('accountLabel_WhenGivenAccount_ShouldJoinNameAndType', () => {
		const account = {
			id: '1',
			name: 'Savings',
			type: AccountType.Debit,
			personId: 'p',
			balance: 0,
			initialBalance: 0,
			currency: Currency.USD,
			financialInstitutionId: 'e',
			cutoffDate: '2026-12-06',
			remarks: null,
		};
		expect(accountLabel(account)).toBe('Savings · Debit');
	});

	it('todayIso_WhenGivenDate_ShouldPadMonthAndDay', () => {
		expect(todayIso(new Date(2026, 0, 5))).toBe('2026-01-05');
	});

	it.each([
		['2026-12-06', true],
		['2026-02-30', false],
		['06/12/2026', false],
		['', false],
	])('isIsoDate_When%s_ShouldBe%s', (text, expected) => {
		expect(isIsoDate(text)).toBe(expected);
	});

	it.each([
		['12.5', 12.5],
		[' 12,5 ', 12.5],
		['-3', -3],
		['abc', undefined],
		['1.2.3', undefined],
		['', undefined],
	])('parseAmount_When%s_ShouldReturn%s', (text, expected) => {
		expect(parseAmount(text)).toBe(expected);
	});

	it('errorMessage_WhenValidationErrorHasMessages_ShouldListThem', () => {
		expect(errorMessage(new ValidationError('Invalid', ['A', 'B']))).toBe('A\nB');
	});

	it('errorMessage_WhenPlainError_ShouldUseItsMessage', () => {
		expect(errorMessage(new Error('boom'))).toBe('boom');
	});

	it('errorMessage_WhenUnknownValue_ShouldUseGenericText', () => {
		expect(errorMessage(undefined)).toBe('Something went wrong.');
	});
});
