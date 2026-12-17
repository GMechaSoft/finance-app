/** API contracts. Enums travel as numbers, dates as `YYYY-MM-DD` and a missing value as `null`. */

export const AccountType = { Debit: 1, Credit: 2, Debt: 3, Investment: 4, Wallet: 5 } as const;
export type AccountType = (typeof AccountType)[keyof typeof AccountType];

export const NoteType = { Debit: 1, Credit: 2 } as const;
export type NoteType = (typeof NoteType)[keyof typeof NoteType];

export const Currency = { USD: 0, COP: 1 } as const;
export type Currency = (typeof Currency)[keyof typeof Currency];

export const FinancialInstitutionType = {
    Bank: 1,
    DigitalWallet: 2,
    Cash: 3,
    Other: 4,
} as const;
export type FinancialInstitutionType =
    (typeof FinancialInstitutionType)[keyof typeof FinancialInstitutionType];

export interface UserProfile {
    readonly id: string;
    readonly name: string;
    readonly userName: string;
    readonly email: string;
}

export interface SessionDto {
    readonly token: string;
    /** UTC instant at which the token expires (ISO 8601). */
    readonly expiresAt: string;
    readonly user: UserProfile;
}

export interface Person {
    readonly id: string;
    readonly name: string;
    readonly middleName: string | null;
    readonly firstSurname: string;
    readonly secondSurname: string | null;
}

export interface FinancialInstitution {
    readonly id: string;
    readonly name: string;
    readonly type: FinancialInstitutionType;
}

export interface Account {
    readonly id: string;
    readonly name: string;
    readonly type: AccountType;
    readonly personId: string;
    readonly balance: number;
    readonly initialBalance: number;
    readonly currency: Currency;
    readonly financialInstitutionId: string;
    readonly cutoffDate: string;
    readonly remarks: string | null;
}

export const RateType = { EffectiveAnnual: 1, Monthly: 2 } as const;
export type RateType = (typeof RateType)[keyof typeof RateType];

/** The same rate in its two forms, as percentages: 28.5 means 28.5 %. */
export interface Rate {
    readonly effectiveAnnual: number;
    readonly monthly: number;
}

/** Data that only a credit card account has. */
export interface Card {
    readonly closingDay: number;
    readonly paymentDueDay: number;
    readonly creditLimit: number;
    readonly owedBalance: number;
    /** Negative when the card is overdrawn. */
    readonly availableCredit: number;
    readonly purchaseRate: Rate;
    readonly advanceRate: Rate;
    readonly nextClosingDate: string;
    readonly nextPaymentDueDate: string;
}

export interface RateInput {
    readonly value: number;
    readonly type: RateType;
}

export interface CardInput {
    readonly closingDay: number;
    readonly paymentDueDay: number;
    readonly creditLimit: number;
    readonly purchaseRate: RateInput;
    readonly advanceRate: RateInput;
}

/** Instalment of a purchase, billed in the statement of `closingDate`. */
export interface Instalment {
    readonly number: number;
    readonly closingDate: string;
    /** Pending of the purchase before this instalment. */
    readonly balance: number;
    readonly amount: number;
    readonly interest: number;
    readonly total: number;
}

export interface PurchaseInput {
    readonly amount: number;
    readonly date: string;
    readonly description: string | null;
    readonly instalmentCount: number;
    /** Annual or monthly; the API computes and stores the monthly one. */
    readonly rate: RateInput;
    readonly isAdvance: boolean;
    readonly filingNumber: string | null;
    readonly categoryId: string | null;
    readonly conceptId: string | null;
}

/** Purchase or cash advance of a card. It is also a movement of the account, with the same id. */
export interface Purchase extends Omit<PurchaseInput, 'rate'> {
    readonly id: string;
    /** `null` in a debit registered as a plain movement. */
    readonly rate: Rate | null;
    readonly instalmentAmount: number;
    readonly billedInstalments: number;
    readonly balance: number;
    readonly totalInterest: number;
    readonly instalments: Instalment[];
}

/** Open: not closed yet. Pending and overdue: closed, with something left to pay. */
export const StatementStatus = { Open: 1, Pending: 2, Overdue: 3, Paid: 4 } as const;
export type StatementStatus = (typeof StatementStatus)[keyof typeof StatementStatus];

export interface StatementInstalment {
    readonly purchaseId: string;
    readonly date: string;
    readonly description: string | null;
    /** First instalment: the purchase is new in this statement. */
    readonly isNew: boolean;
    readonly number: number;
    readonly instalmentCount: number;
    readonly amount: number;
    readonly interest: number;
    readonly total: number;
    readonly remainingBalance: number;
}

/** What a card bills on a statement date, and how much of it is paid. */
export interface Statement {
    readonly closingDate: string;
    readonly previousClosingDate: string;
    readonly nextClosingDate: string;
    readonly paymentDueDate: string;
    readonly status: StatementStatus;
    readonly instalments: StatementInstalment[];
    readonly instalmentsAmount: number;
    readonly interest: number;
    readonly total: number;
    /** Interest already charged to the balance of the card. */
    readonly registeredInterest: number;
    /** Unpaid when it closed; negative when the payments were ahead. */
    readonly previousBalance: number;
    /** Part of the payments received after it closed that covers it. */
    readonly paid: number;
    readonly pending: number;
}

export interface Note {
    readonly id: string;
    readonly amount: number;
    readonly type: NoteType;
    readonly date: string;
    readonly comment: string | null;
    readonly accountId: string;
    readonly categoryId: string | null;
    /** Only with its category. */
    readonly conceptId: string | null;
    /** Same value in the two movements of a transfer; `null` if it is not part of one. */
    readonly transferId: string | null;
    /** Account of the other movement of the transfer. */
    readonly counterpartAccountId: string | null;
    /** Instalments of a card purchase, which is always a debit; `null` in any other movement. */
    readonly instalmentCount: number | null;
}

/** An inactive one stays on its movements but cannot be chosen again. */
export interface Category {
    readonly id: string;
    readonly name: string;
    readonly isActive: boolean;
}

/** Detail inside a category, for example "Internet" in "Servicios". */
export interface Concept {
    readonly id: string;
    readonly categoryId: string;
    readonly name: string;
    readonly isActive: boolean;
}

export type PersonInput = Omit<Person, 'id'>;
/** `balance` is the opening balance on create; the API ignores it (and the owner) on update. */
export type AccountInput = Omit<Account, 'id' | 'initialBalance'>;
/** The API ignores the account on update: a note never moves to another account. */
export type NoteInput = Omit<
    Note,
    'id' | 'transferId' | 'counterpartAccountId' | 'instalmentCount'
>;

/** Creates a debit in the origin and a credit in the destination, linked. */
export interface TransferInput {
    readonly sourceAccountId: string;
    readonly destinationAccountId: string;
    readonly amount: number;
    readonly date: string;
    readonly comment: string | null;
}
