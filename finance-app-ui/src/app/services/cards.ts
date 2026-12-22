import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CardInput, Statement, Card, ScheduledMovement } from '../core/models';

/** Data of the credit card accounts. */
@Injectable({ providedIn: 'root' })
export class Cards {
    private readonly http = inject(HttpClient);

    /** `null` when the account has no card data yet. */
    get(accountId: string): Observable<Card | null> {
        return this.http.get<Card | null>(url(accountId));
    }

    /** Stores the data, or replaces it. */
    save(accountId: string, data: CardInput): Observable<Card> {
        return this.http.put<Card>(url(accountId), data);
    }

    /** Statement that bills a date; without it, the last one closed. */
    statement(accountId: string, date?: string): Observable<Statement> {
        return this.http.get<Statement>(statementUrl(accountId), { params: params(date) });
    }

    /** Charges the interest of a closed statement to the balance of the card. It can be repeated. */
    registerInterest(accountId: string, date: string): Observable<Statement> {
        return this.http.post<Statement>(`${statementUrl(accountId)}/interest`, null, {
            params: params(date),
        });
    }

    /** Schedules the payment of a statement: a transfer to the card for what is left, with no origin yet. */
    schedulePayment(accountId: string, date: string): Observable<ScheduledMovement> {
        return this.http.post<ScheduledMovement>(`${statementUrl(accountId)}/payment`, null, {
            params: params(date),
        });
    }

    delete(accountId: string): Observable<void> {
        return this.http.delete<void>(url(accountId));
    }
}

const url = (accountId: string): string => `/api/Account/${accountId}/card`;
const statementUrl = (accountId: string): string => `/api/Account/${accountId}/statement`;
const params = (date?: string): Record<string, string> => (date === undefined ? {} : { date });
