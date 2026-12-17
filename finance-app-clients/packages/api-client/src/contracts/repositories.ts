import type { Categoria, Concepto, CuentaContable, EntidadFinanciera, NotaContable, Persona } from '@finance/core';

/** Fields the client sends to create or update a record; the id is assigned by the server. */
export type PersonaInput = Omit<Persona, 'id'>;
/** `saldo` is the opening balance on create; afterwards it only moves through notes. */
export type CuentaInput = Omit<CuentaContable, 'id' | 'saldoInicial'>;
export type NotaInput = Omit<NotaContable, 'id' | 'transferenciaId' | 'cuentaContraparteId' | 'numeroCuotas'>;

export interface TransferenciaInput {
	readonly cuentaOrigenId: string;
	readonly cuentaDestinoId: string;
	readonly valor: number;
	/** ISO date (`YYYY-MM-DD`). */
	readonly fecha: string;
	readonly comentario: string | null;
}

/** The debit note in the origin and the credit note in the destination. */
export interface Transferencia {
	readonly origen: NotaContable;
	readonly destino: NotaContable;
}

export interface PersonasRepository {
	listar(signal?: AbortSignal): Promise<Persona[]>;
	obtener(id: string, signal?: AbortSignal): Promise<Persona>;
	registrar(persona: PersonaInput, signal?: AbortSignal): Promise<Persona>;
	actualizar(id: string, persona: PersonaInput, signal?: AbortSignal): Promise<Persona>;
	eliminar(id: string, signal?: AbortSignal): Promise<void>;
	listarCuentas(id: string, signal?: AbortSignal): Promise<CuentaContable[]>;
}

export interface CuentasRepository {
	listar(personaId?: string, signal?: AbortSignal): Promise<CuentaContable[]>;
	obtener(id: string, signal?: AbortSignal): Promise<CuentaContable>;
	registrar(cuenta: CuentaInput, signal?: AbortSignal): Promise<CuentaContable>;
	actualizar(id: string, cuenta: CuentaInput, signal?: AbortSignal): Promise<CuentaContable>;
	eliminar(id: string, signal?: AbortSignal): Promise<void>;
	listarNotas(id: string, signal?: AbortSignal): Promise<NotaContable[]>;
	/** Sets the balance to the opening balance plus the sum of its notes. */
	recalcularSaldo(id: string, signal?: AbortSignal): Promise<CuentaContable>;
}

/** Read-only catalog, ordered by type and then by name. */
export interface EntidadesFinancierasRepository {
	listar(signal?: AbortSignal): Promise<EntidadFinanciera[]>;
}

/** Categories and concepts of the user, active or not, ordered by name. */
export interface ClasificacionRepository {
	listarCategorias(signal?: AbortSignal): Promise<Categoria[]>;
	listarConceptos(signal?: AbortSignal): Promise<Concepto[]>;
}

export interface NotasRepository {
	listar(cuentaId?: string, signal?: AbortSignal): Promise<NotaContable[]>;
	obtener(id: string, signal?: AbortSignal): Promise<NotaContable>;
	registrar(nota: NotaInput, signal?: AbortSignal): Promise<NotaContable>;
	transferir(transferencia: TransferenciaInput, signal?: AbortSignal): Promise<Transferencia>;
	/** In a transfer, the value, the date and the comment also change in the other note. */
	actualizar(id: string, nota: NotaInput, signal?: AbortSignal): Promise<NotaContable>;
	/** In a transfer, the other note is deleted as well. */
	eliminar(id: string, signal?: AbortSignal): Promise<void>;
}
