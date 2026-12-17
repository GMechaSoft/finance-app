import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    signal,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import {
    AbstractControl,
    FormBuilder,
    ReactiveFormsModule,
    ValidationErrors,
    Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { fieldError, errorMessage } from '../../core/errors';
import {
    todayIso,
    CURRENCY,
    fullName,
    options,
    optionalText,
    ACCOUNT_TYPE,
    INSTITUTION_TYPE,
} from '../../core/format';
import { Account, FinancialInstitution, Currency, Person, AccountType } from '../../core/models';
import { accountSlugs } from '../../core/slugs';
import { twoDecimals, requiredText } from '../../core/validators';
import { Accounts } from '../../services/accounts';
import { Persons } from '../../services/persons';

/** A card or a loan: its opening balance is a debt. */
function owesMoney(type: AccountType | undefined): boolean {
    return type === AccountType.Credit || type === AccountType.Debt;
}

/** Creates an account, or edits the one whose URL segment is given. */
@Component({
    selector: 'app-account-form',
    imports: [ReactiveFormsModule, RouterLink],
    templateUrl: './account-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccountForm implements OnInit {
    private readonly accounts = inject(Accounts);
    private readonly persons = inject(Persons);
    private readonly router = inject(Router);
    private readonly fb = inject(FormBuilder);

    /** Segment of the account to edit; missing to create one. */
    readonly slug = input<string>();

    protected readonly form = this.fb.group({
        personId: this.fb.control<string | null>(null, Validators.required),
        name: this.fb.nonNullable.control('', [
            requiredText,
            Validators.minLength(4),
            Validators.maxLength(50),
        ]),
        type: this.fb.nonNullable.control<AccountType>(AccountType.Debit),
        financialInstitutionId: this.fb.control<string | null>(null, Validators.required),
        currency: this.fb.nonNullable.control<Currency>(Currency.COP),
        balance: this.fb.control<number | null>(0, [
            Validators.required,
            twoDecimals,
            (control) => this.unsignedDebt(control),
        ]),
        /** Only for a new card: it starts with money in favor instead of a debt. */
        inFavor: this.fb.nonNullable.control(false),
        cutoffDate: this.fb.nonNullable.control(todayIso(), Validators.required),
        remarks: this.fb.nonNullable.control('', Validators.maxLength(250)),
    });
    protected readonly type = toSignal(this.form.controls.type.valueChanges, {
        initialValue: this.form.controls.type.value,
    });
    protected readonly isCard = computed(() => this.type() === AccountType.Credit);
    protected readonly isLiability = computed(() => owesMoney(this.type()));
    private known: Account[] = [];
    protected readonly holders = signal<Person[]>([]);
    protected readonly institutions = signal<
        { type: string; institutions: FinancialInstitution[] }[]
    >([]);
    protected readonly existing = signal<Account | null>(null);
    protected readonly loading = signal(true);
    protected readonly submitting = signal(false);
    protected readonly error = signal<string | null>(null);
    protected readonly types = options(ACCOUNT_TYPE);
    protected readonly currencies = options(CURRENCY).reverse();
    protected readonly errorOf = fieldError;
    protected readonly fullName = fullName;

    ngOnInit(): void {
        forkJoin({
            persons: this.persons.list(),
            institutions: this.accounts.institutions(),
            accounts: this.accounts.list(),
        }).subscribe({
            next: ({ persons, institutions, accounts }) => {
                this.known = accounts;
                this.holders.set(persons);
                this.institutions.set(
                    options(INSTITUTION_TYPE).map(({ value, label }) => ({
                        type: label,
                        institutions: institutions.filter((e) => e.type === value),
                    })),
                );
                if (this.slug() === undefined) this.prepare(persons);
                else this.edit(accounts);
                this.loading.set(false);
            },
            error: (error: unknown) => {
                this.error.set(errorMessage(error));
                this.loading.set(false);
            },
        });
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { personId, financialInstitutionId, balance, inFavor, ...rest } =
            this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (personId === null || financialInstitutionId === null || balance === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.accounts
            .save(
                {
                    ...rest,
                    personId,
                    financialInstitutionId,
                    balance: this.signedBalance(balance, inFavor),
                    remarks: optionalText(rest.remarks),
                },
                this.existing()?.id,
            )
            .subscribe({
                next: (saved) => void this.router.navigateByUrl(this.destination(saved)),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.submitting.set(false);
                },
            });
    }

    /** The debt of a new card or loan is typed as positive and stored as a negative balance. */
    private signedBalance(typed: number, inFavor: boolean): number {
        const type = this.form.controls.type.value;
        if (this.existing() !== null || !owesMoney(type)) return typed;
        // Only a card offers the checkbox, which may keep its mark after changing the type.
        return type === AccountType.Credit && inFavor ? typed : 0 - typed;
    }

    /** A new card goes on to its data (limit, dates, rates); anything else back to the list. */
    private destination(saved: Account): string {
        if (this.existing() !== null || saved.type !== AccountType.Credit) return '/cuentas';
        const slug = accountSlugs([...this.known, saved]).get(saved.id);
        return slug === undefined ? '/cuentas' : `/cuentas/${slug}/tarjeta`;
    }

    /** The field already says that the amount is a debt, so a sign would contradict it. */
    private unsignedDebt(control: AbstractControl<number | null>): ValidationErrors | null {
        // Also runs while the form is being built, when there is no form yet.
        const isDebt = owesMoney(this.form?.controls.type.value);
        return isDebt && this.existing() === null && (control.value ?? 0) < 0
            ? { signed: true }
            : null;
    }

    private prepare(persons: Person[]): void {
        if (persons.length === 1) this.form.controls.personId.setValue(persons[0].id);
    }

    private edit(accounts: Account[]): void {
        const slugs = accountSlugs(accounts);
        const account = accounts.find((c) => slugs.get(c.id) === this.slug());
        if (account === undefined) {
            this.error.set('No existe esa cuenta.');
            return;
        }
        this.existing.set(account);
        this.form.reset({ ...account, remarks: account.remarks ?? '' });
    }
}
