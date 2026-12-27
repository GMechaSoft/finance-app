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

    const none = { status: 401, statusText: 'Unauthorized' };

    function refresh() {
        const call = http.expectOne('/api/Auth/refresh');
        expect(call.request.headers.get('X-Session-Request')).toBe('1');
        return call;
    }

    it('interceptor_WhenApiAnswers401AndNothingIsKept_ShouldEndTheSession', async () => {
        session.start(testSession());
        await router.navigateByUrl('/cuentas');

        TestBed.inject(HttpClient)
            .get('/api/Account')
            .subscribe({ error: () => undefined });
        http.expectOne('/api/Account').flush(null, none);
        refresh().flush(null, none);
        // The login page asks again before showing itself.
        await vi.waitFor(() => refresh().flush(null, none));
        await vi.waitFor(() => expect(router.url).toBe('/login?returnUrl=%2Fcuentas'));

        expect(session.user()).toBeNull();
    });

    it('interceptor_WhenTheSessionIsKept_ShouldRenewOnceAndRetryEveryCall', () => {
        session.start(testSession());
        const answers: unknown[] = [];

        TestBed.inject(HttpClient)
            .get('/api/Account')
            .subscribe((a) => answers.push(a));
        TestBed.inject(HttpClient)
            .get('/api/Note')
            .subscribe((a) => answers.push(a));
        http.expectOne('/api/Account').flush(null, none);
        http.expectOne('/api/Note').flush(null, none);
        refresh().flush({ ...testSession(), token: 'nuevo' });

        for (const url of ['/api/Account', '/api/Note']) {
            const call = http.expectOne(url);
            expect(call.request.headers.get('Authorization')).toBe('Bearer nuevo');
            call.flush(url);
        }
        expect(answers).toEqual(['/api/Account', '/api/Note']);
    });

    it('interceptor_WhenTheTokenExpired_ShouldRenewBeforeCalling', () => {
        session.start(testSession(new Date(Date.now() - 1)));

        TestBed.inject(HttpClient).get('/api/Account').subscribe();
        http.expectNone('/api/Account');
        refresh().flush({ ...testSession(), token: 'nuevo' });

        expect(http.expectOne('/api/Account').request.headers.get('Authorization')).toBe(
            'Bearer nuevo',
        );
    });

    it('guard_WhenThereIsNoSession_ShouldGoToSignIn', async () => {
        const navigation = router.navigateByUrl('/cuentas');
        await vi.waitFor(() => refresh().flush(null, none));
        await vi.waitFor(() => refresh().flush(null, none));
        await navigation;

        await vi.waitFor(() => expect(router.url).toBe('/login?returnUrl=%2Fcuentas'));
    });

    it('guard_WhenTheSessionIsKept_ShouldOpenThePageAfterReopeningTheBrowser', async () => {
        const navigation = router.navigateByUrl('/cuentas');
        await vi.waitFor(() => refresh().flush(testSession()));
        await navigation;

        expect(router.url).toBe('/cuentas');
        expect(session.token()).toBe('token-de-prueba');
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
