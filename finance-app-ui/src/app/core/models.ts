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
    readonly currency: Currency;
    readonly financialInstitutionId: string;
    readonly cutoffDate: string;
    readonly remarks: string | null;
}

/** Effective annual (EA), monthly (MV) or nominal annual paid monthly (NMV, twelve times the monthly one). */
export const RateType = { EffectiveAnnual: 1, Monthly: 2, NominalAnnual: 3 } as const;
export type RateType = (typeof RateType)[keyof typeof RateType];

/** The same rate in its three forms, as percentages: 28.5 means 28.5 %. */
export interface Rate {
    readonly effectiveAnnual: number;
    readonly monthly: number;
    readonly nominalAnnual: number;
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

export const LoanType = {
    Personal: 1,
    Mortgage: 2,
    Vehicle: 3,
    Payroll: 4,
    Student: 5,
    Other: 6,
} as const;
export type LoanType = (typeof LoanType)[keyof typeof LoanType];

/** Only the fixed instalment (French system) for now. */
export const AmortizationMethod = { FixedInstalment: 1 } as const;
export type AmortizationMethod = (typeof AmortizationMethod)[keyof typeof AmortizationMethod];

export const DayCountBasis = {
    Thirty360: 1,
    ActualDaysMonthlyRate: 2,
    ActualDaysEffectiveAnnual: 3,
} as const;
export type DayCountBasis = (typeof DayCountBasis)[keyof typeof DayCountBasis];

export const RateIndex = { Ibr: 1, Dtf: 2, Cpi: 3, Other: 4 } as const;
export type RateIndex = (typeof RateIndex)[keyof typeof RateIndex];

/** Conditions of a loan as they are typed. Index and spread go only with a variable rate. */
export interface LoanInput {
    readonly type: LoanType;
    readonly principal: number;
    readonly disbursementDate: string;
    readonly firstPaymentDate: string;
    readonly paymentDay: number;
    readonly instalmentCount: number;
    readonly method: AmortizationMethod;
    readonly rate: RateInput;
    readonly isVariableRate: boolean;
    readonly rateIndex: RateIndex | null;
    readonly spread: number | null;
    readonly dayCountBasis: DayCountBasis;
    /** 0 rounds to the peso. */
    readonly roundingDecimals: number;
}

/** Conditions of a loan account, with its expected regular payment and what the account owes now. */
export interface Loan extends Omit<LoanInput, 'rate'> {
    readonly rate: Rate;
    readonly regularPayment: number;
    readonly owedBalance: number;
}

/** Expected instalment of a loan. `principal` is negative when the interest is more than the payment. */
export interface LoanInstalment {
    readonly number: number;
    readonly dueDate: string;
    readonly days: number;
    readonly openingBalance: number;
    readonly payment: number;
    readonly interest: number;
    readonly principal: number;
    readonly closingBalance: number;
    /** Principal paid early in its period. */
    readonly prepaid: number;
}

/** Expected instalments of a loan, computed by the API from its conditions. */
export interface LoanSchedule {
    readonly regularPayment: number;
    /** What the last payment differs from the regular one. */
    readonly finalAdjustment: number;
    readonly totalInterest: number;
    readonly totalPaid: number;
    /** Principal paid early. */
    readonly totalPrepaid: number;
    readonly instalments: LoanInstalment[];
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
    /** Principal paid early. */
    readonly prepaid: number;
    /** Most that can be paid early today. */
    readonly prepayableAmount: number;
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
    /** Principal of the purchase paid early in the period. */
    readonly prepaid: number;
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
    /** Set on an early payment of principal. */
    readonly prepayment: Prepayment | null;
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
/** A new account starts at 0; the API ignores the owner on update. */
export type AccountInput = Omit<Account, 'id' | 'balance'>;
/** The API ignores the account on update: a note never moves to another account. */
export type NoteInput = Omit<
    Note,
    'id' | 'transferId' | 'counterpartAccountId' | 'instalmentCount' | 'prepayment'
>;

/** Creates a debit in the origin and a credit in the destination, linked. */
export interface TransferInput {
    readonly sourceAccountId: string;
    readonly destinationAccountId: string;
    readonly amount: number;
    readonly date: string;
    readonly comment: string | null;
}

export const ScheduledMovementKind = { Income: 1, Expense: 2, Transfer: 3 } as const;
export type ScheduledMovementKind =
    (typeof ScheduledMovementKind)[keyof typeof ScheduledMovementKind];

/** A plan for the month (ADR-0022): it moves no balance until it is marked done. */
export interface ScheduledMovement {
    readonly id: string;
    readonly kind: ScheduledMovementKind;
    readonly date: string;
    /** Planned amount; the real one is in its movement once it is done. */
    readonly amount: number;
    readonly isEstimate: boolean;
    readonly isPreviousMonth: boolean;
    readonly comment: string | null;
    /** Where it is paid from or received into (origin of a transfer); `null` while it is not decided. */
    readonly accountId: string | null;
    /** Only in a transfer; `null` while it is not decided. */
    readonly destinationAccountId: string | null;
    readonly categoryId: string | null;
    readonly conceptId: string | null;
    readonly isDone: boolean;
    /** Movement it produced; `null` while it is pending. */
    readonly noteId: string | null;
    readonly doneDate: string | null;
}

export type ScheduledMovementInput = Omit<
    ScheduledMovement,
    'id' | 'isDone' | 'noteId' | 'doneDate'
>;

/** The real values of a plan when it is done. */
export interface ScheduledMovementDone {
    readonly amount: number;
    readonly date: string;
    readonly accountId: string;
    /** Only for a transfer. */
    readonly destinationAccountId: string | null;
}

/** What an early payment of principal changes in what is left to pay. */
export const PrepaymentEffect = { ReduceTerm: 1, ReduceInstalment: 2 } as const;
export type PrepaymentEffect = (typeof PrepaymentEffect)[keyof typeof PrepaymentEffect];

export interface Prepayment {
    readonly effect: PrepaymentEffect;
    /** The card purchase it pays; `null` on a loan. */
    readonly purchaseId: string | null;
}

/** What is paid early and when. */
export interface PrepaymentInput {
    readonly purchaseId: string | null;
    readonly amount: number;
    readonly date: string;
}

export interface NewPrepayment extends PrepaymentInput {
    readonly effect: PrepaymentEffect;
    /** Account the money comes from; `null` to register it only on the card or loan. */
    readonly sourceAccountId: string | null;
}

/** What is left to pay from the date of an early payment on. */
export interface PlanOutlook {
    readonly instalmentsLeft: number;
    readonly nextInstalment: number;
    readonly remainingInterest: number;
    readonly lastDate: string | null;
}

export interface PrepaymentOptions {
    readonly available: number;
    readonly current: PlanOutlook;
    readonly reduceTerm: PlanOutlook;
    readonly reduceInstalment: PlanOutlook;
}
