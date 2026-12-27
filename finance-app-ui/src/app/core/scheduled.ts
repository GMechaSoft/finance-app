import { describeClassification } from './classification';
import { formatAmount, formatDate, formatMoney, SCHEDULED_KIND } from './format';
import { Account, Category, Concept, ScheduledMovement, ScheduledMovementKind } from './models';

/** A plan as a row of a list: what the user reads, with no ids. */
export interface ScheduledRow {
    readonly plan: ScheduledMovement;
    readonly date: string;
    readonly kind: string;
    /** "Desde Ahorros hacia Tarjeta Visa", "En Ahorros", or "Cuenta por elegir". */
    readonly accounts: string;
    readonly classification: string;
    /** Planned amount, with the currency of its account when it has one. */
    readonly money: string;
    /** Money that leaves: an expense, or a transfer out of the account the list is about. */
    readonly out: boolean;
    /** "Estimado · Mes vencido", or nothing. */
    readonly flags: string;
}

/**
 * Describes the plans for a list, keeping the API order (oldest first). `viewpoint` is the account the list is about:
 * a transfer has a sign only from one of its accounts.
 */
export function describeScheduled(
    plans: readonly ScheduledMovement[],
    accounts: readonly Account[],
    categories: readonly Category[],
    concepts: readonly Concept[],
    viewpoint: string | null = null,
): ScheduledRow[] {
    const nameOf = (id: string | null) => accounts.find((a) => a.id === id)?.name ?? null;
    return plans.map((plan) => {
        const currency = accounts.find(
            (a) => a.id === (plan.accountId ?? plan.destinationAccountId),
        )?.currency;
        return {
            plan,
            date: formatDate(plan.date),
            kind: SCHEDULED_KIND[plan.kind],
            accounts: describeAccounts(
                plan,
                nameOf(plan.accountId),
                nameOf(plan.destinationAccountId),
            ),
            classification: describeClassification(plan, categories, concepts),
            money:
                signOf(plan, viewpoint) +
                (currency === undefined
                    ? formatAmount(plan.amount)
                    : formatMoney(plan.amount, currency)),
            out: signOf(plan, viewpoint) === '−',
            flags: [plan.isEstimate ? 'Estimado' : '', plan.isPreviousMonth ? 'Mes vencido' : '']
                .filter((flag) => flag !== '')
                .join(' · '),
        };
    });
}

/** "+" for money in, "−" for money out, nothing for a transfer seen from outside its accounts. */
function signOf(plan: ScheduledMovement, viewpoint: string | null): string {
    switch (plan.kind) {
        case ScheduledMovementKind.Income:
            return '+';
        case ScheduledMovementKind.Expense:
            return '−';
        default:
            if (viewpoint !== null && viewpoint === plan.destinationAccountId) return '+';
            if (viewpoint !== null && viewpoint === plan.accountId) return '−';
            return '';
    }
}

/** A done plan keeps its planned accounts, so a missing one was not planned rather than still to choose. */
function describeAccounts(
    plan: ScheduledMovement,
    account: string | null,
    destination: string | null,
): string {
    const missing = plan.isDone ? 'sin cuenta planeada' : 'cuenta por elegir';
    if (plan.kind !== ScheduledMovementKind.Transfer)
        return account === null ? missing[0].toUpperCase() + missing.slice(1) : `En ${account}`;
    return `Desde ${account ?? missing} hacia ${destination ?? missing}`;
}
