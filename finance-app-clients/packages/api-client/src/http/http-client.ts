import { ConflictError, NotFoundError, ValidationError } from '@finance/core';
import type { TokenStore } from '../contracts/token-store';
import { NetworkError, UnauthorizedError } from '../errors';

export interface HttpClientOptions {
	/** Base URL of the API, without a trailing slash requirement (e.g. `http://10.0.2.2:8080`). */
	readonly baseUrl: string;
	readonly tokenStore: TokenStore;
	/** Defaults to the global `fetch`. Injectable for tests. */
	readonly fetch?: typeof fetch;
	/** Called after a 401 on a request that carried a token (expired or revoked session). */
	readonly onUnauthorized?: () => void;
}

export interface RequestOptions {
	readonly query?: Readonly<Record<string, string | undefined>>;
	readonly body?: unknown;
	readonly signal?: AbortSignal | undefined;
}

export interface HttpClient {
	request<T>(method: string, path: string, options?: RequestOptions): Promise<T>;
}

interface ErrorBody {
	readonly message: string | undefined;
	readonly validations: readonly string[];
}

export function createHttpClient(options: HttpClientOptions): HttpClient {
	const doFetch = options.fetch ?? fetch;
	const baseUrl = options.baseUrl.replace(/\/+$/, '');

	return {
		async request<T>(method: string, path: string, requestOptions: RequestOptions = {}): Promise<T> {
			const token = await options.tokenStore.get();
			const headers: Record<string, string> = { Accept: 'application/json' };
			if (token !== null) headers['Authorization'] = `Bearer ${token}`;
			if (requestOptions.body !== undefined) headers['Content-Type'] = 'application/json';

			let response: Response;
			try {
				response = await doFetch(buildUrl(baseUrl, path, requestOptions.query), {
					method,
					headers,
					body: requestOptions.body === undefined ? null : JSON.stringify(requestOptions.body),
					signal: requestOptions.signal ?? null,
				});
			} catch (cause) {
				if (isAbort(cause)) throw cause;
				throw new NetworkError('The server could not be reached.', cause);
			}

			if (response.ok) {
				return (response.status === 204 ? undefined : await response.json()) as T;
			}

			const body = await readErrorBody(response);
			if (response.status === 401 && token !== null) options.onUnauthorized?.();
			throw mapError(response.status, body);
		},
	};
}

function buildUrl(baseUrl: string, path: string, query: RequestOptions['query']): string {
	const url = `${baseUrl}/${path.replace(/^\/+/, '')}`;
	const params = new URLSearchParams();
	for (const [key, value] of Object.entries(query ?? {})) {
		if (value !== undefined) params.set(key, value);
	}
	const queryString = params.toString();
	return queryString === '' ? url : `${url}?${queryString}`;
}

function isAbort(error: unknown): boolean {
	return error instanceof Error && error.name === 'AbortError';
}

/** Error bodies come from `ExceptionMiddleware`: `{ Mensaje, Validations? }` (PascalCase). */
async function readErrorBody(response: Response): Promise<ErrorBody> {
	try {
		const raw: unknown = await response.json();
		if (typeof raw !== 'object' || raw === null) return { message: undefined, validations: [] };
		const record = raw as Record<string, unknown>;
		const message = record['Mensaje'] ?? record['mensaje'];
		const validations = record['Validations'] ?? record['validations'];
		return {
			message: typeof message === 'string' ? message : undefined,
			validations: Array.isArray(validations)
				? validations.filter((v): v is string => typeof v === 'string')
				: [],
		};
	} catch {
		return { message: undefined, validations: [] };
	}
}

function mapError(status: number, body: ErrorBody): Error {
	const message = body.message ?? `Request failed with status ${status}.`;
	switch (status) {
		case 400:
			return new ValidationError(message, body.validations);
		case 401:
			return new UnauthorizedError(message);
		case 404:
			return new NotFoundError(message);
		case 409:
			return new ConflictError(message);
		default:
			return new NetworkError(message);
	}
}
