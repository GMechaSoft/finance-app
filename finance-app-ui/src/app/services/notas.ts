import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DatosNota, DatosTransferencia, Nota } from '../core/modelos';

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

    /** Moves money between two accounts of the user. */
    transferir(datos: DatosTransferencia): Observable<unknown> {
        return this.http.post('/api/Transferencia', datos);
    }

    /** If it is part of a transfer, the other movement is deleted as well. */
    eliminar(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }
}
