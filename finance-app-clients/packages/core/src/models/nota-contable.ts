import type { TipoNota } from './tipo-nota';

export interface NotaContable {
	readonly id: string;
	readonly valor: number;
	readonly tipo: TipoNota;
	/** ISO date (`YYYY-MM-DD`). */
	readonly fecha: string;
	/** `null` when there is no comment. */
	readonly comentario: string | null;
	readonly cuentaId: string;
	/** `null` when the note is not classified. */
	readonly categoriaId: string | null;
	/** Concept of that category; `null` when there is none. */
	readonly conceptoId: string | null;
	/** Same value in the two notes of a transfer; `null` when it is not part of one. */
	readonly transferenciaId: string | null;
	/** Account of the other note of the transfer. */
	readonly cuentaContraparteId: string | null;
	/** Instalments of a card purchase, which is always a debit; `null` in any other note. */
	readonly numeroCuotas: number | null;
}
