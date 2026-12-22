import {
    Category,
    Purchase,
    Concept,
    Account,
    FinancialInstitution,
    StatementStatus,
    Statement,
    Currency,
    Note,
    Person,
    SessionDto,
    Card,
    AccountType,
    FinancialInstitutionType,
    NoteType,
    ScheduledMovement,
    ScheduledMovementKind,
} from '../core/models';

/** Data shared by the specs. The ids are recognizable, so a test can check that none reaches the screen. */
export const PERSON: Person = {
    id: 'id-person-1',
    name: 'Ana',
    middleName: null,
    firstSurname: 'Pérez',
    secondSurname: null,
};

export const BANK: FinancialInstitution = {
    id: 'id-institution-1',
    name: 'Bancolombia',
    type: FinancialInstitutionType.Bank,
};

export const CATEGORIES: Category[] = [
    { id: 'id-category-1', name: 'Estudios', isActive: false },
    { id: 'id-category-2', name: 'Hogar', isActive: true },
    { id: 'id-category-3', name: 'Servicios', isActive: true },
];

export const CONCEPTS: Concept[] = [
    { id: 'id-concept-1', categoryId: 'id-category-2', name: 'Arriendo', isActive: true },
    { id: 'id-concept-2', categoryId: 'id-category-3', name: 'Internet', isActive: true },
    { id: 'id-concept-3', categoryId: 'id-category-3', name: 'Telefonía', isActive: false },
];

export function testAccount(changes: Partial<Account> = {}): Account {
    return {
        id: 'id-account-1',
        name: 'Ahorros nómina',
        type: AccountType.Debit,
        personId: PERSON.id,
        balance: 150,
        currency: Currency.COP,
        financialInstitutionId: BANK.id,
        cutoffDate: '2026-12-30',
        remarks: null,
        ...changes,
    };
}

export const CARD: Card = {
    closingDay: 15,
    paymentDueDay: 5,
    creditLimit: 1000,
    owedBalance: 300,
    availableCredit: 700,
    purchaseRate: { effectiveAnnual: 26.824179, monthly: 2, nominalAnnual: 24 },
    advanceRate: { effectiveAnnual: 30, monthly: 2.210445, nominalAnnual: 26.5253 },
    nextClosingDate: '2027-01-15',
    nextPaymentDueDate: '2027-02-05',
};

/** 1200 in 3 instalments at 2 % a month; the first one is already billed. */
export const PURCHASE: Purchase = {
    id: 'id-purchase-1',
    date: '2026-12-05',
    description: 'Nevera',
    amount: 1200,
    instalmentCount: 3,
    rate: { effectiveAnnual: 26.8242, monthly: 2, nominalAnnual: 24 },
    isAdvance: false,
    filingNumber: null,
    categoryId: null,
    conceptId: null,
    instalmentAmount: 400,
    billedInstalments: 1,
    balance: 800,
    totalInterest: 32,
    prepaid: 0,
    prepayableAmount: 800,
    instalments: [
        {
            number: 1,
            closingDate: '2026-12-15',
            balance: 1200,
            amount: 400,
            interest: 8,
            total: 408,
        },
        {
            number: 2,
            closingDate: '2027-01-15',
            balance: 800,
            amount: 400,
            interest: 16,
            total: 416,
        },
        {
            number: 3,
            closingDate: '2027-02-15',
            balance: 400,
            amount: 400,
            interest: 8,
            total: 408,
        },
    ],
};

/** Statement that bills the first instalment of `PURCHASE`, closed and not paid. */
export const STATEMENT: Statement = {
    closingDate: '2026-12-15',
    previousClosingDate: '2026-11-15',
    nextClosingDate: '2027-01-15',
    paymentDueDate: '2027-01-05',
    status: StatementStatus.Pending,
    instalments: [
        {
            purchaseId: PURCHASE.id,
            date: PURCHASE.date,
            description: PURCHASE.description,
            isNew: true,
            number: 1,
            instalmentCount: 3,
            amount: 400,
            interest: 8,
            total: 408,
            remainingBalance: 800,
            prepaid: 0,
        },
    ],
    instalmentsAmount: 400,
    interest: 8,
    total: 408,
    registeredInterest: 0,
    previousBalance: 0,
    paid: 0,
    pending: 408,
};

/** A pending expense of the month with no account yet. */
export function testPlan(changes: Partial<ScheduledMovement> = {}): ScheduledMovement {
    return {
        id: 'id-plan-1',
        kind: ScheduledMovementKind.Expense,
        date: '2026-12-10',
        amount: 120,
        isEstimate: true,
        isPreviousMonth: false,
        comment: 'Internet',
        accountId: null,
        destinationAccountId: null,
        categoryId: 'id-category-3',
        conceptId: 'id-concept-2',
        isDone: false,
        noteId: null,
        doneDate: null,
        ...changes,
    };
}

export function testNote(changes: Partial<Note> = {}): Note {
    return {
        id: 'id-note-1',
        amount: 50,
        type: NoteType.Credit,
        date: '2026-12-02',
        comment: 'Salario',
        accountId: 'id-account-1',
        categoryId: null,
        conceptId: null,
        transferId: null,
        counterpartAccountId: null,
        instalmentCount: null,
        prepayment: null,
        ...changes,
    };
}

export function testSession(expiresAt = new Date(Date.now() + 60_000)): SessionDto {
    return {
        token: 'token-de-prueba',
        expiresAt: expiresAt.toISOString(),
        user: { id: 'id-user-1', name: 'Ana Pérez', userName: 'anaperez', email: 'ana@e.co' },
    };
}
