import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';

export interface RegisterRequest {
  id: string;          // Guid (empty guid for new)
  name: string;
  userName: string;
  email: string;
  contrasenia: string;
  confirmContrasenia: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/user';  // Uses Angular proxy in development

  register(payload: RegisterRequest): Observable<any> {
    return this.http.post(this.apiUrl, payload).pipe(
      catchError((error: HttpErrorResponse) => {
        return throwError(() => error);
      })
    );
  }
}
