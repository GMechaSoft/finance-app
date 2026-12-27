import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { Session } from './core/session';
import { testSession } from './testing/data';

describe('App', () => {
    beforeEach(() => {
        sessionStorage.clear();
        TestBed.configureTestingModule({
            imports: [App],
            providers: [
                provideHttpClient(),
                provideHttpClientTesting(),
                provideRouter([{ path: '**', children: [] }]),
            ],
        });
    });

    it('header_WhenThereIsNoSession_ShouldNotShowNavigation', async () => {
        const fixture = TestBed.createComponent(App);
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('nav')).toBeNull();
    });

    it('header_WhenSignedIn_ShouldShowUserNameAndSignOut', async () => {
        const session = TestBed.inject(Session);
        session.start(testSession());
        const fixture = TestBed.createComponent(App);
        await fixture.whenStable();
        expect(fixture.nativeElement.textContent).toContain('Ana Pérez');

        fixture.nativeElement.querySelector('button').click();
        TestBed.inject(HttpTestingController)
            .expectOne('/api/Auth/logout')
            .flush(null, { status: 204, statusText: 'No Content' });
        await fixture.whenStable();

        expect(session.token()).toBeNull();
        expect(fixture.nativeElement.querySelector('nav')).toBeNull();
    });
});
