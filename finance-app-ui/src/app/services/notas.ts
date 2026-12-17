import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DatosNota, Nota } from '../core/modelos';

const URL = '/api/Nota';

/** Movements. Every change also moves the balance of the account. */
@Injectable({ providedIn: 'root' })
export class Notas {
    private readonly http = inject(HttpClient);

    /** Registers the movement, or corrects it when an id is given. */
    guardar(datos: DatosNota, id?: string): Observable<Nota> {
        return id === undefined
            ? this.http.post<Nota>(URL, datos)
            : this.http.put<Nota>(`${URL}/${id}`, datos);
    }

    eliminar(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }
}
