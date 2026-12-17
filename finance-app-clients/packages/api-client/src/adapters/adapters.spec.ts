import { describe, expect, it, vi } from 'vitest';
import type { HttpClient } from '../http/http-client';
import { createHttpAuthGateway } from './http-auth-gateway';
import { createHttpClassificationRepository } from './http-classification-repository';
import { createHttpAccountsRepository } from './http-accounts-repository';
import { createHttpFinancialInstitutionsRepository } from './http-financial-institutions-repository';
import { createHttpNotesRepository } from './http-notes-repository';
import { createHttpPersonsRepository } from './http-persons-repository';

function fakeHttp() {
	const request = vi.fn(async () => undefined);
	return { http: { request } as unknown as HttpClient, request };
}

describe('HTTP adapters', () => {
	it('persons_WhenUpdating_ShouldPutWithRouteIdWinningOverBody', async () => {
		const { http, request } = fakeHttp();

		await createHttpPersonsRepository(http).update('route-id', {
			name: 'Ana',
			middleName: null,
			firstSurname: 'Paz',
			secondSurname: null,
		});

		expect(request).toHaveBeenCalledWith('PUT', 'api/Person/route-id', {
			body: expect.objectContaining({ id: 'route-id', name: 'Ana' }),
			signal: undefined,
		});
	});

	it('persons_WhenListingAccounts_ShouldUseNestedRoute', async () => {
		const { http, request } = fakeHttp();

		await createHttpPersonsRepository(http).listAccounts('p1');

		expect(request).toHaveBeenCalledWith('GET', 'api/Person/p1/accounts', { signal: undefined });
	});

	it('accounts_WhenFilteringByPerson_ShouldSendPersonIdQuery', async () => {
		const { http, request } = fakeHttp();

		await createHttpAccountsRepository(http).list('p1');

		expect(request).toHaveBeenCalledWith('GET', 'api/Account', { query: { personId: 'p1' }, signal: undefined });
	});

	it('accounts_WhenRecalculatingBalance_ShouldPostToItsRoute', async () => {
		const { http, request } = fakeHttp();

		await createHttpAccountsRepository(http).recalculateBalance('c1');

		expect(request).toHaveBeenCalledWith('POST', 'api/Account/c1/recalculate-balance', { signal: undefined });
	});

	it('financialInstitutions_WhenListing_ShouldGetTheCatalog', async () => {
		const { http, request } = fakeHttp();

		await createHttpFinancialInstitutionsRepository(http).list();

		expect(request).toHaveBeenCalledWith('GET', 'api/FinancialInstitution', { signal: undefined });
	});

	it('classification_WhenListing_ShouldGetCategoriesAndConcepts', async () => {
		const { http, request } = fakeHttp();
		const classification = createHttpClassificationRepository(http);

		await classification.listCategories();
		await classification.listConcepts();

		expect(request).toHaveBeenNthCalledWith(1, 'GET', 'api/Category', { signal: undefined });
		expect(request).toHaveBeenNthCalledWith(2, 'GET', 'api/Concept', { signal: undefined });
	});

	it('notes_WhenTransferring_ShouldPostBothAccounts', async () => {
		const { http, request } = fakeHttp();
		const body = {
			sourceAccountId: 'c1',
			destinationAccountId: 'c2',
			amount: 10,
			date: '2026-12-01',
			comment: null,
		};

		await createHttpNotesRepository(http).transfer(body);

		expect(request).toHaveBeenCalledWith('POST', 'api/Transfer', { body, signal: undefined });
	});

	it('notes_WhenFilteringByAccount_ShouldSendAccountIdQuery', async () => {
		const { http, request } = fakeHttp();

		await createHttpNotesRepository(http).list('c1');

		expect(request).toHaveBeenCalledWith('GET', 'api/Note', { query: { accountId: 'c1' }, signal: undefined });
	});

	it('auth_WhenLoggingIn_ShouldPostCredentialsToLoginRoute', async () => {
		const { http, request } = fakeHttp();
		const credentials = { identifier: 'ana', password: 'secret-pass-1' };

		await createHttpAuthGateway(http).signIn(credentials);

		expect(request).toHaveBeenCalledWith('POST', 'api/Auth/login', { body: credentials, signal: undefined });
	});
});
