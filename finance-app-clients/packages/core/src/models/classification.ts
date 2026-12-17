/** Broad class of a note, owned by the user. An inactive one stays on its notes but cannot be chosen again. */
export interface Category {
	readonly id: string;
	readonly name: string;
	readonly isActive: boolean;
}

/** Detail inside a category, for example "Internet" in "Servicios". */
export interface Concept {
	readonly id: string;
	readonly categoryId: string;
	readonly name: string;
	readonly isActive: boolean;
}
