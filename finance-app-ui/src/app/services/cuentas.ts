import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, shareReplay } from 'rxjs';
import { Cuenta, DatosCuenta, EntidadFinanciera, Nota } from '../core/modelos';

const URL = '/api/Cuenta';

/** Accounts of the signed-in user, and the catalog of entities that hold them. */
@Injectable({ providedIn: 'root' })
export class Cuentas {
    private readonly http = inject(HttpClient);
    private catalogo?: Observable<EntidadFinanciera[]>;

    /** Ordered by name. */
    listar(): Observable<Cuenta[]> {
        return this.http.get<Cuenta[]>(URL);
    }

    obtener(id: string): Observable<Cuenta> {
        return this.http.get<Cuenta>(`${URL}/${id}`);
    }

    /** Movements of the account, newest first. */
    notas(id: string): Observable<Nota[]> {
        return this.http.get<Nota[]>(`${URL}/${id}/notas`);
    }

    /** Creates the account, or updates it when an id is given. */
    guardar(datos: DatosCuenta, id?: string): Observable<Cuenta> {
        return id === undefined
            ? this.http.post<Cuenta>(URL, datos)
            : this.http.put<Cuenta>(`${URL}/${id}`, datos);
    }

    /** Sets the balance to the opening balance plus its movements. */
    recalcularSaldo(id: string): Observable<Cuenta> {
        return this.http.post<Cuenta>(`${URL}/${id}/recalcular-saldo`, null);
    }

    /** Fails with 409 if the account has movements. */
    eliminar(id: string): Observable<void> {
        return this.http.delete<void>(`${URL}/${id}`);
    }

    /** Catalog of banks, wallets and cash. It only changes with a new version of the API, so it is asked once. */
    entidades(): Observable<EntidadFinanciera[]> {
        // refCount: a failed request is not kept, so the next subscriber tries again.
        return (this.catalogo ??= this.http
            .get<EntidadFinanciera[]>('/api/EntidadFinanciera')
            .pipe(shareReplay({ bufferSize: 1, refCount: true })));
    }
}
