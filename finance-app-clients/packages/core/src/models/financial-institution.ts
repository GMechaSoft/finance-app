/** Kind of financial institution. Numeric values match the API's `FinancialInstitutionType` enum. */
export const FinancialInstitutionType = {
	Bank: 1,
	DigitalWallet: 2,
	Cash: 3,
	Other: 4,
} as const;

export type FinancialInstitutionType = (typeof FinancialInstitutionType)[keyof typeof FinancialInstitutionType];

/** Entry of the catalog of places where an account's money is held. Read-only, shared by every user. */
export interface FinancialInstitution {
	readonly id: string;
	readonly name: string;
	readonly type: FinancialInstitutionType;
}
