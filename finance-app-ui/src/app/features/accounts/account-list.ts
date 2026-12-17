import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { errorMessage } from '../../core/errors';
import { formatMoney, fullName, ACCOUNT_TYPE } from '../../core/format';
import { Account, FinancialInstitution, Person } from '../../core/models';
import { accountSlugs } from '../../core/slugs';
import { Accounts } from '../../services/accounts';
import { Persons } from '../../services/persons';

interface Data {
    readonly accounts: Account[];
    readonly persons: Person[];
    readonly institutions: FinancialInstitution[];
}

/** Accounts with their balance, grouped by holder. */
@Component({
    selector: 'app-account-list',
    imports: [RouterLink],
    templateUrl: './account-list.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccountList {
    private readonly data = signal<Data | undefined>(undefined);
    protected readonly error = signal<string | null>(null);

    /** `undefined` while loading. Holders without accounts are included. */
    protected readonly groups = computed(() => {
        const data = this.data();
        if (data === undefined) return undefined;
        const slugs = accountSlugs(data.accounts);
        const institutions = new Map(data.institutions.map((e) => [e.id, e.name]));
        return data.persons.map((person) => ({
            person,
            holder: fullName(person),
            accounts: data.accounts
                .filter((account) => account.personId === person.id)
                .map((account) => ({
                    id: account.id,
                    slug: slugs.get(account.id),
                    name: account.name,
                    detail: [
                        institutions.get(account.financialInstitutionId),
                        ACCOUNT_TYPE[account.type],
                    ]
                        .filter((part) => part !== undefined)
                        .join(' · '),
                    balance: formatMoney(account.balance, account.currency),
                    inRed: account.balance < 0,
                })),
        }));
    });

    constructor() {
        const accounts = inject(Accounts);
        forkJoin({
            accounts: accounts.list(),
            persons: inject(Persons).list(),
            institutions: accounts.institutions(),
        }).subscribe({
            next: (data) => this.data.set(data),
            error: (error: unknown) => this.error.set(errorMessage(error)),
        });
    }
}
