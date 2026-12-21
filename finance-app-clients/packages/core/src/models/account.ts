import type { Currency } from './currency';
import type { AccountType } from './account-type';

export interface Account {
	readonly id: string;
	readonly name: string;
	readonly type: AccountType;
	readonly personId: string;
	/** Current balance: the sum of its notes. A new account starts at 0. */
	readonly balance: number;
	readonly currency: Currency;
	/** Id of a `FinancialInstitution` of the catalog. Show its name, never the id. */
	readonly financialInstitutionId: string;
	/** ISO date (`YYYY-MM-DD`). */
	readonly cutoffDate: string;
	/** `null` when there is no remark. */
	readonly remarks: string | null;
}
