import { Injectable, computed, signal } from '@angular/core';
import { SesionDto } from './modelos';

const CLAVE = 'finance.sesion';

/**
 * Signed-in session. It lives in `sessionStorage`: it survives a reload and ends with the tab, which limits how
 * long the token is exposed. The API has no refresh token, so when it expires the user signs in again.
 */
@Injectable({ providedIn: 'root' })
export class Sesion {
    private readonly actual = signal<SesionDto | null>(leer());

    readonly usuario = computed(() => this.actual()?.usuario ?? null);

    /** Token to send; `null` without a session or once it has expired. */
    token(): string | null {
        const sesion = this.actual();
        return sesion !== null && Date.parse(sesion.expiraEn) > Date.now() ? sesion.token : null;
    }

    iniciar(sesion: SesionDto): void {
        sessionStorage.setItem(CLAVE, JSON.stringify(sesion));
        this.actual.set(sesion);
    }

    cerrar(): void {
        sessionStorage.removeItem(CLAVE);
        this.actual.set(null);
    }
}

function leer(): SesionDto | null {
    try {
        const guardada = JSON.parse(sessionStorage.getItem(CLAVE) ?? 'null') as SesionDto | null;
        return typeof guardada?.token === 'string' ? guardada : null;
    } catch {
        return null;
    }
}
