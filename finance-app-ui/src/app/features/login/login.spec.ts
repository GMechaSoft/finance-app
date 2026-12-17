import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { Sesion } from '../../core/sesion';
import { escribir, enviar } from '../../testing/dom';
import { sesionDePrueba } from '../../testing/datos';
import { Login } from './login';

describe('Login', () => {
    async function crear(volver?: string) {
        sessionStorage.clear();
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        const navegar = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
        const fixture = TestBed.createComponent(Login);
        fixture.componentRef.setInput('volver', volver);
        await fixture.whenStable();
        return { fixture, navegar, http: TestBed.inject(HttpTestingController) };
    }

    it('entrar_WhenFieldsAreBlank_ShouldShowErrorsAndNotCallTheApi', async () => {
        const { fixture, http } = await crear();

        await enviar(fixture);

        expect(fixture.nativeElement.querySelectorAll('.error')).toHaveLength(2);
        http.expectNone('/api/Auth/login');
    });

    it('entrar_WhenCredentialsAreValid_ShouldKeepSessionAndReturnToThePage', async () => {
        const { fixture, http, navegar } = await crear('/titulares');
        escribir(fixture, 'identificador', 'anaperez');
        escribir(fixture, 'contrasenia', 'Clave12345!');

        await enviar(fixture);
        const llamada = http.expectOne('/api/Auth/login');
        llamada.flush(sesionDePrueba());

        expect(llamada.request.body).toEqual({
            identificador: 'anaperez',
            contrasenia: 'Clave12345!',
        });
        expect(TestBed.inject(Sesion).token()).toBe('token-de-prueba');
        expect(navegar).toHaveBeenCalledWith('/titulares');
    });

    it('entrar_WhenCredentialsAreWrong_ShouldShowTheApiMessageAndAllowRetry', async () => {
        const { fixture, http } = await crear();
        escribir(fixture, 'identificador', 'anaperez');
        escribir(fixture, 'contrasenia', 'mala');

        await enviar(fixture);
        http.expectOne('/api/Auth/login').flush(
            { Mensaje: 'Usuario o contraseña incorrectos' },
            { status: 401, statusText: 'Unauthorized' },
        );
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'Usuario o contraseña incorrectos',
        );
        expect(fixture.nativeElement.querySelector('button').disabled).toBe(false);
    });
});
