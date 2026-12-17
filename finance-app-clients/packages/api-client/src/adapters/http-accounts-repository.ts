import type { AccountsRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpAccountsRepository(http: HttpClient): AccountsRepository {
	return {
		list: (personId, signal) => http.request('GET', 'api/Account', { query: { personId }, signal }),
		get: (id, signal) => http.request('GET', `api/Account/${id}`, { signal }),
		create: (account, signal) => http.request('POST', 'api/Account', { body: account, signal }),
		update: (id, account, signal) => http.request('PUT', `api/Account/${id}`, { body: { ...account, id }, signal }),
		delete: (id, signal) => http.request('DELETE', `api/Account/${id}`, { signal }),
		listNotes: (id, signal) => http.request('GET', `api/Account/${id}/notes`, { signal }),
		recalculateBalance: (id, signal) => http.request('POST', `api/Account/${id}/recalculate-balance`, { signal }),
	};
}
