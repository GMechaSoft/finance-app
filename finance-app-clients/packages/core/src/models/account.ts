import type { Currency } from './currency';
import type { AccountType } from './account-type';

export interface Account {
	readonly id: string;
	readonly name: string;
	readonly type: AccountType;
	readonly personId: string;
	/** Current balance. It only moves through notes. */
	readonly balance: number;
	/** Opening balance. It never changes. */
	readonly initialBalance: number;
	readonly currency: Currency;
	/** Id of a `FinancialInstitution` of the catalog. Show its name, never the id. */
	readonly financialInstitutionId: string;
	/** ISO date (`YYYY-MM-DD`). */
	readonly cutoffDate: string;
	/** `null` when there is no remark. */
	readonly remarks: string | null;
}
