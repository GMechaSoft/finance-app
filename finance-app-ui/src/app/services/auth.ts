import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { PerfilUsuario, SesionDto } from '../core/modelos';
import { Sesion } from '../core/sesion';

export interface RegisterRequest {
    name: string;
    userName: string;
    email: string;
    contrasenia: string;
    confirmContrasenia: string;
}

export interface Credenciales {
    /** User name or email. */
    identificador: string;
    contrasenia: string;
}

@Injectable({ providedIn: 'root' })
export class Auth {
    private readonly http = inject(HttpClient);
    private readonly sesion = inject(Sesion);

    /** Creates the user. It does not start a session. */
    register(payload: RegisterRequest): Observable<PerfilUsuario> {
        return this.http.post<PerfilUsuario>('/api/User', payload);
    }

    /** Signs in and keeps the session. */
    login(credenciales: Credenciales): Observable<SesionDto> {
        return this.http
            .post<SesionDto>('/api/Auth/login', credenciales)
            .pipe(tap((sesion) => this.sesion.iniciar(sesion)));
    }
}
