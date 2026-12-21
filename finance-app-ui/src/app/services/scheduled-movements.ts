import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ScheduledMovement, ScheduledMovementDone, ScheduledMovementInput } from '../core/models';

const URL = '/api/ScheduledMovement';

/** Filters of the list; a missing one does not restrict. */
export interface ScheduledMovementFilter {
    /** `YYYY-MM`. */
    readonly month?: string;
    readonly accountId?: string;
    readonly done?: boolean;
}

/** Scheduled movements: plans that move no balance until they are marked done. */
@Injectable({ providedIn: 'root' })
export class ScheduledMovements {
    private readonly http = inject(HttpClient);

    /** Oldest first. */
    list(filter: ScheduledMovementFilter): Observable<ScheduledMovement[]> {
        const params: Record<string, string> = {};
        if (filter.month !== undefined) params['month'] = filter.month;
        if (filter.accountId !== undefined) params['accountId'] = filter.accountId;
        if (filter.done !== undefined) params['done'] = String(filter.done);
        return this.http.get<ScheduledMovement[]>(URL, { params });
    }

    /** Stores a new plan, or changes a pending one when an id is given. */
    save(data: ScheduledMovementInput, id?: string): Observable<ScheduledMovement> {
        return id === undefined
            ? this.http.post<ScheduledMovement>(URL, data)
            : this.http.put<ScheduledMovement>(`${URL}/${id}`, data);
    }

    /** Stores its movement (or transfer) with the real values; from then on it moves the balance. */
    markDone(id: string, data: ScheduledMovementDone): Observable<ScheduledMovement> {
        return this.http.post<ScheduledMovement>(`${URL}/${id}/done`, data);
    }

    /** The movement of a done plan stays. */
    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }
}
