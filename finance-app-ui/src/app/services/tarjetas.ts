import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DatosTarjeta, Tarjeta } from '../core/modelos';

/** Data of the credit card accounts. */
@Injectable({ providedIn: 'root' })
export class Tarjetas {
    private readonly http = inject(HttpClient);

    /** `null` when the account has no card data yet. */
    obtener(cuentaId: string): Observable<Tarjeta | null> {
        return this.http.get<Tarjeta | null>(url(cuentaId));
    }

    /** Stores the data, or replaces it. */
    guardar(cuentaId: string, datos: DatosTarjeta): Observable<Tarjeta> {
        return this.http.put<Tarjeta>(url(cuentaId), datos);
    }

    eliminar(cuentaId: string): Observable<void> {
        return this.http.delete<void>(url(cuentaId));
    }
}

const url = (cuentaId: string): string => `/api/Cuenta/${cuentaId}/tarjeta`;
