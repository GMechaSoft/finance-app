import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { forkJoin, Observable } from 'rxjs';
import { Category, Concept } from '../core/models';

const CATEGORY = '/api/Category';
const CONCEPT = '/api/Concept';

export interface CategoriesAndConcepts {
    readonly categories: Category[];
    readonly concepts: Concept[];
}

/** Categories and concepts of the signed-in user, to classify movements. */
@Injectable({ providedIn: 'root' })
export class Classification {
    private readonly http = inject(HttpClient);

    /** Every one, active or not, ordered by name. */
    list(): Observable<CategoriesAndConcepts> {
        return forkJoin({
            categories: this.http.get<Category[]>(CATEGORY),
            concepts: this.http.get<Concept[]>(CONCEPT),
        });
    }

    /** Creates the category, or renames it when an id is given. */
    saveCategory(name: string, id?: string): Observable<unknown> {
        return id === undefined
            ? this.http.post(CATEGORY, { name })
            : this.http.put(`${CATEGORY}/${id}`, { name });
    }

    /** Creates the concept in the category, or renames it when an id is given. */
    saveConcept(name: string, categoryId: string, id?: string): Observable<unknown> {
        return id === undefined
            ? this.http.post(CONCEPT, { name, categoryId })
            : this.http.put(`${CONCEPT}/${id}`, { name });
    }

    activateCategory(id: string, activate: boolean): Observable<unknown> {
        return this.http.post(`${CATEGORY}/${id}/${activate ? 'activate' : 'deactivate'}`, null);
    }

    activateConcept(id: string, activate: boolean): Observable<unknown> {
        return this.http.post(`${CONCEPT}/${id}/${activate ? 'activate' : 'deactivate'}`, null);
    }

    /** Deletes it with its concepts. Fails with 409 if it has movements. */
    deleteCategory(id: string): Observable<unknown> {
        return this.http.delete(`${CATEGORY}/${id}`);
    }

    /** Fails with 409 if it has movements. */
    deleteConcept(id: string): Observable<unknown> {
        return this.http.delete(`${CONCEPT}/${id}`);
    }
}
