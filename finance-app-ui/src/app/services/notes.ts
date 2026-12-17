import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { NoteInput, TransferInput, Note } from '../core/models';

const URL = '/api/Note';

/** Movements. Every change also moves the balance of the account. */
@Injectable({ providedIn: 'root' })
export class Notes {
    private readonly http = inject(HttpClient);

    /** Registers the movement, or corrects it when an id is given. */
    save(data: NoteInput, id?: string): Observable<Note> {
        return id === undefined
            ? this.http.post<Note>(URL, data)
            : this.http.put<Note>(`${URL}/${id}`, data);
    }

    /** Moves money between two accounts of the user. */
    transfer(data: TransferInput): Observable<unknown> {
        return this.http.post('/api/Transfer', data);
    }

    /** If it is part of a transfer, the other movement is deleted as well. */
    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }
}
