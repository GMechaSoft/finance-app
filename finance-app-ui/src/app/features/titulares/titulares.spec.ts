import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { PERSONA } from '../../testing/datos';
import { enviar, escribir, pulsar } from '../../testing/dom';
import { Titulares } from './titulares';

describe('Titulares', () => {
    async function crear() {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting()],
        });
        const fixture = TestBed.createComponent(Titulares);
        const http = TestBed.inject(HttpTestingController);
        http.expectOne('/api/Persona').flush([PERSONA]);
        await fixture.whenStable();
        return { fixture, http };
    }

    it('guardar_WhenCreating_ShouldSendBlankOptionalNamesAsNullAndRefresh', async () => {
        const { fixture, http } = await crear();
        escribir(fixture, 'nombre', 'Luis');
        escribir(fixture, 'primerApellido', 'Gómez');

        await enviar(fixture);
        const llamada = http.expectOne({ method: 'POST', url: '/api/Persona' });
        llamada.flush(PERSONA);

        expect(llamada.request.body).toEqual({
            nombre: 'Luis',
            segundoNombre: null,
            primerApellido: 'Gómez',
            segundoApellido: null,
        });
        http.expectOne({ method: 'GET', url: '/api/Persona' });
    });

    it('editar_WhenPicked_ShouldLoadThePersonAndPutIt', async () => {
        const { fixture, http } = await crear();

        await pulsar(fixture, 'Editar');
        escribir(fixture, 'nombre', 'Ana María');
        await enviar(fixture);

        const { request } = http.expectOne({ method: 'PUT', url: '/api/Persona/id-persona-1' });
        expect(request.body.nombre).toBe('Ana María');
        expect(request.body.primerApellido).toBe('Pérez');
    });

    it('eliminar_WhenPersonHasAccounts_ShouldShowTheConflict', async () => {
        vi.spyOn(window, 'confirm').mockReturnValue(true);
        const { fixture, http } = await crear();

        await pulsar(fixture, 'Eliminar');
        http.expectOne({ method: 'DELETE', url: '/api/Persona/id-persona-1' }).flush(
            { Mensaje: 'La persona tiene cuentas' },
            { status: 409, statusText: 'Conflict' },
        );
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'La persona tiene cuentas',
        );
    });
});
