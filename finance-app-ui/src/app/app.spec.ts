import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { Sesion } from './core/sesion';
import { sesionDePrueba } from './testing/datos';

describe('App', () => {
    beforeEach(() => {
        sessionStorage.clear();
        TestBed.configureTestingModule({
            imports: [App],
            providers: [provideRouter([{ path: '**', children: [] }])],
        });
    });

    it('header_WhenThereIsNoSession_ShouldNotShowNavigation', async () => {
        const fixture = TestBed.createComponent(App);
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('nav')).toBeNull();
    });

    it('header_WhenSignedIn_ShouldShowUserNameAndSignOut', async () => {
        const sesion = TestBed.inject(Sesion);
        sesion.iniciar(sesionDePrueba());
        const fixture = TestBed.createComponent(App);
        await fixture.whenStable();
        expect(fixture.nativeElement.textContent).toContain('Ana Pérez');

        fixture.nativeElement.querySelector('button').click();
        await fixture.whenStable();

        expect(sesion.token()).toBeNull();
        expect(fixture.nativeElement.querySelector('nav')).toBeNull();
    });
});
