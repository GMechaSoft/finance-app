import {
    afterNextRender,
    ChangeDetectionStrategy,
    Component,
    computed,
    ElementRef,
    inject,
    Injector,
    input,
    OnInit,
    signal,
    viewChild,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { forkJoin, map, Observable, of, switchMap } from 'rxjs';
import { describeCardMovement } from '../../core/card-movements';
import { describeLoanMovement } from '../../core/loan-movements';
import { describeClassification } from '../../core/classification';
import { errorMessage } from '../../core/errors';
import { formatDate, formatMoney, ACCOUNT_TYPE } from '../../core/format';
import {
    Account,
    FinancialInstitution,
    Note,
    Card,
    Purchase,
    AccountType,
    NoteType,
    ScheduledMovement,
} from '../../core/models';
import { accountSlugs } from '../../core/slugs';
import { CategoriesAndConcepts, Classification } from '../../services/classification';
import { Accounts } from '../../services/accounts';
import { Notes } from '../../services/notes';
import { Cards } from '../../services/cards';
import { Purchases } from '../../services/purchases';
import { ScheduledMovements } from '../../services/scheduled-movements';
import { CardMovementForm } from '../card/card-movement-form';
import { InstalmentsTable } from '../card/instalments-table';
import { LoanMovementForm } from './loan-movement-form';
import { PurchaseForm } from '../card/purchase-form';
import { PrepaymentForm } from '../prepayment/prepayment-form';
import { NoteForm } from './note-form';
import { TransferForm } from './transfer-form';
import { ScheduledPanel } from '../scheduled/scheduled-panel';

interface AccountData {
    readonly account: Account;
    readonly notes: Note[];
    readonly card: Card | null;
    /** Purchases of the card; none while it has no data. */
    readonly purchases: Purchase[];
    /** Pending plans that use the account; the done ones are already its movements. */
    readonly plans: ScheduledMovement[];
}

/** Account with its balance and movements, newest first. */
@Component({
    selector: 'app-account-detail',
    imports: [
        CardMovementForm,
        InstalmentsTable,
        LoanMovementForm,
        NoteForm,
        PurchaseForm,
        PrepaymentForm,
        ScheduledPanel,
        TransferForm,
        RouterLink,
    ],
    templateUrl: './account-detail.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccountDetail implements OnInit {
    private readonly accounts = inject(Accounts);
    private readonly notes = inject(Notes);
    private readonly classification = inject(Classification);
    private readonly cards = inject(Cards);
    private readonly purchaseService = inject(Purchases);
    private readonly scheduled = inject(ScheduledMovements);
    private readonly router = inject(Router);
    private readonly injector = inject(Injector);

    /** URL segment of the account (see `accountSlugs`). */
    readonly slug = input.required<string>();

    protected readonly account = signal<Account | null>(null);
    /** Only for a credit card whose data is stored. */
    protected readonly card = signal<Card | null>(null);
    private readonly purchases = signal<Purchase[]>([]);
    protected readonly plans = signal<ScheduledMovement[]>([]);
    private readonly planPanel = viewChild(ScheduledPanel);
    protected readonly all = signal<Account[]>([]);
    protected readonly institutions = signal<FinancialInstitution[]>([]);
    protected readonly classifications = signal<CategoriesAndConcepts>({
        categories: [],
        concepts: [],
    });
    private readonly noteList = signal<Note[]>([]);
    protected readonly loading = signal(true);
    protected readonly busy = signal(false);
    protected readonly error = signal<string | null>(null);
    protected readonly notice = signal<string | null>(null);
    /** Movement in the form: one being corrected, `null` for a new one, `undefined` with the form closed. */
    protected readonly inForm = signal<Note | null | undefined>(undefined);

    protected readonly transferring = signal(false);
    /** Card purchase that is being paid early. */
    protected readonly prepaying = signal<Purchase | null>(null);
    /** Id of the purchase whose instalments are shown. */
    protected readonly openInstalments = signal<string | null>(null);
    /** The forms open here, so the page can scroll to them. */
    private readonly formAnchor = viewChild<ElementRef<HTMLElement>>('formAnchor');
    private readonly purchasesById = computed(
        () => new Map(this.purchases().map((purchase) => [purchase.id, purchase])),
    );

    protected readonly isCard = computed(() => this.account()?.type === AccountType.Credit);
    protected readonly isLoan = computed(() => this.account()?.type === AccountType.Debt);

    protected readonly summary = computed(() => {
        const account = this.account();
        if (account === null) return null;
        const card = this.card();
        const institution = this.institutions().find(
            (e) => e.id === account.financialInstitutionId,
        );
        return {
            balance: formatMoney(account.balance, account.currency),
            type: ACCOUNT_TYPE[account.type],
            institution: institution?.name,
            isCard: account.type === AccountType.Credit,
            availableCredit: card && formatMoney(card.availableCredit, account.currency),
            cutoffDate: formatDate(card?.nextClosingDate ?? account.cutoffDate),
        };
    });

    protected readonly movements = computed(() => {
        const account = this.account();
        if (account === null) return [];
        const { categories, concepts } = this.classifications();
        return this.noteList().map((note) => {
            const out = note.type === NoteType.Debit;
            const purchase = this.purchasesById().get(note.id);
            return {
                note,
                /** The purchase, if it has instalments to show: a single one is already in the detail. */
                deferred: purchase && purchase.instalmentCount > 1 ? purchase : null,
                prepayable:
                    purchase && purchase.instalmentCount > 1 && purchase.prepayableAmount > 0
                        ? purchase
                        : null,
                kind: this.describe(account, note, purchase),
                purchaseDetail: purchase && this.describePurchase(purchase, account),
                beingCorrected: this.inForm()?.id === note.id,
                date: formatDate(note.date),
                transfer: this.describeTransfer(note),
                classification: describeClassification(note, categories, concepts),
                out,
                money: (out ? '−' : '+') + formatMoney(note.amount, account.currency),
            };
        });
    });

    ngOnInit(): void {
        forkJoin({
            accounts: this.accounts.list(),
            institutions: this.accounts.institutions(),
            classifications: this.classification.list(),
        })
            .pipe(
                switchMap(({ accounts, institutions, classifications }) => {
                    this.institutions.set(institutions);
                    this.all.set(accounts);
                    this.classifications.set(classifications);
                    const slugs = accountSlugs(accounts);
                    const account = accounts.find((c) => slugs.get(c.id) === this.slug());
                    if (account === undefined) return [];
                    return this.read(account);
                }),
            )
            .subscribe({
                next: (data) => this.show(data),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.loading.set(false);
                },
                complete: () => this.loading.set(false),
            });
    }

    protected recalculate(account: Account): void {
        this.run(this.accounts.recalculateBalance(account.id), (recalculated) => {
            const notice =
                recalculated.balance === account.balance
                    ? 'El saldo ya coincide con los movimientos.'
                    : `Saldo corregido: era ${formatMoney(account.balance, account.currency)}.`;
            this.refresh(recalculated, notice);
        });
    }

    /** Opens the movement form: one to correct, or `null` for a new one. */
    protected openNote(note: Note | null): void {
        this.transferring.set(false);
        this.prepaying.set(null);
        this.inForm.set(note);
        this.reveal();
    }

    /** Opens the form of a plan with this account already chosen. */
    protected openPlan(): void {
        this.inForm.set(undefined);
        this.transferring.set(false);
        this.prepaying.set(null);
        this.planPanel()?.openNew();
    }

    protected openTransfer(): void {
        this.inForm.set(undefined);
        this.prepaying.set(null);
        this.transferring.set(true);
        this.reveal();
    }

    protected openPrepayment(purchase: Purchase): void {
        this.inForm.set(undefined);
        this.transferring.set(false);
        this.prepaying.set(purchase);
        this.reveal();
    }

    /** The purchase of a movement of the card, which is corrected with its instalments and rate. */
    protected purchaseOf(note: Note | null): Purchase | undefined {
        return note === null ? undefined : this.purchasesById().get(note.id);
    }

    /** What a movement of a card or a loan is called in its form: "pago", "devolución"… */
    protected subjectOf(account: Account, note: Note | null): string {
        return (note && this.describe(account, note, undefined)?.toLowerCase()) ?? 'movimiento';
    }

    /** Name of a movement where debit and credit say little: on a card or a loan. */
    private describe(account: Account, note: Note, purchase: Purchase | undefined): string | null {
        if (account.type === AccountType.Credit) return describeCardMovement(note, purchase);
        if (account.type === AccountType.Debt) return describeLoanMovement(note);
        return null;
    }

    protected toggleInstalments(purchase: Purchase): void {
        this.openInstalments.update((id) => (id === purchase.id ? null : purchase.id));
    }

    protected changeSaved(account: Account): void {
        this.inForm.set(undefined);
        this.transferring.set(false);
        this.prepaying.set(null);
        this.refresh(account);
    }

    protected deleteNote(account: Account, note: Note): void {
        const question =
            note.transferId === null
                ? '¿Eliminar este movimiento? El saldo se ajusta.'
                : '¿Eliminar esta transferencia? Se elimina en las dos cuentas y sus saldos se ajustan.';
        if (!confirm(question)) return;
        this.run(this.notes.delete(note.id), () => {
            if (this.inForm()?.id === note.id) this.inForm.set(undefined);
            this.refresh(account);
        });
    }

    protected deleteAccount(account: Account): void {
        if (!confirm(`¿Eliminar la cuenta ${account.name}?`)) return;
        this.run(
            this.accounts.delete(account.id),
            () => void this.router.navigateByUrl('/cuentas'),
        );
    }

    /** Brings the form into view: on a tablet it opens far from the row that was pressed. */
    private reveal(): void {
        afterNextRender(
            () =>
                this.formAnchor()?.nativeElement.scrollIntoView?.({
                    behavior: 'smooth',
                    block: 'start',
                }),
            { injector: this.injector },
        );
    }

    /** "1 de 3 cuotas · $ 400,00 c/u · saldo $ 800,00 · interés $ 32,00"; a single instalment says less. */
    private describePurchase(purchase: Purchase, account: Account): string {
        const money = (amount: number) => formatMoney(amount, account.currency);
        const single = purchase.instalmentCount === 1;
        return [
            single
                ? 'Una cuota'
                : `${purchase.billedInstalments} de ${purchase.instalments.length} cuotas · ${money(purchase.instalmentAmount)} c/u`,
            `saldo ${money(purchase.balance)}`,
            !single || purchase.totalInterest > 0 ? `interés ${money(purchase.totalInterest)}` : '',
        ]
            .filter((part) => part !== '')
            .join(' · ');
    }

    /** "Transferencia a Tarjeta Visa", or nothing for any other movement. */
    private describeTransfer(note: Note): string {
        if (note.transferId === null) return '';
        const other = this.all().find((c) => c.id === note.counterpartAccountId);
        return ['Transferencia', note.type === NoteType.Debit ? 'a' : 'desde', other?.name]
            .filter((part) => part !== undefined)
            .join(' ');
    }

    protected refresh(account: Account, notice: string | null = null): void {
        this.run(this.read(account), (data) => {
            this.show(data);
            this.notice.set(notice);
        });
    }

    private read({ id, type }: Account): Observable<AccountData> {
        return forkJoin({
            account: this.accounts.get(id),
            notes: this.accounts.notes(id),
            card: type === AccountType.Credit ? this.cards.get(id) : of(null),
            plans: this.scheduled.list({ accountId: id, done: false }),
        }).pipe(
            // Purchases are only there once the card has its data.
            switchMap((data) =>
                data.card === null
                    ? of({ ...data, purchases: [] })
                    : this.purchaseService
                          .list(id)
                          .pipe(map((purchases) => ({ ...data, purchases }))),
            ),
        );
    }

    private show({ account, notes, card, purchases, plans }: AccountData): void {
        this.account.set(account);
        this.plans.set(plans);
        this.noteList.set(notes);
        this.card.set(card);
        this.purchases.set(purchases);
    }

    /** Runs an action with the buttons disabled and shows its error, if any. */
    private run<T>(action: Observable<T>, onDone: (result: T) => void): void {
        this.busy.set(true);
        this.error.set(null);
        this.notice.set(null);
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
