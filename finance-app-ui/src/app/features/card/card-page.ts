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
import { formatDate, formatMoney, formatRate } from '../../core/format';
import { Account, Card, Rate, AccountType } from '../../core/models';
import { accountSlugs } from '../../core/slugs';
import { Accounts } from '../../services/accounts';
import { Cards } from '../../services/cards';
import { CardPurchases } from './card-purchases';
import { CardForm } from './card-form';

/** Credit card of an account: its days, limit and rates, and its purchases. */
@Component({
    selector: 'app-card-page',
    imports: [CardPurchases, CardForm, RouterLink],
    templateUrl: './card-page.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CardPage implements OnInit {
    private readonly accounts = inject(Accounts);
    private readonly cards = inject(Cards);

    /** URL segment of the account (see `accountSlugs`). */
    readonly slug = input.required<string>();

    protected readonly account = signal<Account | null>(null);
    protected readonly card = signal<Card | null>(null);
    protected readonly loading = signal(true);
    protected readonly editing = signal(false);
    protected readonly busy = signal(false);
    protected readonly error = signal<string | null>(null);

    protected readonly summary = computed(() => {
        const [account, card] = [this.account(), this.card()];
        if (account === null || card === null) return null;
        return {
            overdrawn: card.availableCredit < 0,
            availableCredit: formatMoney(card.availableCredit, account.currency),
            data: [
                ['Cupo', formatMoney(card.creditLimit, account.currency)],
                ['Deuda', formatMoney(card.owedBalance, account.currency)],
                ['Próximo corte', formatDate(card.nextClosingDate)],
                ['Pago hasta', formatDate(card.nextPaymentDueDate)],
                ['Tasa de compras', describeRate(card.purchaseRate)],
                ['Tasa de avances', describeRate(card.advanceRate)],
            ],
        };
    });

    ngOnInit(): void {
        this.accounts
            .list()
            .pipe(
                switchMap((accounts) => {
                    const slugs = accountSlugs(accounts);
                    const account = accounts.find(
                        (c) => slugs.get(c.id) === this.slug() && c.type === AccountType.Credit,
                    );
                    return account === undefined ? of(null) : this.read(account);
                }),
            )
            .subscribe({
                next: (data) => {
                    this.account.set(data?.account ?? null);
                    this.card.set(data?.card ?? null);
                    this.loading.set(false);
                },
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.loading.set(false);
                },
            });
    }

    protected saved(card: Card): void {
        this.card.set(card);
        this.editing.set(false);
    }

    /** Reads the available limit again. */
    protected refresh(account: Account): void {
        this.cards.get(account.id).subscribe({
            next: (card) => this.card.set(card),
            error: (error: unknown) => this.error.set(errorMessage(error)),
        });
    }

    protected removeData(account: Account): void {
        if (!confirm('¿Quitar los datos de la tarjeta? La cuenta y sus movimientos se conservan.'))
            return;
        this.busy.set(true);
        this.error.set(null);
        this.cards.delete(account.id).subscribe({
            next: () => {
                this.busy.set(false);
                this.card.set(null);
            },
            error: (error: unknown) => {
                this.busy.set(false);
                this.error.set(errorMessage(error));
            },
        });
    }

    private read(account: Account): Observable<{ account: Account; card: Card | null }> {
        return this.cards.get(account.id).pipe(map((card) => ({ account, card })));
    }
}

const describeRate = ({ effectiveAnnual, monthly }: Rate): string =>
    `${formatRate(effectiveAnnual)} EA · ${formatRate(monthly)} MV`;
