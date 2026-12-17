import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DatosPersona, Persona } from '../core/modelos';

const URL = '/api/Persona';

/** Account holders of the signed-in user. */
@Injectable({ providedIn: 'root' })
export class Personas {
    private readonly http = inject(HttpClient);

    listar(): Observable<Persona[]> {
        return this.http.get<Persona[]>(URL);
    }

    /** Creates the person, or updates it when an id is given. */
    guardar(datos: DatosPersona, id?: string): Observable<Persona> {
        return id === undefined
            ? this.http.post<Persona>(URL, datos)
            : this.http.put<Persona>(`${URL}/${id}`, datos);
    }

    /** Fails with 409 if the person has accounts. */
    eliminar(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }
}
