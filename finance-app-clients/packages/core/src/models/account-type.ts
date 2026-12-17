/** Account type. Numeric values match the API's `AccountType` enum, which is serialized as a number. */
export const AccountType = {
	Debit: 1,
	Credit: 2,
	Debt: 3,
	Investment: 4,
	Wallet: 5,
} as const;

export type AccountType = (typeof AccountType)[keyof typeof AccountType];
