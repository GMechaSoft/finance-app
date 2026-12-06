import type { PersonasRepository } from '../contracts/repositories';
import type { HttpClient } from '../http/http-client';

export function createHttpPersonasRepository(http: HttpClient): PersonasRepository {
	return {
		listar: (signal) => http.request('GET', 'api/Persona', { signal }),
		obtener: (id, signal) => http.request('GET', `api/Persona/${id}`, { signal }),
		registrar: (persona, signal) => http.request('POST', 'api/Persona', { body: persona, signal }),
		actualizar: (id, persona, signal) =>
			http.request('PUT', `api/Persona/${id}`, { body: { ...persona, id }, signal }),
		eliminar: (id, signal) => http.request('DELETE', `api/Persona/${id}`, { signal }),
		listarCuentas: (id, signal) => http.request('GET', `api/Persona/${id}/cuentas`, { signal }),
	};
}
