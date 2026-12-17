import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { forkJoin } from 'rxjs';
import { describeClassification } from '../../core/classification';
import { errorMessage } from '../../core/errors';
import { formatDate, formatMoney } from '../../core/format';
import { Purchase, Account, Card } from '../../core/models';
import { CategoriesAndConcepts, Classification } from '../../services/classification';
import { Purchases } from '../../services/purchases';
import { Notes } from '../../services/notes';
import { PurchaseForm } from './purchase-form';

/** Purchases and cash advances of a card, with the instalments of each one. */
@Component({
    selector: 'app-card-purchases',
    imports: [PurchaseForm],
    templateUrl: './card-purchases.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CardPurchases implements OnInit {
    private readonly purchaseService = inject(Purchases);
    private readonly notes = inject(Notes);
    private readonly classificationService = inject(Classification);

    readonly account = input.required<Account>();
    readonly card = input.required<Card>();
    /** A purchase changed, so the available limit did too. */
    readonly changed = output<void>();

    private readonly purchases = signal<Purchase[]>([]);
    protected readonly classification = signal<CategoriesAndConcepts>({
        categories: [],
        concepts: [],
    });
    protected readonly loading = signal(true);
    protected readonly busy = signal(false);
    protected readonly error = signal<string | null>(null);
    /** Purchase in the form: one being corrected, `null` for a new one, `undefined` with the form closed. */
    protected readonly inForm = signal<Purchase | null | undefined>(undefined);
    /** Id of the purchase whose instalments are shown. */
    protected readonly open = signal<string | null>(null);

    protected readonly rows = computed(() => {
        const { categories, concepts } = this.classification();
        return this.purchases().map((purchase) => ({
            purchase,
            detail: [
                formatDate(purchase.date),
                purchase.isAdvance ? 'Avance' : '',
                describeClassification(purchase, categories, concepts),
                purchase.filingNumber === null ? '' : `Radicado ${purchase.filingNumber}`,
            ]
                .filter((part) => part !== '')
                .join(' · '),
            amount: this.money(purchase.amount),
            instalments: `${purchase.billedInstalments} de ${purchase.instalmentCount}`,
            instalmentAmount: this.money(purchase.instalmentAmount),
            balance: this.money(purchase.balance),
            interest: this.money(purchase.totalInterest),
        }));
    });

    /** Instalments of the open purchase. */
    protected readonly plan = computed(() => {
        const purchase = this.purchases().find((c) => c.id === this.open());
        if (purchase === undefined) return null;
        return {
            title: purchase.description ?? 'Movimiento sin descripción',
            instalments: purchase.instalments.map((instalment) => ({
                number: instalment.number,
                closingDate: formatDate(instalment.closingDate),
                balance: this.money(instalment.balance),
                amount: this.money(instalment.amount),
                interest: this.money(instalment.interest),
                total: this.money(instalment.total),
            })),
        };
    });

    ngOnInit(): void {
        this.read();
    }

    protected saved(): void {
        this.inForm.set(undefined);
        this.read();
        this.changed.emit();
    }

    protected toggle(purchase: Purchase): void {
        this.open.update((id) => (id === purchase.id ? null : purchase.id));
    }

    protected delete(purchase: Purchase): void {
        if (!confirm(`¿Eliminar ${purchase.description ?? 'este movimiento'}? El saldo se ajusta.`))
            return;
        this.busy.set(true);
        this.error.set(null);
        this.notes.delete(purchase.id).subscribe({
            next: () => this.saved(),
            error: (error: unknown) => this.fail(error),
        });
    }

    private read(): void {
        this.busy.set(true);
        forkJoin({
            purchases: this.purchaseService.list(this.account().id),
            classification: this.classificationService.list(),
        }).subscribe({
            next: ({ purchases, classification }) => {
                this.purchases.set(purchases);
                this.classification.set(classification);
                this.loading.set(false);
                this.busy.set(false);
            },
            error: (error: unknown) => this.fail(error),
        });
    }

    private fail(error: unknown): void {
        this.error.set(errorMessage(error));
        this.loading.set(false);
        this.busy.set(false);
    }

    private money(amount: number): string {
        return formatMoney(amount, this.account().currency);
    }
}
