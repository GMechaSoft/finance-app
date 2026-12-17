import type { PersonsRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpPersonsRepository(http: HttpClient): PersonsRepository {
	return {
		list: (signal) => http.request('GET', 'api/Person', { signal }),
		get: (id, signal) => http.request('GET', `api/Person/${id}`, { signal }),
		create: (person, signal) => http.request('POST', 'api/Person', { body: person, signal }),
		update: (id, person, signal) => http.request('PUT', `api/Person/${id}`, { body: { ...person, id }, signal }),
		delete: (id, signal) => http.request('DELETE', `api/Person/${id}`, { signal }),
		listAccounts: (id, signal) => http.request('GET', `api/Person/${id}/accounts`, { signal }),
	};
}
