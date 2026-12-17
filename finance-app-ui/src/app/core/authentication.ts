import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { Session } from './session';

/** Adds the token to the API calls. A 401 to a call that carried one means the session ended: back to sign in. */
export const sessionInterceptor: HttpInterceptorFn = (request, next) => {
    const session = inject(Session);
    const router = inject(Router);
    const token = session.token();
    if (token === null || !request.url.startsWith('/api/')) return next(request);

    return next(request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })).pipe(
        catchError((error: unknown) => {
            if (error instanceof HttpErrorResponse && error.status === 401) {
                session.close();
                void router.navigate(['/login'], { queryParams: { returnUrl: router.url } });
            }
            return throwError(() => error);
        }),
    );
};

/** Only with a live session; otherwise goes to sign in and comes back afterwards. */
export const requireSession: CanActivateFn = (_route, state) => {
    const session = inject(Session);
    if (session.token() !== null) return true;
    session.close();
    return inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
};

/** Sign in and registration make no sense with a live session. */
export const requireNoSession: CanActivateFn = () =>
    inject(Session).token() === null ? true : inject(Router).createUrlTree(['/cuentas']);
