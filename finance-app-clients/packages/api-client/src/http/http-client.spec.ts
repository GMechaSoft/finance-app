import { ConflictError, NotFoundError, ValidationError } from '@finance/core';
import { describe, expect, it, vi } from 'vitest';
import type { TokenStore } from '../contracts/token-store';
import { NetworkError, UnauthorizedError } from '../errors';
import { createHttpClient } from './http-client';

function tokenStore(token: string | null): TokenStore {
	return { get: async () => token, set: async () => {}, clear: async () => {} };
}

function jsonResponse(status: number, body?: unknown): Response {
	return new Response(body === undefined ? null : JSON.stringify(body), { status });
}

function clientWith(response: Response | Error, token: string | null = 'jwt', onUnauthorized?: () => void) {
	const fetchMock = vi.fn<typeof fetch>(async () => {
		if (response instanceof Error) throw response;
		return response;
	});
	const client = createHttpClient({
		baseUrl: 'http://api.test/',
		tokenStore: tokenStore(token),
		fetch: fetchMock,
		...(onUnauthorized === undefined ? {} : { onUnauthorized }),
	});
	return { client, fetchMock };
}

describe('createHttpClient', () => {
	it('request_WhenTokenExists_ShouldSendBearerHeaderAndJsonBody', async () => {
		const { client, fetchMock } = clientWith(jsonResponse(200, { ok: true }));

		await client.request('POST', '/api/Persona', { body: { nombre: 'Ana' } });

		const [url, init] = fetchMock.mock.calls[0] as [string, RequestInit];
		expect(url).toBe('http://api.test/api/Persona');
		expect(init.method).toBe('POST');
		expect(init.headers).toMatchObject({ Authorization: 'Bearer jwt', 'Content-Type': 'application/json' });
		expect(init.body).toBe('{"nombre":"Ana"}');
	});

	it('request_WhenNoToken_ShouldNotSendAuthorizationHeader', async () => {
		const { client, fetchMock } = clientWith(jsonResponse(200, {}), null);

		await client.request('GET', 'api/Persona');

		const [, init] = fetchMock.mock.calls[0] as [string, RequestInit];
		expect(init.headers).not.toHaveProperty('Authorization');
	});

	it('request_WhenQueryHasUndefinedValues_ShouldOmitThem', async () => {
		const { client, fetchMock } = clientWith(jsonResponse(200, []));

		await client.request('GET', 'api/Cuenta', { query: { personaId: undefined, a: 'x y' } });

		expect(fetchMock.mock.calls[0]?.[0]).toBe('http://api.test/api/Cuenta?a=x+y');
	});

	it('request_WhenStatusIs204_ShouldResolveWithUndefined', async () => {
		const { client } = clientWith(new Response(null, { status: 204 }));

		await expect(client.request('DELETE', 'api/Persona/1')).resolves.toBeUndefined();
	});

	it('request_WhenStatusIs400_ShouldThrowValidationErrorWithMessages', async () => {
		const { client } = clientWith(jsonResponse(400, { Mensaje: 'Invalid', Validations: ['Name is required'] }));

		const error = await client.request('POST', 'api/Persona').catch((e: unknown) => e);

		expect(error).toBeInstanceOf(ValidationError);
		expect((error as ValidationError).message).toBe('Invalid');
		expect((error as ValidationError).validations).toEqual(['Name is required']);
	});

	it.each([
		[404, NotFoundError],
		[409, ConflictError],
		[401, UnauthorizedError],
	])('request_WhenStatusIs%i_ShouldThrowMappedError', async (status, expected) => {
		const { client } = clientWith(jsonResponse(status, { Mensaje: 'x' }));

		await expect(client.request('GET', 'api/x')).rejects.toBeInstanceOf(expected);
	});

	it('request_WhenStatusIs500_ShouldThrowNetworkError', async () => {
		const { client } = clientWith(jsonResponse(500, { Mensaje: 'Error inesperado' }));

		await expect(client.request('GET', 'api/x')).rejects.toBeInstanceOf(NetworkError);
	});

	it('request_WhenErrorBodyIsNotJson_ShouldFallBackToGenericMessage', async () => {
		const { client } = clientWith(new Response('<html>', { status: 404 }));

		await expect(client.request('GET', 'api/x')).rejects.toThrow('Request failed with status 404.');
	});

	it('request_When401AndTokenWasSent_ShouldNotifyOnUnauthorized', async () => {
		const onUnauthorized = vi.fn();
		const { client } = clientWith(jsonResponse(401, { Mensaje: 'expired' }), 'jwt', onUnauthorized);

		await client.request('GET', 'api/x').catch(() => {});

		expect(onUnauthorized).toHaveBeenCalledOnce();
	});

	it('request_When401AndNoToken_ShouldNotNotifyOnUnauthorized', async () => {
		const onUnauthorized = vi.fn();
		const { client } = clientWith(jsonResponse(401, { Mensaje: 'bad credentials' }), null, onUnauthorized);

		await client.request('POST', 'api/Auth/login').catch(() => {});

		expect(onUnauthorized).not.toHaveBeenCalled();
	});

	it('request_WhenFetchFails_ShouldThrowNetworkErrorWithCause', async () => {
		const cause = new TypeError('Network request failed');
		const { client } = clientWith(cause);

		const error = await client.request('GET', 'api/x').catch((e: unknown) => e);

		expect(error).toBeInstanceOf(NetworkError);
		expect((error as NetworkError).cause).toBe(cause);
	});

	it('request_WhenAborted_ShouldRethrowTheAbortError', async () => {
		const abort = new DOMException('Aborted', 'AbortError');
		const { client } = clientWith(abort);

		await expect(client.request('GET', 'api/x')).rejects.toBe(abort);
	});
});
