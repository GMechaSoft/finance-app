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
import { EMPTY, forkJoin, Observable, switchMap } from 'rxjs';
import { errorMessage } from '../../core/errors';
import { formatDate, formatMoney, monthOf } from '../../core/format';
import { Account, StatementStatus, Statement, AccountType } from '../../core/models';
import { accountSlugs } from '../../core/slugs';
import { Accounts } from '../../services/accounts';
import { Cards } from '../../services/cards';
import { PaymentForm } from './payment-form';

interface StatementData {
    readonly accounts: Account[];
    readonly statement: Statement;
}

/** Statement of a card: what it bills, until when it must be paid, and its payment. Opens the last one closed. */
@Component({
    selector: 'app-statement-page',
    imports: [PaymentForm, RouterLink],
    templateUrl: './statement-page.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatementPage implements OnInit {
    private readonly accountsService = inject(Accounts);
    private readonly cards = inject(Cards);

    /** URL segment of the account (see `accountSlugs`). */
    readonly slug = input.required<string>();

    protected readonly accounts = signal<Account[]>([]);
    protected readonly statement = signal<Statement | null>(null);
    protected readonly loading = signal(true);
    protected readonly busy = signal(false);
    protected readonly paying = signal(false);
    protected readonly error = signal<string | null>(null);
    /** The payment that was scheduled, with the month where it is listed. */
    protected readonly scheduled = signal<{ text: string; month: string } | null>(null);

    protected readonly account = computed(() => {
        const slugs = accountSlugs(this.accounts());
        return this.accounts().find(
            (c) => slugs.get(c.id) === this.slug() && c.type === AccountType.Credit,
        );
    });

    protected readonly view = computed(() => {
        const [account, statement] = [this.account(), this.statement()];
        if (account === undefined || statement === null) return null;
        const money = (amount: number) => formatMoney(amount, account.currency);
        const { status, previousBalance, registeredInterest } = statement;
        const closed = status !== StatementStatus.Open;
        // What the bank charged replaces the computed interest, once it is registered.
        const replaced = registeredInterest > 0 && registeredInterest !== statement.interest;
        return {
            closingDate: formatDate(statement.closingDate),
            notice: this.noticeFor(statement, money),
            alert: status === StatementStatus.Overdue,
            pending: money(statement.pending),
            data: [
                ['Pago hasta', formatDate(statement.paymentDueDate)],
                ['Total del mes', money(statement.total)],
                ...(previousBalance > 0 ? [['Sin pagar de antes', money(previousBalance)]] : []),
                ...(previousBalance < 0 ? [['Saldo a favor', money(-previousBalance)]] : []),
                ['Pagado', money(statement.paid)],
            ],
            instalments: statement.instalments.map((instalment) => ({
                instalment,
                date: formatDate(instalment.date),
                number: `${instalment.number} de ${instalment.instalmentCount}`,
                amount: money(instalment.amount),
                interest: money(instalment.interest),
                total: money(instalment.total),
                remainingBalance: money(instalment.remainingBalance),
                prepaid: instalment.prepaid > 0 ? money(instalment.prepaid) : null,
            })),
            instalmentsAmount: money(statement.instalmentsAmount),
            interest: money(replaced ? registeredInterest : statement.interest),
            computedInterest: replaced ? money(statement.interest) : null,
            total: money(statement.total),
            canPay: status !== StatementStatus.Open && statement.pending > 0,
            // While it is open the interest can still change, so the API does not register it.
            interestMissing: closed && registeredInterest === 0 && statement.interest > 0,
            useComputed: closed && replaced,
        };
    });

    ngOnInit(): void {
        this.accountsService
            .list()
            .pipe(
                switchMap((accounts) => {
                    this.accounts.set(accounts);
                    const account = this.account();
                    return account === undefined ? EMPTY : this.cards.statement(account.id);
                }),
            )
            .subscribe({
                next: (statement) => this.statement.set(statement),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.loading.set(false);
                },
                complete: () => this.loading.set(false),
            });
    }

    /** Shows the statement of another date. */
    protected open(account: Account, closingDate: string): void {
        this.paying.set(false);
        this.scheduled.set(null);
        this.run(this.cards.statement(account.id, closingDate), (e) => this.statement.set(e));
    }

    protected registerInterest(account: Account, { closingDate }: Statement): void {
        this.run(this.cards.registerInterest(account.id, closingDate), (e) =>
            this.statement.set(e),
        );
    }

    /** Leaves the payment as a scheduled transfer to the card; its origin is chosen when it is done. */
    protected schedulePayment(account: Account, { closingDate }: Statement): void {
        this.run(this.cards.schedulePayment(account.id, closingDate), (plan) =>
            this.scheduled.set({
                text: `Pago programado para el ${formatDate(plan.date)}. No cambia el saldo hasta que lo marques como efectuado.`,
                month: monthOf(plan.date),
            }),
        );
    }

    /** The balances of the accounts changed as well. */
    protected paid(account: Account, { closingDate }: Statement): void {
        this.paying.set(false);
        const data: Observable<StatementData> = forkJoin({
            accounts: this.accountsService.list(),
            statement: this.cards.statement(account.id, closingDate),
        });
        this.run(data, ({ accounts, statement }) => {
            this.accounts.set(accounts);
            this.statement.set(statement);
        });
    }

    private noticeFor(statement: Statement, money: (amount: number) => string): string {
        const dueDate = formatDate(statement.paymentDueDate);
        switch (statement.status) {
            case StatementStatus.Open:
                return `Este corte todavía no ha cerrado: cierra el ${formatDate(statement.closingDate)} y puede cambiar.`;
            case StatementStatus.Paid:
                return 'No queda nada por pagar de este corte.';
            case StatementStatus.Overdue:
                return `Venció el ${dueDate} y faltan ${money(statement.pending)} por pagar.`;
            case StatementStatus.Pending:
                return statement.paid > 0
                    ? `Lo pagado es menor que el total: faltan ${money(statement.pending)} a más tardar el ${dueDate}.`
                    : `Paga ${money(statement.pending)} a más tardar el ${dueDate}.`;
        }
    }

    private run<R>(action: Observable<R>, onDone: (result: R) => void): void {
        this.busy.set(true);
        this.error.set(null);
        action.subscribe({
            next: (result) => {
                this.busy.set(false);
                onDone(result);
            },
            error: (error: unknown) => {
                this.busy.set(false);
                this.error.set(errorMessage(error));
            },
        });
    }
}
