import { DomainError, Moneda, TipoCuenta, TipoNota } from '@finance/core';
import type { CuentaContable, NotaContable, Persona } from '@finance/core';

export const TIPO_CUENTA_LABEL: Readonly<Record<TipoCuenta, string>> = {
	[TipoCuenta.Debito]: 'Debit',
	[TipoCuenta.Credito]: 'Credit',
	[TipoCuenta.Deuda]: 'Debt',
	[TipoCuenta.Inversion]: 'Investment',
	[TipoCuenta.Billetera]: 'Wallet',
};

export const TIPO_NOTA_LABEL: Readonly<Record<TipoNota, string>> = {
	[TipoNota.Debito]: 'Debit',
	[TipoNota.Credito]: 'Credit',
};

export const MONEDA_LABEL: Readonly<Record<Moneda, string>> = {
	[Moneda.USD]: 'USD',
	[Moneda.COP]: 'COP',
};

export function nombreCompleto(persona: Persona): string {
	return [persona.nombre, persona.segundoNombre, persona.primerApellido, persona.segundoApellido]
		.filter((part): part is string => part !== null && part.trim() !== '')
		.join(' ');
}

/** Text of an optional field as the API expects it: blank means "no value", which is `null`, never `''`. */
export function textoOpcional(valor: string): string | null {
	return valor.trim() === '' ? null : valor;
}

export function formatearImporte(valor: number, moneda: Moneda): string {
	return `${valor.toFixed(2)} ${MONEDA_LABEL[moneda]}`;
}

/** Signed amount of a note as the user reads it: credits add (+), debits subtract (−). */
export function formatearNota(nota: NotaContable, moneda: Moneda): string {
	const signo = nota.tipo === TipoNota.Credito ? '+' : '−';
	return `${signo}${formatearImporte(nota.valor, moneda)}`;
}

export function etiquetaDeCuenta(cuenta: CuentaContable): string {
	return `${cuenta.nombre} · ${TIPO_CUENTA_LABEL[cuenta.tipo]}`;
}

export function hoyIso(now: Date = new Date()): string {
	const mes = String(now.getMonth() + 1).padStart(2, '0');
	const dia = String(now.getDate()).padStart(2, '0');
	return `${now.getFullYear()}-${mes}-${dia}`;
}

const FECHA_ISO = /^\d{4}-\d{2}-\d{2}$/;

export function esFechaIso(texto: string): boolean {
	if (!FECHA_ISO.test(texto)) return false;
	const fecha = new Date(`${texto}T00:00:00Z`);
	return !Number.isNaN(fecha.getTime()) && fecha.toISOString().startsWith(texto);
}

/** Parses a decimal typed by the user (comma or dot). Returns `undefined` when it is not a number. */
export function parsearImporte(texto: string): number | undefined {
	const limpio = texto.trim().replace(',', '.');
	if (!/^-?\d+(\.\d+)?$/.test(limpio)) return undefined;
	return Number(limpio);
}

/** Text to show for any thrown value; validation errors list every message the API returned. */
export function mensajeDeError(error: unknown): string {
	if (error instanceof DomainError && 'validations' in error) {
		const validations = (error as { validations: readonly string[] }).validations;
		if (validations.length > 0) return validations.join('\n');
	}
	if (error instanceof Error && error.message !== '') return error.message;
	return 'Something went wrong.';
}
