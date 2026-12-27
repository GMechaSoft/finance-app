import {
    Currency,
    Person,
    AccountType,
    FinancialInstitutionType,
    NoteType,
    RateType,
    Rate,
    LoanType,
    AmortizationMethod,
    DayCountBasis,
    RateIndex,
    ScheduledMovementKind,
} from './models';

export const ACCOUNT_TYPE: Readonly<Record<AccountType, string>> = {
    [AccountType.Debit]: 'Ahorros o corriente',
    [AccountType.Credit]: 'Tarjeta de crédito',
    [AccountType.Debt]: 'Préstamo o deuda',
    [AccountType.Investment]: 'Inversión',
    [AccountType.Wallet]: 'Efectivo o billetera',
};

export const NOTE_TYPE: Readonly<Record<NoteType, string>> = {
    [NoteType.Debit]: 'Débito (sale)',
    [NoteType.Credit]: 'Crédito (entra)',
};

export const SCHEDULED_KIND: Readonly<Record<ScheduledMovementKind, string>> = {
    [ScheduledMovementKind.Income]: 'Ingreso',
    [ScheduledMovementKind.Expense]: 'Egreso',
    [ScheduledMovementKind.Transfer]: 'Transferencia',
};

export const CURRENCY: Readonly<Record<Currency, string>> = {
    [Currency.COP]: 'COP',
    [Currency.USD]: 'USD',
};

export const INSTITUTION_TYPE: Readonly<Record<FinancialInstitutionType, string>> = {
    [FinancialInstitutionType.Bank]: 'Bancos',
    [FinancialInstitutionType.DigitalWallet]: 'Billeteras digitales',
    [FinancialInstitutionType.Cash]: 'Efectivo',
    [FinancialInstitutionType.Other]: 'Otra',
};

export const RATE_TYPE: Readonly<Record<RateType, string>> = {
    [RateType.EffectiveAnnual]: 'Efectiva anual (EA)',
    [RateType.Monthly]: 'Mensual vencida (MV)',
    [RateType.NominalAnnual]: 'Nominal anual mes vencido (NMV)',
};

export const LOAN_TYPE: Readonly<Record<LoanType, string>> = {
    [LoanType.Personal]: 'Libre inversión',
    [LoanType.Mortgage]: 'Hipotecario',
    [LoanType.Vehicle]: 'Vehículo',
    [LoanType.Payroll]: 'Libranza',
    [LoanType.Student]: 'Educativo',
    [LoanType.Other]: 'Otro',
};

export const AMORTIZATION_METHOD: Readonly<Record<AmortizationMethod, string>> = {
    [AmortizationMethod.FixedInstalment]: 'Cuota fija (sistema francés)',
};

export const DAY_COUNT_BASIS: Readonly<Record<DayCountBasis, string>> = {
    [DayCountBasis.Thirty360]: 'Meses de 30 días (30/360)',
    [DayCountBasis.ActualDaysMonthlyRate]: 'Días reales sobre la tasa mensual',
    [DayCountBasis.ActualDaysEffectiveAnnual]: 'Días reales sobre la efectiva anual',
};

export const RATE_INDEX: Readonly<Record<RateIndex, string>> = {
    [RateIndex.Ibr]: 'IBR',
    [RateIndex.Dtf]: 'DTF',
    [RateIndex.Cpi]: 'IPC',
    [RateIndex.Other]: 'Otro',
};

/** The rate as the number that goes with its type. */
export function rateAs(rate: Rate, type: RateType): number {
    switch (type) {
        case RateType.Monthly:
            return rate.monthly;
        case RateType.NominalAnnual:
            return rate.nominalAnnual;
        default:
            return rate.effectiveAnnual;
    }
}

/** A rate in its three forms, such as "26,8242 % EA · 2 % MV · 24 % NMV". */
export function describeRate(rate: Rate): string {
    return `${formatRate(rate.effectiveAnnual)} EA · ${formatRate(rate.monthly)} MV · ${formatRate(rate.nominalAnnual)} NMV`;
}

/** Options of a `<select>` built from one of the label maps, whose keys are the numeric enum values. */
export function options<T extends number>(
    labels: Readonly<Record<T, string>>,
): { value: T; label: string }[] {
    return Object.entries<string>(labels).map(([value, label]) => ({
        value: Number(value) as T,
        label,
    }));
}

/** Amount with its currency, in the Colombian format. Always with cents: `Intl` would round them away for COP. */
export function formatMoney(amount: number, currency: Currency): string {
    return new Intl.NumberFormat('es-CO', {
        style: 'currency',
        currency: CURRENCY[currency],
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
    }).format(amount);
}

/** Amount with cents and no currency, for a value whose account is not decided yet. */
export function formatAmount(amount: number): string {
    return new Intl.NumberFormat('es-CO', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
    }).format(amount);
}

/** Month of an ISO date, as `YYYY-MM`. */
export function monthOf(iso: string): string {
    return iso.slice(0, 7);
}

/** Percentage with up to 4 decimals, such as "2,1 %". */
export function formatRate(percentage: number): string {
    return `${new Intl.NumberFormat('es-CO', { maximumFractionDigits: 4 }).format(percentage)} %`;
}

/** `YYYY-MM-DD` as `DD/MM/YYYY`. Works on the text: a `Date` would shift the day with the time zone. */
export function formatDate(iso: string): string {
    return iso.split('-').reverse().join('/');
}

/** Today in the user's time zone, as `YYYY-MM-DD`. */
export function todayIso(now: Date = new Date()): string {
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    return `${now.getFullYear()}-${month}-${day}`;
}

export function fullName(person: Person): string {
    return [person.name, person.middleName, person.firstSurname, person.secondSurname]
        .filter((part) => part !== null)
        .join(' ');
}

/** Value of an optional text field as the API expects it: blank means "no value", which is `null`. */
export function optionalText(text: string): string | null {
    return text.trim() === '' ? null : text.trim();
}
