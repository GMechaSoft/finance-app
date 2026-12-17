import type { FinancialInstitutionsRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpFinancialInstitutionsRepository(http: HttpClient): FinancialInstitutionsRepository {
	return {
		list: (signal) => http.request('GET', 'api/FinancialInstitution', { signal }),
	};
}
