/** Account type. Numeric values match the API's `TipoCuenta` enum, which is serialized as a number. */
export const TipoCuenta = {
	Debito: 1,
	Credito: 2,
	Deuda: 3,
	Inversion: 4,
	Billetera: 5,
} as const;

export type TipoCuenta = (typeof TipoCuenta)[keyof typeof TipoCuenta];
