/** Kind of financial entity. Numeric values match the API's `TipoEntidadFinanciera` enum. */
export const TipoEntidadFinanciera = {
	Banco: 1,
	BilleteraDigital: 2,
	Efectivo: 3,
	Otra: 4,
} as const;

export type TipoEntidadFinanciera = (typeof TipoEntidadFinanciera)[keyof typeof TipoEntidadFinanciera];

/** Entry of the catalog of places where an account's money is held. Read-only, shared by every user. */
export interface EntidadFinanciera {
	readonly id: string;
	readonly nombre: string;
	readonly tipo: TipoEntidadFinanciera;
}
