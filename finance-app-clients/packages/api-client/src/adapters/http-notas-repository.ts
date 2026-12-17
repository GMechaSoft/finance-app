import type { NotasRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpNotasRepository(http: HttpClient): NotasRepository {
	return {
		listar: (cuentaId, signal) => http.request('GET', 'api/Nota', { query: { cuentaId }, signal }),
		obtener: (id, signal) => http.request('GET', `api/Nota/${id}`, { signal }),
		registrar: (nota, signal) => http.request('POST', 'api/Nota', { body: nota, signal }),
		transferir: (transferencia, signal) =>
			http.request('POST', 'api/Transferencia', { body: transferencia, signal }),
		actualizar: (id, nota, signal) => http.request('PUT', `api/Nota/${id}`, { body: { ...nota, id }, signal }),
		eliminar: (id, signal) => http.request('DELETE', `api/Nota/${id}`, { signal }),
	};
}
