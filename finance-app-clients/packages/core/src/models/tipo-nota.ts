/** Note type. Numeric values match the API's `TipoNota` enum, which is serialized as a number. */
export const TipoNota = {
	Debito: 1,
	Credito: 2,
} as const;

export type TipoNota = (typeof TipoNota)[keyof typeof TipoNota];
