import { describe, expect, it, vi } from 'vitest';
import type { HttpClient } from '../http/http-client';
import { createHttpAuthGateway } from './http-auth-gateway';
import { createHttpClasificacionRepository } from './http-clasificacion-repository';
import { createHttpCuentasRepository } from './http-cuentas-repository';
import { createHttpEntidadesFinancierasRepository } from './http-entidades-financieras-repository';
import { createHttpNotasRepository } from './http-notas-repository';
import { createHttpPersonasRepository } from './http-personas-repository';

function fakeHttp() {
	const request = vi.fn(async () => undefined);
	return { http: { request } as unknown as HttpClient, request };
}

describe('HTTP adapters', () => {
	it('personas_WhenUpdating_ShouldPutWithRouteIdWinningOverBody', async () => {
		const { http, request } = fakeHttp();

		await createHttpPersonasRepository(http).actualizar('route-id', {
			nombre: 'Ana',
			segundoNombre: null,
			primerApellido: 'Paz',
			segundoApellido: null,
		});

		expect(request).toHaveBeenCalledWith('PUT', 'api/Persona/route-id', {
			body: expect.objectContaining({ id: 'route-id', nombre: 'Ana' }),
			signal: undefined,
		});
	});

	it('personas_WhenListingAccounts_ShouldUseNestedRoute', async () => {
		const { http, request } = fakeHttp();

		await createHttpPersonasRepository(http).listarCuentas('p1');

		expect(request).toHaveBeenCalledWith('GET', 'api/Persona/p1/cuentas', { signal: undefined });
	});

	it('cuentas_WhenFilteringByPerson_ShouldSendPersonaIdQuery', async () => {
		const { http, request } = fakeHttp();

		await createHttpCuentasRepository(http).listar('p1');

		expect(request).toHaveBeenCalledWith('GET', 'api/Cuenta', { query: { personaId: 'p1' }, signal: undefined });
	});

	it('cuentas_WhenRecalculatingBalance_ShouldPostToItsRoute', async () => {
		const { http, request } = fakeHttp();

		await createHttpCuentasRepository(http).recalcularSaldo('c1');

		expect(request).toHaveBeenCalledWith('POST', 'api/Cuenta/c1/recalcular-saldo', { signal: undefined });
	});

	it('entidadesFinancieras_WhenListing_ShouldGetTheCatalog', async () => {
		const { http, request } = fakeHttp();

		await createHttpEntidadesFinancierasRepository(http).listar();

		expect(request).toHaveBeenCalledWith('GET', 'api/EntidadFinanciera', { signal: undefined });
	});

	it('clasificacion_WhenListing_ShouldGetCategoriesAndConcepts', async () => {
		const { http, request } = fakeHttp();
		const clasificacion = createHttpClasificacionRepository(http);

		await clasificacion.listarCategorias();
		await clasificacion.listarConceptos();

		expect(request).toHaveBeenNthCalledWith(1, 'GET', 'api/Categoria', { signal: undefined });
		expect(request).toHaveBeenNthCalledWith(2, 'GET', 'api/Concepto', { signal: undefined });
	});

	it('notas_WhenTransferring_ShouldPostBothAccounts', async () => {
		const { http, request } = fakeHttp();
		const body = { cuentaOrigenId: 'c1', cuentaDestinoId: 'c2', valor: 10, fecha: '2026-12-01', comentario: null };

		await createHttpNotasRepository(http).transferir(body);

		expect(request).toHaveBeenCalledWith('POST', 'api/Transferencia', { body, signal: undefined });
	});

	it('notas_WhenFilteringByAccount_ShouldSendCuentaIdQuery', async () => {
		const { http, request } = fakeHttp();

		await createHttpNotasRepository(http).listar('c1');

		expect(request).toHaveBeenCalledWith('GET', 'api/Nota', { query: { cuentaId: 'c1' }, signal: undefined });
	});

	it('auth_WhenLoggingIn_ShouldPostCredentialsToLoginRoute', async () => {
		const { http, request } = fakeHttp();
		const credenciales = { identificador: 'ana', contrasenia: 'secret-pass-1' };

		await createHttpAuthGateway(http).iniciarSesion(credenciales);

		expect(request).toHaveBeenCalledWith('POST', 'api/Auth/login', { body: credenciales, signal: undefined });
	});
});
