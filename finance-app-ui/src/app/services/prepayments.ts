import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NewPrepayment, Note, PrepaymentInput, PrepaymentOptions } from '../core/models';

/** Early payments of principal on card purchases and loans. */
@Injectable({ providedIn: 'root' })
export class Prepayments {
    private readonly http = inject(HttpClient);

    /** What each way of applying the payment leaves; nothing is stored. */
    preview(accountId: string, input: PrepaymentInput): Observable<PrepaymentOptions> {
        let params = new HttpParams().set('amount', input.amount).set('date', input.date);
        if (input.purchaseId !== null) params = params.set('purchaseId', input.purchaseId);
        return this.http.get<PrepaymentOptions>(`${url(accountId)}/preview`, { params });
    }

    register(accountId: string, data: NewPrepayment): Observable<Note> {
        return this.http.post<Note>(url(accountId), data);
    }
}

const url = (accountId: string): string => `/api/Account/${accountId}/prepayment`;
