import {
	createHttpAuthGateway,
	createHttpClassificationRepository,
	createHttpClient,
	createHttpAccountsRepository,
	createHttpFinancialInstitutionsRepository,
	createHttpNotesRepository,
	createHttpPersonsRepository,
} from '@finance/api-client';
import { secureTokenStore } from './platform/secure-token-store';

/** Android emulator reaches the host machine at 10.0.2.2. Override with EXPO_PUBLIC_API_URL. */
const API_URL = process.env.EXPO_PUBLIC_API_URL ?? 'http://10.0.2.2:8080';

type UnauthorizedListener = () => void;
let unauthorizedListener: UnauthorizedListener | undefined;

/** The session provider registers here to react to a 401 on an authenticated request. */
export function onSessionExpired(listener: UnauthorizedListener): () => void {
	unauthorizedListener = listener;
	return () => {
		if (unauthorizedListener === listener) unauthorizedListener = undefined;
	};
}

const http = createHttpClient({
	baseUrl: API_URL,
	tokenStore: secureTokenStore,
	onUnauthorized: () => unauthorizedListener?.(),
});

/** Composition root of the connected app: the only place that knows the HTTP adapters. */
export const services = {
	tokenStore: secureTokenStore,
	auth: createHttpAuthGateway(http),
	persons: createHttpPersonsRepository(http),
	accounts: createHttpAccountsRepository(http),
	financialInstitutions: createHttpFinancialInstitutionsRepository(http),
	classification: createHttpClassificationRepository(http),
	notes: createHttpNotesRepository(http),
};
