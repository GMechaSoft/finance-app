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
}
