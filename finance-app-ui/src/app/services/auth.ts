import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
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
}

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
}
