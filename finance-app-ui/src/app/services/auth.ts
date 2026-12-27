import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, finalize, map, Observable, of, shareReplay, tap } from 'rxjs';
import { UserProfile, SessionDto } from '../core/models';
import { Session } from '../core/session';

export interface RegisterRequest {
    name: string;
    userName: string;
    email: string;
    password: string;
    confirmPassword: string;
}

export interface Credentials {
    /** User name or email. */
    identifier: string;
    password: string;
    /** Whether this browser keeps the session after it is closed. */
    rememberMe: boolean;
}

/** The API only takes the session cookie from requests with this header, which another site cannot add. */
const FROM_THE_APP = { headers: { 'X-Session-Request': '1' } };

@Injectable({ providedIn: 'root' })
export class Auth {
    private readonly http = inject(HttpClient);
    private readonly session = inject(Session);

    /** Creates the user. It does not start a session. */
    register(payload: RegisterRequest): Observable<UserProfile> {
        return this.http.post<UserProfile>('/api/User', payload);
    }

    /** Signs in and keeps the session. */
    login(credentials: Credentials): Observable<SessionDto> {
        return this.http
            .post<SessionDto>('/api/Auth/login', credentials)
            .pipe(tap((session) => this.session.start(session)));
    }

    /** The renewal under way, shared by every call that needs it. */
    private renewal: Observable<boolean> | null = null;

    /** Gets a new token from the kept session. `false` when there is none. */
    renew(): Observable<boolean> {
        this.renewal ??= this.http.post<SessionDto>('/api/Auth/refresh', null, FROM_THE_APP).pipe(
            tap((session) => this.session.start(session)),
            map(() => true),
            catchError(() => of(false)),
            finalize(() => (this.renewal = null)),
            shareReplay({ bufferSize: 1, refCount: false }),
        );
        return this.renewal;
    }

    /** Ends the session here and on the server. It stays open when the server cannot be reached. */
    logout(): Observable<void> {
        return this.http
            .post<void>('/api/Auth/logout', null, FROM_THE_APP)
            .pipe(tap(() => this.session.close()));
    }
}
