import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DatosTarjeta, Extracto, Tarjeta } from '../core/modelos';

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

    /** Statement that bills a date; without it, the last one closed. */
    extracto(cuentaId: string, fecha?: string): Observable<Extracto> {
        return this.http.get<Extracto>(urlDeExtracto(cuentaId), { params: parametros(fecha) });
    }

    /** Charges the interest of a closed statement to the balance of the card. It can be repeated. */
    registrarIntereses(cuentaId: string, fecha: string): Observable<Extracto> {
        return this.http.post<Extracto>(`${urlDeExtracto(cuentaId)}/intereses`, null, {
            params: parametros(fecha),
        });
    }

    eliminar(cuentaId: string): Observable<void> {
        return this.http.delete<void>(url(cuentaId));
    }
}

const url = (cuentaId: string): string => `/api/Cuenta/${cuentaId}/tarjeta`;
const urlDeExtracto = (cuentaId: string): string => `/api/Cuenta/${cuentaId}/extracto`;
const parametros = (fecha?: string): Record<string, string> =>
    fecha === undefined ? {} : { fecha };
