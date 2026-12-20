import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Loan, LoanInput, LoanSchedule } from '../core/models';

/** Conditions of the loan accounts and their expected instalments. */
@Injectable({ providedIn: 'root' })
export class Loans {
    private readonly http = inject(HttpClient);

    /** `null` when the account has no conditions yet. */
    get(accountId: string): Observable<Loan | null> {
        return this.http.get<Loan | null>(url(accountId));
    }

    /** Stores the conditions, or replaces them. */
    save(accountId: string, data: LoanInput): Observable<Loan> {
        return this.http.put<Loan>(url(accountId), data);
    }

    /** Expected instalments, computed by the API from the stored conditions. */
    schedule(accountId: string): Observable<LoanSchedule> {
        return this.http.get<LoanSchedule>(`${url(accountId)}/schedule`);
    }

    delete(accountId: string): Observable<void> {
        return this.http.delete<void>(url(accountId));
    }
}

const url = (accountId: string): string => `/api/Account/${accountId}/loan`;
