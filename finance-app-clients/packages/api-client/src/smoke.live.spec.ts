import { describe, expect, it } from 'vitest';
import { ConflictError, ValidationError } from '@finance/core';
import {
	createHttpAuthGateway,
	createHttpClient,
	createHttpCuentasRepository,
	createHttpClasificacionRepository,
	createHttpEntidadesFinancierasRepository,
	createHttpNotasRepository,
	createHttpPersonasRepository,
} from './index';

const baseUrl = process.env['LIVE_API_URL'];

describe.skipIf(!baseUrl)('live API smoke', () => {
	it('runs the full flow', async () => {
		let token: string | null = null;
		const http = createHttpClient({
			baseUrl: baseUrl!,
			tokenStore: {
				get: async () => token,
				set: async (t) => void (token = t),
				clear: async () => void (token = null),
			},
		});
		const auth = createHttpAuthGateway(http);
		const sufijo = Date.now().toString(36).replace(/[0-9]/g, 'x');
		const userName = `smoke${sufijo}`;
		await auth.registrar({
			name: 'Smoke Test',
			userName,
			email: `${userName}@example.com`,
			contrasenia: 'Clave12345!',
			confirmContrasenia: 'Clave12345!',
		});
		const sesion = await auth.iniciarSesion({ identificador: userName, contrasenia: 'Clave12345!' });
		token = sesion.token;
		expect((await auth.obtenerPerfil()).userName).toBe(userName);

		const personas = createHttpPersonasRepository(http);
		const cuentas = createHttpCuentasRepository(http);
		const notas = createHttpNotasRepository(http);

		const entidades = await createHttpEntidadesFinancierasRepository(http).listar();
		const banco = entidades.find((e) => e.nombre === 'Bancolombia');
		expect(banco).toBeDefined();

		const persona = await personas.registrar({
			nombre: 'Ana',
			segundoNombre: null,
			primerApellido: 'Perez',
			segundoApellido: null,
		});
		const cuenta = await cuentas.registrar({
			nombre: 'Ahorros',
			tipo: 1,
			personaId: persona.id,
			saldo: 100,
			moneda: 1,
			idEntidadFinanciera: banco!.id,
			fechaCorte: '2026-12-01',
			observacion: null,
		});
		expect(cuenta.saldoInicial).toBe(100);
		expect(cuenta.idEntidadFinanciera).toBe(banco!.id);

		const categorias = await createHttpClasificacionRepository(http).listarCategorias();
		expect(categorias).toHaveLength(6);
		const nota = {
			fecha: '2026-12-02',
			comentario: null,
			cuentaId: cuenta.id,
			categoriaId: categorias[0]!.id,
			conceptoId: null,
		};

		await expect(notas.registrar({ ...nota, valor: 500, tipo: 1 })).rejects.toBeInstanceOf(ValidationError);
		expect((await notas.registrar({ ...nota, valor: 50, tipo: 2 })).categoriaId).toBe(categorias[0]!.id);
		expect((await cuentas.recalcularSaldo(cuenta.id)).saldo).toBe(150);
		expect(await cuentas.listarNotas(cuenta.id)).toHaveLength(1);
		await expect(cuentas.eliminar(cuenta.id)).rejects.toBeInstanceOf(ConflictError);
	});
});
