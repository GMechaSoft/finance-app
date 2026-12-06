import type { CuentasRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpCuentasRepository(http: HttpClient): CuentasRepository {
	return {
		listar: (personaId, signal) => http.request('GET', 'api/Cuenta', { query: { personaId }, signal }),
		obtener: (id, signal) => http.request('GET', `api/Cuenta/${id}`, { signal }),
		registrar: (cuenta, signal) => http.request('POST', 'api/Cuenta', { body: cuenta, signal }),
		actualizar: (id, cuenta, signal) =>
			http.request('PUT', `api/Cuenta/${id}`, { body: { ...cuenta, id }, signal }),
		eliminar: (id, signal) => http.request('DELETE', `api/Cuenta/${id}`, { signal }),
		listarNotas: (id, signal) => http.request('GET', `api/Cuenta/${id}/notas`, { signal }),
		recalcularSaldo: (id, signal) => http.request('POST', `api/Cuenta/${id}/recalcular-saldo`, { signal }),
	};
}
