import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Compra, DatosCompra } from '../core/modelos';

const URL = '/api/Compra';

/** Purchases and cash advances of the credit cards. They are deleted as movements, with `Notas.eliminar`. */
@Injectable({ providedIn: 'root' })
export class Compras {
    private readonly http = inject(HttpClient);

    /** Newest first. Every debit of the card counts, also those registered as a plain movement. */
    listar(cuentaId: string): Observable<Compra[]> {
        return this.http.get<Compra[]>(`/api/Cuenta/${cuentaId}/compras`);
    }

    /** Registers the purchase, or corrects it when an id is given. */
    guardar(cuentaId: string, datos: DatosCompra, id?: string): Observable<Compra> {
        return id === undefined
            ? this.http.post<Compra>(URL, { ...datos, cuentaId })
            : this.http.put<Compra>(`${URL}/${id}`, datos);
    }
}
