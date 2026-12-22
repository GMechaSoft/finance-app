import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { map, Observable, of, switchMap } from 'rxjs';
import { errorMessage } from '../../core/errors';
import {
    AMORTIZATION_METHOD,
    DAY_COUNT_BASIS,
    describeRate,
    formatDate,
    formatMoney,
    LOAN_TYPE,
    RATE_INDEX,
} from '../../core/format';
import { Account, AccountType, Loan, LoanSchedule } from '../../core/models';
import { accountSlugs } from '../../core/slugs';
import { Accounts } from '../../services/accounts';
import { Loans } from '../../services/loans';
import { PrepaymentForm } from '../prepayment/prepayment-form';
import { LoanForm } from './loan-form';

interface LoanData {
    readonly account: Account;
    readonly loan: Loan | null;
    readonly schedule: LoanSchedule | null;
}

/** Conditions of a loan account and the instalments they give. */
@Component({
    selector: 'app-loan-page',
    imports: [LoanForm, PrepaymentForm, RouterLink],
    templateUrl: './loan-page.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoanPage implements OnInit {
    private readonly accounts = inject(Accounts);
    private readonly loans = inject(Loans);

    /** URL segment of the account (see `accountSlugs`). */
    readonly slug = input.required<string>();

    protected readonly account = signal<Account | null>(null);
    protected readonly loan = signal<Loan | null>(null);
    protected readonly schedule = signal<LoanSchedule | null>(null);
    protected readonly loading = signal(true);
    protected readonly editing = signal(false);
    protected readonly prepaying = signal(false);
    /** Every account of the user: an early payment can come from another one. */
    protected readonly all = signal<Account[]>([]);
    protected readonly busy = signal(false);
    protected readonly error = signal<string | null>(null);

    protected readonly summary = computed(() => {
        const [account, loan] = [this.account(), this.loan()];
        if (account === null || loan === null) return null;
        const money = (amount: number): string => formatMoney(amount, account.currency);
        const rate =
            loan.rateIndex === null
                ? `${describeRate(loan.rate)} (fija)`
                : `${describeRate(loan.rate)} (variable: ${RATE_INDEX[loan.rateIndex]} + ${loan.spread} puntos)`;
        return {
            regularPayment: money(loan.regularPayment),
            data: [
                ['Tipo', LOAN_TYPE[loan.type]],
                ['Monto desembolsado', money(loan.principal)],
                ['Deuda según la cuenta', money(loan.owedBalance)],
                ['Desembolso', formatDate(loan.disbursementDate)],
                ['Primera cuota', formatDate(loan.firstPaymentDate)],
                ['Día de pago', String(loan.paymentDay)],
                ['Plazo', `${loan.instalmentCount} cuotas`],
                ['Método', AMORTIZATION_METHOD[loan.method]],
                ['Tasa', rate],
                ['Cálculo del interés', DAY_COUNT_BASIS[loan.dayCountBasis]],
                [
                    'Redondeo',
                    loan.roundingDecimals === 0 ? 'Al peso' : `${loan.roundingDecimals} decimales`,
                ],
            ],
        };
    });

    protected readonly table = computed(() => {
        const [account, schedule] = [this.account(), this.schedule()];
        if (account === null || schedule === null) return null;
        const money = (amount: number): string => formatMoney(amount, account.currency);
        return {
            totalInterest: money(schedule.totalInterest),
            totalPaid: money(schedule.totalPaid),
            totalPrepaid: schedule.totalPrepaid > 0 ? money(schedule.totalPrepaid) : null,
            finalAdjustment:
                schedule.finalAdjustment === 0 ? null : money(schedule.finalAdjustment),
            rows: schedule.instalments.map((instalment) => ({
                number: instalment.number,
                dueDate: formatDate(instalment.dueDate),
                days: instalment.days,
                openingBalance: money(instalment.openingBalance),
                payment: money(instalment.payment),
                interest: money(instalment.interest),
                principal: money(instalment.principal),
                prepaid: instalment.prepaid > 0 ? money(instalment.prepaid) : null,
                closingBalance: money(instalment.closingBalance),
            })),
        };
    });

    ngOnInit(): void {
        this.accounts
            .list()
            .pipe(
                switchMap((accounts) => {
                    this.all.set(accounts);
                    const slugs = accountSlugs(accounts);
                    const account = accounts.find(
                        (a) => slugs.get(a.id) === this.slug() && a.type === AccountType.Debt,
                    );
                    return account === undefined ? of(null) : this.read(account);
                }),
            )
            .subscribe({
                next: (data) => {
                    this.show(data);
                    this.loading.set(false);
                },
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.loading.set(false);
                },
            });
    }

    protected saved(account: Account): void {
        this.editing.set(false);
        this.prepaying.set(false);
        this.busy.set(true);
        this.read(account).subscribe({
            next: (data) => {
                this.show(data);
                this.busy.set(false);
            },
            error: (error: unknown) => {
                this.error.set(errorMessage(error));
                this.busy.set(false);
            },
        });
    }

    protected removeData(account: Account): void {
        if (
            !confirm(
                '¿Quitar las condiciones del crédito? La cuenta y sus movimientos se conservan.',
            )
        )
            return;
        this.busy.set(true);
        this.error.set(null);
        this.loans.delete(account.id).subscribe({
            next: () => {
                this.busy.set(false);
                this.loan.set(null);
                this.schedule.set(null);
            },
            error: (error: unknown) => {
                this.busy.set(false);
                this.error.set(errorMessage(error));
            },
        });
    }

    /** The schedule is only there once the conditions are stored. */
    private read(account: Account): Observable<LoanData> {
        return this.loans.get(account.id).pipe(
            switchMap((loan) => {
                const expected: Observable<LoanSchedule | null> =
                    loan === null ? of(null) : this.loans.schedule(account.id);
                return expected.pipe(map((schedule) => ({ account, loan, schedule })));
            }),
        );
    }

    private show(data: LoanData | null): void {
        this.account.set(data?.account ?? null);
        this.loan.set(data?.loan ?? null);
        this.schedule.set(data?.schedule ?? null);
    }
}
