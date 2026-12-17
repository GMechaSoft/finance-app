import type { AuthGateway } from '../contracts/auth';
import type { HttpClient } from '../http/http-client';

export function createHttpAuthGateway(http: HttpClient): AuthGateway {
	return {
		signIn: (credentials, signal) => http.request('POST', 'api/Auth/login', { body: credentials, signal }),
		register: (registration, signal) => http.request('POST', 'api/User', { body: registration, signal }),
		getProfile: (signal) => http.request('GET', 'api/User/me', { signal }),
	};
}
