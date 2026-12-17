import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Purchase, PurchaseInput } from '../core/models';

const URL = '/api/Purchase';

/** Purchases and cash advances of the credit cards. They are deleted as movements, with `Notes.delete`. */
@Injectable({ providedIn: 'root' })
export class Purchases {
    private readonly http = inject(HttpClient);

    /** Newest first. Every debit of the card counts, also those registered as a plain movement. */
    list(accountId: string): Observable<Purchase[]> {
        return this.http.get<Purchase[]>(`/api/Account/${accountId}/purchases`);
    }

    /** Registers the purchase, or corrects it when an id is given. */
    save(accountId: string, data: PurchaseInput, id?: string): Observable<Purchase> {
        return id === undefined
            ? this.http.post<Purchase>(URL, { ...data, accountId })
            : this.http.put<Purchase>(`${URL}/${id}`, data);
    }
}
