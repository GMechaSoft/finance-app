import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { forkJoin, Observable } from 'rxjs';
import { Categoria, Concepto } from '../core/modelos';

const CATEGORIA = '/api/Categoria';
const CONCEPTO = '/api/Concepto';

export interface CategoriasYConceptos {
    readonly categorias: Categoria[];
    readonly conceptos: Concepto[];
}

/** Categories and concepts of the signed-in user, to classify movements. */
@Injectable({ providedIn: 'root' })
export class Clasificacion {
    private readonly http = inject(HttpClient);

    /** Every one, active or not, ordered by name. */
    listar(): Observable<CategoriasYConceptos> {
        return forkJoin({
            categorias: this.http.get<Categoria[]>(CATEGORIA),
            conceptos: this.http.get<Concepto[]>(CONCEPTO),
        });
    }

    /** Creates the category, or renames it when an id is given. */
    guardarCategoria(nombre: string, id?: string): Observable<unknown> {
        return id === undefined
            ? this.http.post(CATEGORIA, { nombre })
            : this.http.put(`${CATEGORIA}/${id}`, { nombre });
    }

    /** Creates the concept in the category, or renames it when an id is given. */
    guardarConcepto(nombre: string, categoriaId: string, id?: string): Observable<unknown> {
        return id === undefined
            ? this.http.post(CONCEPTO, { nombre, categoriaId })
            : this.http.put(`${CONCEPTO}/${id}`, { nombre });
    }

    activarCategoria(id: string, activar: boolean): Observable<unknown> {
        return this.http.post(`${CATEGORIA}/${id}/${activar ? 'activar' : 'desactivar'}`, null);
    }

    activarConcepto(id: string, activar: boolean): Observable<unknown> {
        return this.http.post(`${CONCEPTO}/${id}/${activar ? 'activar' : 'desactivar'}`, null);
    }

    /** Deletes it with its concepts. Fails with 409 if it has movements. */
    eliminarCategoria(id: string): Observable<unknown> {
        return this.http.delete(`${CATEGORIA}/${id}`);
    }

    /** Fails with 409 if it has movements. */
    eliminarConcepto(id: string): Observable<unknown> {
        return this.http.delete(`${CONCEPTO}/${id}`);
    }
}
