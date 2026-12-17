import { Moneda, TipoCuenta, TipoNota, ValidationError } from '@finance/core';
import { describe, expect, it } from 'vitest';
import {
	esFechaIso,
	etiquetaDeCuenta,
	formatearImporte,
	formatearNota,
	hoyIso,
	mensajeDeError,
	nombreCompleto,
	textoOpcional,
	parsearImporte,
} from './format';

describe('format', () => {
	it('nombreCompleto_WhenOptionalPartsAreMissing_ShouldSkipThem', () => {
		expect(
			nombreCompleto({
				id: '1',
				nombre: 'Ana',
				segundoNombre: null,
				primerApellido: 'Paz',
				segundoApellido: null,
			}),
		).toBe('Ana Paz');
	});

	it.each(['', '   '])('textoOpcional_WhenBlank_ShouldBeNull (%j)', (valor) => {
		expect(textoOpcional(valor)).toBeNull();
	});

	it('textoOpcional_WhenGiven_ShouldKeepIt', () => {
		expect(textoOpcional('Ana')).toBe('Ana');
	});

	it('formatearImporte_WhenGivenAmount_ShouldUseTwoDecimalsAndCurrency', () => {
		expect(formatearImporte(10, Moneda.COP)).toBe('10.00 COP');
	});

	it.each([
		[TipoNota.Credito, '+5.50 USD'],
		[TipoNota.Debito, '−5.50 USD'],
	])('formatearNota_WhenNoteTypeIs%i_ShouldShowSign', (tipo, expected) => {
		expect(
			formatearNota(
				{
					id: '1',
					valor: 5.5,
					tipo,
					fecha: '2026-12-06',
					comentario: null,
					cuentaId: 'c',
					categoriaId: null,
					conceptoId: null,
					transferenciaId: null,
					cuentaContraparteId: null,
					numeroCuotas: null,
				},
				Moneda.USD,
			),
		).toBe(expected);
	});

	it('etiquetaDeCuenta_WhenGivenAccount_ShouldJoinNameAndType', () => {
		const cuenta = {
			id: '1',
			nombre: 'Savings',
			tipo: TipoCuenta.Debito,
			personaId: 'p',
			saldo: 0,
			saldoInicial: 0,
			moneda: Moneda.USD,
			idEntidadFinanciera: 'e',
			fechaCorte: '2026-12-06',
			observacion: null,
		};
		expect(etiquetaDeCuenta(cuenta)).toBe('Savings · Debit');
	});

	it('hoyIso_WhenGivenDate_ShouldPadMonthAndDay', () => {
		expect(hoyIso(new Date(2026, 0, 5))).toBe('2026-01-05');
	});

	it.each([
		['2026-12-06', true],
		['2026-02-30', false],
		['06/12/2026', false],
		['', false],
	])('esFechaIso_When%s_ShouldBe%s', (texto, expected) => {
		expect(esFechaIso(texto)).toBe(expected);
	});

	it.each([
		['12.5', 12.5],
		[' 12,5 ', 12.5],
		['-3', -3],
		['abc', undefined],
		['1.2.3', undefined],
		['', undefined],
	])('parsearImporte_When%s_ShouldReturn%s', (texto, expected) => {
		expect(parsearImporte(texto)).toBe(expected);
	});

	it('mensajeDeError_WhenValidationErrorHasMessages_ShouldListThem', () => {
		expect(mensajeDeError(new ValidationError('Invalid', ['A', 'B']))).toBe('A\nB');
	});

	it('mensajeDeError_WhenPlainError_ShouldUseItsMessage', () => {
		expect(mensajeDeError(new Error('boom'))).toBe('boom');
	});

	it('mensajeDeError_WhenUnknownValue_ShouldUseGenericText', () => {
		expect(mensajeDeError(undefined)).toBe('Something went wrong.');
	});
});
