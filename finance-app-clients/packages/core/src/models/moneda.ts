/** Currency. Numeric values match the API's `Moneda` enum, which is serialized as a number. */
export const Moneda = {
	USD: 0,
	COP: 1,
} as const;

export type Moneda = (typeof Moneda)[keyof typeof Moneda];
