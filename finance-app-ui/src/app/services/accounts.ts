import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, shareReplay } from 'rxjs';
import { Account, AccountInput, FinancialInstitution, Note } from '../core/models';

const URL = '/api/Account';

/** Accounts of the signed-in user, and the catalog of institutions that hold them. */
@Injectable({ providedIn: 'root' })
export class Accounts {
    private readonly http = inject(HttpClient);
    private catalog?: Observable<FinancialInstitution[]>;

    /** Ordered by name. */
    list(): Observable<Account[]> {
        return this.http.get<Account[]>(URL);
    }

    get(id: string): Observable<Account> {
        return this.http.get<Account>(`${URL}/${id}`);
    }

    /** Movements of the account, newest first. */
    notes(id: string): Observable<Note[]> {
        return this.http.get<Note[]>(`${URL}/${id}/notes`);
    }

    /** Creates the account, or updates it when an id is given. */
    save(data: AccountInput, id?: string): Observable<Account> {
        return id === undefined
            ? this.http.post<Account>(URL, data)
            : this.http.put<Account>(`${URL}/${id}`, data);
    }

    /** Sets the balance to the opening balance plus its movements. */
    recalculateBalance(id: string): Observable<Account> {
        return this.http.post<Account>(`${URL}/${id}/recalculate-balance`, null);
    }

    /** Fails with 409 if the account has movements. */
    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }

    /** Catalog of banks, wallets and cash. It only changes with a new version of the API, so it is asked once. */
    institutions(): Observable<FinancialInstitution[]> {
        // refCount: a failed request is not kept, so the next subscriber tries again.
        return (this.catalog ??= this.http
            .get<FinancialInstitution[]>('/api/FinancialInstitution')
            .pipe(shareReplay({ bufferSize: 1, refCount: true })));
    }
}
