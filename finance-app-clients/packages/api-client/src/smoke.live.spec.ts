import { describe, expect, it } from 'vitest';
import { ConflictError, ValidationError } from '@finance/core';
import {
	createHttpAuthGateway,
	createHttpClient,
	createHttpAccountsRepository,
	createHttpClassificationRepository,
	createHttpFinancialInstitutionsRepository,
	createHttpNotesRepository,
	createHttpPersonsRepository,
} from './index';

const baseUrl = process.env['LIVE_API_URL'];

describe.skipIf(!baseUrl)('live API smoke', () => {
	it('runs the full flow', async () => {
		let token: string | null = null;
		const http = createHttpClient({
			baseUrl: baseUrl!,
			tokenStore: {
				get: async () => token,
				set: async (t) => void (token = t),
				clear: async () => void (token = null),
			},
		});
		const auth = createHttpAuthGateway(http);
		const suffix = Date.now().toString(36).replace(/[0-9]/g, 'x');
		const userName = `smoke${suffix}`;
		await auth.register({
			name: 'Smoke Test',
			userName,
			email: `${userName}@example.com`,
			password: 'Clave12345!',
			confirmPassword: 'Clave12345!',
		});
		const session = await auth.signIn({ identifier: userName, password: 'Clave12345!' });
		token = session.token;
		expect((await auth.getProfile()).userName).toBe(userName);

		const persons = createHttpPersonsRepository(http);
		const accounts = createHttpAccountsRepository(http);
		const notes = createHttpNotesRepository(http);

		const institutions = await createHttpFinancialInstitutionsRepository(http).list();
		const bank = institutions.find((e) => e.name === 'Bancolombia');
		expect(bank).toBeDefined();

		const person = await persons.create({
			name: 'Ana',
			middleName: null,
			firstSurname: 'Perez',
			secondSurname: null,
		});
		const account = await accounts.create({
			name: 'Ahorros',
			type: 1,
			personId: person.id,
			currency: 1,
			financialInstitutionId: bank!.id,
			cutoffDate: '2026-12-01',
			remarks: null,
		});
		expect(account.balance).toBe(0);
		expect(account.financialInstitutionId).toBe(bank!.id);

		const categories = await createHttpClassificationRepository(http).listCategories();
		expect(categories).toHaveLength(6);
		const note = {
			date: '2026-12-02',
			comment: null,
			accountId: account.id,
			categoryId: categories[0]!.id,
			conceptId: null,
		};

		// The money the account starts with is a note that the user registers.
		await notes.create({ ...note, amount: 100, type: 2, categoryId: null, comment: 'Saldo inicial' });
		await expect(notes.create({ ...note, amount: 500, type: 1 })).rejects.toBeInstanceOf(ValidationError);
		expect((await notes.create({ ...note, amount: 50, type: 2 })).categoryId).toBe(categories[0]!.id);
		expect((await accounts.recalculateBalance(account.id)).balance).toBe(150);
		expect(await accounts.listNotes(account.id)).toHaveLength(2);

		const card = await accounts.create({
			name: 'Tarjeta',
			type: 2,
			personId: account.personId,
			currency: account.currency,
			financialInstitutionId: account.financialInstitutionId,
			cutoffDate: account.cutoffDate,
			remarks: null,
		});
		await notes.create({ ...note, accountId: card.id, amount: 80, type: 1, categoryId: null });
		const { source, destination } = await notes.transfer({
			sourceAccountId: account.id,
			destinationAccountId: card.id,
			amount: 30,
			date: '2026-12-03',
			comment: null,
		});
		expect(destination.transferId).toBe(source.transferId);
		expect(source.counterpartAccountId).toBe(card.id);
		expect((await accounts.get(card.id)).balance).toBe(-50);
		await notes.delete(destination.id);
		expect((await accounts.get(account.id)).balance).toBe(150);

		await expect(accounts.delete(account.id)).rejects.toBeInstanceOf(ConflictError);
	});
});
