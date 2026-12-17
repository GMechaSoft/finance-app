import type { ClasificacionRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpClasificacionRepository(http: HttpClient): ClasificacionRepository {
	return {
		listarCategorias: (signal) => http.request('GET', 'api/Categoria', { signal }),
		listarConceptos: (signal) => http.request('GET', 'api/Concepto', { signal }),
	};
}
