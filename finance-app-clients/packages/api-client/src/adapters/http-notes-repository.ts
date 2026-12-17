import type { NotesRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpNotesRepository(http: HttpClient): NotesRepository {
	return {
		list: (accountId, signal) => http.request('GET', 'api/Note', { query: { accountId }, signal }),
		get: (id, signal) => http.request('GET', `api/Note/${id}`, { signal }),
		create: (note, signal) => http.request('POST', 'api/Note', { body: note, signal }),
		transfer: (transfer, signal) => http.request('POST', 'api/Transfer', { body: transfer, signal }),
		update: (id, note, signal) => http.request('PUT', `api/Note/${id}`, { body: { ...note, id }, signal }),
		delete: (id, signal) => http.request('DELETE', `api/Note/${id}`, { signal }),
	};
}
