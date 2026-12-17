import type { ClassificationRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpClassificationRepository(http: HttpClient): ClassificationRepository {
	return {
		listCategories: (signal) => http.request('GET', 'api/Category', { signal }),
		listConcepts: (signal) => http.request('GET', 'api/Concept', { signal }),
	};
}
