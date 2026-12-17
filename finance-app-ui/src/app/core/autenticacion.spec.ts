import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { sesionDePrueba } from '../testing/datos';
import { conSesion, interceptorDeSesion, sinSesion } from './autenticacion';
import { Sesion } from './sesion';

@Component({ template: '' })
class Pagina {}

describe('session', () => {
    let http: HttpTestingController;
    let sesion: Sesion;
    let router: Router;

    beforeEach(() => {
        sessionStorage.clear();
        TestBed.configureTestingModule({
            providers: [
                provideHttpClient(withInterceptors([interceptorDeSesion])),
                provideHttpClientTesting(),
                provideRouter([
                    { path: 'login', component: Pagina, canActivate: [sinSesion] },
                    { path: 'cuentas', component: Pagina, canActivate: [conSesion] },
                ]),
            ],
        });
        http = TestBed.inject(HttpTestingController);
        sesion = TestBed.inject(Sesion);
        router = TestBed.inject(Router);
    });

    it('interceptor_WhenSignedIn_ShouldSendTheTokenOnlyToTheApi', () => {
        sesion.iniciar(sesionDePrueba());

        TestBed.inject(HttpClient).get('/api/Cuenta').subscribe();
        TestBed.inject(HttpClient).get('https://otro.example/dato').subscribe();

        expect(http.expectOne('/api/Cuenta').request.headers.get('Authorization')).toBe(
            'Bearer token-de-prueba',
        );
        const ajena = http.expectOne('https://otro.example/dato').request;
        expect(ajena.headers.has('Authorization')).toBe(false);
    });

    it('interceptor_WhenApiAnswers401_ShouldEndTheSessionAndRememberThePage', async () => {
        sesion.iniciar(sesionDePrueba());
        await router.navigateByUrl('/cuentas');

        TestBed.inject(HttpClient)
            .get('/api/Cuenta')
            .subscribe({ error: () => undefined });
        http.expectOne('/api/Cuenta').flush(null, { status: 401, statusText: 'Unauthorized' });
        await vi.waitFor(() => expect(router.url).toBe('/login?volver=%2Fcuentas'));

        expect(sesion.usuario()).toBeNull();
    });

    it('guard_WhenThereIsNoSession_ShouldGoToSignIn', async () => {
        await router.navigateByUrl('/cuentas');

        expect(router.url).toBe('/login?volver=%2Fcuentas');
    });

    it('guard_WhenTokenExpired_ShouldGoToSignIn', async () => {
        sesion.iniciar(sesionDePrueba(new Date(Date.now() - 1)));

        await router.navigateByUrl('/cuentas');

        expect(router.url).toContain('/login');
        expect(sesion.usuario()).toBeNull();
    });

    it('guard_WhenSignedIn_ShouldSkipTheSignInPage', async () => {
        sesion.iniciar(sesionDePrueba());

        await router.navigateByUrl('/login');

        expect(router.url).toBe('/cuentas');
    });

    it('sesion_WhenPageReloads_ShouldBeRestoredAndCorruptDataIgnored', () => {
        sesion.iniciar(sesionDePrueba());
        expect(TestBed.runInInjectionContext(() => new Sesion()).token()).toBe('token-de-prueba');

        sessionStorage.setItem('finance.sesion', '{roto');
        expect(TestBed.runInInjectionContext(() => new Sesion()).token()).toBeNull();
    });
});
