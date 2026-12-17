import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PersonInput, Person } from '../core/models';

const URL = '/api/Person';

/** Account holders of the signed-in user. */
@Injectable({ providedIn: 'root' })
export class Persons {
    private readonly http = inject(HttpClient);

    list(): Observable<Person[]> {
        return this.http.get<Person[]>(URL);
    }

    /** Creates the person, or updates it when an id is given. */
    save(data: PersonInput, id?: string): Observable<Person> {
        return id === undefined
            ? this.http.post<Person>(URL, data)
            : this.http.put<Person>(`${URL}/${id}`, data);
    }

    /** Fails with 409 if the person has accounts. */
    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }
}
