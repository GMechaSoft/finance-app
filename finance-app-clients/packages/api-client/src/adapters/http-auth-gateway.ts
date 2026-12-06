import type { AuthGateway } from '../contracts/auth';
import type { HttpClient } from '../http/http-client';

export function createHttpAuthGateway(http: HttpClient): AuthGateway {
	return {
		iniciarSesion: (credenciales, signal) => http.request('POST', 'api/Auth/login', { body: credenciales, signal }),
		registrar: (registro, signal) => http.request('POST', 'api/User', { body: registro, signal }),
		obtenerPerfil: (signal) => http.request('GET', 'api/User/me', { signal }),
	};
}
