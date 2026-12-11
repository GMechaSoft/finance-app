export interface Persona {
	readonly id: string;
	readonly nombre: string;
	/** `null` when the person has no middle name. */
	readonly segundoNombre: string | null;
	readonly primerApellido: string;
	/** `null` when the person has no second surname. */
	readonly segundoApellido: string | null;
}
