import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { Session } from '../../core/session';
import { typeInto, submit } from '../../testing/dom';
import { testSession } from '../../testing/data';
import { Login } from './login';

describe('Login', () => {
    async function create(returnUrl?: string) {
        sessionStorage.clear();
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
        const fixture = TestBed.createComponent(Login);
        fixture.componentRef.setInput('returnUrl', returnUrl);
        await fixture.whenStable();
        return { fixture, navigate, http: TestBed.inject(HttpTestingController) };
    }

    it('signIn_WhenFieldsAreBlank_ShouldShowErrorsAndNotCallTheApi', async () => {
        const { fixture, http } = await create();

        await submit(fixture);

        expect(fixture.nativeElement.querySelectorAll('.error')).toHaveLength(2);
        http.expectNone('/api/Auth/login');
    });

    it('signIn_WhenCredentialsAreValid_ShouldKeepSessionAndReturnToThePage', async () => {
        const { fixture, http, navigate } = await create('/titulares');
        typeInto(fixture, 'identifier', 'anaperez');
        typeInto(fixture, 'password', 'Clave12345!');

        await submit(fixture);
        const call = http.expectOne('/api/Auth/login');
        call.flush(testSession());

        expect(call.request.body).toEqual({
            identifier: 'anaperez',
            password: 'Clave12345!',
            rememberMe: false,
        });
        expect(TestBed.inject(Session).token()).toBe('token-de-prueba');
        expect(navigate).toHaveBeenCalledWith('/titulares');
    });

    it('signIn_WhenCredentialsAreWrong_ShouldShowTheApiMessageAndAllowRetry', async () => {
        const { fixture, http } = await create();
        typeInto(fixture, 'identifier', 'anaperez');
        typeInto(fixture, 'password', 'mala');

        await submit(fixture);
        http.expectOne('/api/Auth/login').flush(
            { Message: 'Usuario o contraseña incorrectos' },
            { status: 401, statusText: 'Unauthorized' },
        );
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'Usuario o contraseña incorrectos',
        );
        expect(fixture.nativeElement.querySelector('button').disabled).toBe(false);
    });
});
