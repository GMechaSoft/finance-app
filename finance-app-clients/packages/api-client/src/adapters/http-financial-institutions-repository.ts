import type { EntidadesFinancierasRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpEntidadesFinancierasRepository(http: HttpClient): EntidadesFinancierasRepository {
	return {
		listar: (signal) => http.request('GET', 'api/EntidadFinanciera', { signal }),
	};
}
