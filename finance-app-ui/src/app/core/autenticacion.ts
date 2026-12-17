import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { Sesion } from './sesion';

/** Adds the token to the API calls. A 401 to a call that carried one means the session ended: back to sign in. */
export const interceptorDeSesion: HttpInterceptorFn = (peticion, siguiente) => {
    const sesion = inject(Sesion);
    const router = inject(Router);
    const token = sesion.token();
    if (token === null || !peticion.url.startsWith('/api/')) return siguiente(peticion);

    return siguiente(peticion.clone({ setHeaders: { Authorization: `Bearer ${token}` } })).pipe(
        catchError((error: unknown) => {
            if (error instanceof HttpErrorResponse && error.status === 401) {
                sesion.cerrar();
                void router.navigate(['/login'], { queryParams: { volver: router.url } });
            }
            return throwError(() => error);
        }),
    );
};

/** Only with a live session; otherwise goes to sign in and comes back afterwards. */
export const conSesion: CanActivateFn = (_ruta, estado) => {
    const sesion = inject(Sesion);
    if (sesion.token() !== null) return true;
    sesion.cerrar();
    return inject(Router).createUrlTree(['/login'], { queryParams: { volver: estado.url } });
};

/** Sign in and registration make no sense with a live session. */
export const sinSesion: CanActivateFn = () =>
    inject(Sesion).token() === null ? true : inject(Router).createUrlTree(['/cuentas']);
