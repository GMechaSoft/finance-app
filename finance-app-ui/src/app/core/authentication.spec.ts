import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { testSession } from '../testing/data';
import { requireSession, sessionInterceptor, requireNoSession } from './authentication';
import { Session } from './session';

@Component({ template: '' })
class Page {}

describe('session', () => {
    let http: HttpTestingController;
    let session: Session;
    let router: Router;

    beforeEach(() => {
        sessionStorage.clear();
        TestBed.configureTestingModule({
            providers: [
                provideHttpClient(withInterceptors([sessionInterceptor])),
                provideHttpClientTesting(),
                provideRouter([
                    { path: 'login', component: Page, canActivate: [requireNoSession] },
                    { path: 'cuentas', component: Page, canActivate: [requireSession] },
                ]),
            ],
        });
        http = TestBed.inject(HttpTestingController);
        session = TestBed.inject(Session);
        router = TestBed.inject(Router);
    });

    it('interceptor_WhenSignedIn_ShouldSendTheTokenOnlyToTheApi', () => {
        session.start(testSession());

        TestBed.inject(HttpClient).get('/api/Account').subscribe();
        TestBed.inject(HttpClient).get('https://otro.example/dato').subscribe();

        expect(http.expectOne('/api/Account').request.headers.get('Authorization')).toBe(
            'Bearer token-de-prueba',
        );
        const foreign = http.expectOne('https://otro.example/dato').request;
        expect(foreign.headers.has('Authorization')).toBe(false);
    });

    it('interceptor_WhenApiAnswers401_ShouldEndTheSessionAndRememberThePage', async () => {
        session.start(testSession());
        await router.navigateByUrl('/cuentas');

        TestBed.inject(HttpClient)
            .get('/api/Account')
            .subscribe({ error: () => undefined });
        http.expectOne('/api/Account').flush(null, { status: 401, statusText: 'Unauthorized' });
        await vi.waitFor(() => expect(router.url).toBe('/login?returnUrl=%2Fcuentas'));

        expect(session.user()).toBeNull();
    });

    it('guard_WhenThereIsNoSession_ShouldGoToSignIn', async () => {
        await router.navigateByUrl('/cuentas');

        expect(router.url).toBe('/login?returnUrl=%2Fcuentas');
    });

    it('guard_WhenTokenExpired_ShouldGoToSignIn', async () => {
        session.start(testSession(new Date(Date.now() - 1)));

        await router.navigateByUrl('/cuentas');

        expect(router.url).toContain('/login');
        expect(session.user()).toBeNull();
    });

    it('guard_WhenSignedIn_ShouldSkipTheSignInPage', async () => {
        session.start(testSession());

        await router.navigateByUrl('/login');

        expect(router.url).toBe('/cuentas');
    });

    it('session_WhenPageReloads_ShouldBeRestoredAndCorruptDataIgnored', () => {
        session.start(testSession());
        expect(TestBed.runInInjectionContext(() => new Session()).token()).toBe('token-de-prueba');

        sessionStorage.setItem('finance.session', '{roto');
        expect(TestBed.runInInjectionContext(() => new Session()).token()).toBeNull();
    });
});
