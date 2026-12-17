/** Currency. Numeric values match the API's `Currency` enum, which is serialized as a number. */
export const Currency = {
	USD: 0,
	COP: 1,
} as const;

export type Currency = (typeof Currency)[keyof typeof Currency];
