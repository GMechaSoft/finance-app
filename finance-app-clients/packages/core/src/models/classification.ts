/** Broad class of a note, owned by the user. An inactive one stays on its notes but cannot be chosen again. */
export interface Categoria {
	readonly id: string;
	readonly nombre: string;
	readonly esActiva: boolean;
}

/** Detail inside a category, for example "Internet" in "Servicios". */
export interface Concepto {
	readonly id: string;
	readonly categoriaId: string;
	readonly nombre: string;
	readonly esActivo: boolean;
}
