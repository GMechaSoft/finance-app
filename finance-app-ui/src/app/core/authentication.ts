import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of, switchMap, throwError } from 'rxjs';
import { Auth } from '../services/auth';
import { Session } from './session';

/**
 * Adds the token to the API calls. When it has expired, or the API answers 401, it asks once for a new one with the
 * kept session; without it the session ended: back to sign in. The `Auth` endpoints are left alone.
 */
export const sessionInterceptor: HttpInterceptorFn = (request, next) => {
    const session = inject(Session);
    const auth = inject(Auth);
    const router = inject(Router);
    if (!request.url.startsWith('/api/') || request.url.startsWith('/api/Auth/')) {
        return next(request);
    }
    // Nobody signed in: registration.
    if (session.user() === null) return next(request);

    const send = () =>
        next(request.clone({ setHeaders: { Authorization: `Bearer ${session.token()}` } }));
    const signOut = (error: unknown) => {
        session.close();
        void router.navigate(['/login'], { queryParams: { returnUrl: router.url } });
        return throwError(() => error);
    };
    const unauthorized = (error: unknown) =>
        error instanceof HttpErrorResponse && error.status === 401;
    const renewAndSend = (error: unknown) =>
        auth
            .renew()
            .pipe(
                switchMap((renewed) =>
                    renewed
                        ? send().pipe(
                              catchError((again: unknown) =>
                                  unauthorized(again) ? signOut(again) : throwError(() => again),
                              ),
                          )
                        : signOut(error),
                ),
            );

    if (session.token() === null) {
        return renewAndSend(new HttpErrorResponse({ status: 401, url: request.url }));
    }
    return send().pipe(
        catchError((error: unknown) =>
            unauthorized(error) ? renewAndSend(error) : throwError(() => error),
        ),
    );
};

/** With a live or kept session; otherwise goes to sign in and comes back afterwards. */
export const requireSession: CanActivateFn = (_route, state) => {
    const session = inject(Session);
    const router = inject(Router);
    if (session.token() !== null) return true;
    return inject(Auth)
        .renew()
        .pipe(
            map((renewed) => {
                if (renewed) return true;
                session.close();
                return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
            }),
        );
};

/** Sign in and registration make no sense with a live or kept session. */
export const requireNoSession: CanActivateFn = () => {
    const router = inject(Router);
    const signedIn = inject(Session).token() !== null;
    return (signedIn ? of(true) : inject(Auth).renew()).pipe(
        map((active) => (active ? router.createUrlTree(['/cuentas']) : true)),
    );
};
