import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    signal,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { forkJoin, Observable, of, switchMap } from 'rxjs';
import { describeClassification } from '../../core/classification';
import { errorMessage } from '../../core/errors';
import { formatDate, formatMoney, ACCOUNT_TYPE } from '../../core/format';
import {
    Account,
    FinancialInstitution,
    Note,
    Card,
    AccountType,
    NoteType,
} from '../../core/models';
import { accountSlugs } from '../../core/slugs';
import { CategoriesAndConcepts, Classification } from '../../services/classification';
import { Accounts } from '../../services/accounts';
import { Notes } from '../../services/notes';
import { Cards } from '../../services/cards';
import { NoteForm } from './note-form';
import { TransferForm } from './transfer-form';

interface AccountData {
    readonly account: Account;
    readonly notes: Note[];
    readonly card: Card | null;
}

/** Account with its balance and movements, newest first. */
@Component({
    selector: 'app-account-detail',
    imports: [NoteForm, TransferForm, RouterLink],
    templateUrl: './account-detail.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccountDetail implements OnInit {
    private readonly accounts = inject(Accounts);
    private readonly notes = inject(Notes);
    private readonly classification = inject(Classification);
    private readonly cards = inject(Cards);
    private readonly router = inject(Router);

    /** URL segment of the account (see `accountSlugs`). */
    readonly slug = input.required<string>();

    protected readonly account = signal<Account | null>(null);
    /** Only for a credit card whose data is stored. */
    private readonly card = signal<Card | null>(null);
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

    protected readonly summary = computed(() => {
        const account = this.account();
        if (account === null) return null;
        const card = this.card();
        const institution = this.institutions().find(
            (e) => e.id === account.financialInstitutionId,
        );
        return {
            balance: formatMoney(account.balance, account.currency),
            initialBalance: formatMoney(account.initialBalance, account.currency),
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
            return {
                note,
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
        this.inForm.set(note);
    }

    protected openTransfer(): void {
        this.inForm.set(undefined);
        this.transferring.set(true);
    }

    protected changeSaved(account: Account): void {
        this.inForm.set(undefined);
        this.transferring.set(false);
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

    /** "Transferencia a Tarjeta Visa", or nothing for any other movement. */
    private describeTransfer(note: Note): string {
        if (note.transferId === null) return '';
        const other = this.all().find((c) => c.id === note.counterpartAccountId);
        return ['Transferencia', note.type === NoteType.Debit ? 'a' : 'desde', other?.name]
            .filter((part) => part !== undefined)
            .join(' ');
    }

    private refresh(account: Account, notice: string | null = null): void {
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
        });
    }

    private show({ account, notes, card }: AccountData): void {
        this.account.set(account);
        this.noteList.set(notes);
        this.card.set(card);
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
