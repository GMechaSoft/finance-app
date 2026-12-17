import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { formatDate, formatMoney } from '../../core/format';
import { Currency, Purchase } from '../../core/models';

/** Instalments of one purchase: the statement that bills each one, its value and its interest. */
@Component({
    selector: 'app-instalments-table',
    templateUrl: './instalments-table.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InstalmentsTable {
    readonly purchase = input.required<Purchase>();
    readonly currency = input.required<Currency>();

    protected readonly title = computed(
        () => this.purchase().description ?? 'Movimiento sin descripción',
    );
    protected readonly rows = computed(() =>
        this.purchase().instalments.map((instalment) => ({
            number: instalment.number,
            closingDate: formatDate(instalment.closingDate),
            balance: this.money(instalment.balance),
            amount: this.money(instalment.amount),
            interest: this.money(instalment.interest),
            total: this.money(instalment.total),
        })),
    );

    private money(amount: number): string {
        return formatMoney(amount, this.currency());
    }
}
