import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { PERSON } from '../../testing/data';
import { submit, typeInto, press } from '../../testing/dom';
import { Holders } from './holders';

describe('Holders', () => {
    async function create() {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting()],
        });
        const fixture = TestBed.createComponent(Holders);
        const http = TestBed.inject(HttpTestingController);
        http.expectOne('/api/Person').flush([PERSON]);
        await fixture.whenStable();
        return { fixture, http };
    }

    it('save_WhenCreating_ShouldSendBlankOptionalNamesAsNullAndRefresh', async () => {
        const { fixture, http } = await create();
        typeInto(fixture, 'name', 'Luis');
        typeInto(fixture, 'firstSurname', 'Gómez');

        await submit(fixture);
        const call = http.expectOne({ method: 'POST', url: '/api/Person' });
        call.flush(PERSON);

        expect(call.request.body).toEqual({
            name: 'Luis',
            middleName: null,
            firstSurname: 'Gómez',
            secondSurname: null,
        });
        http.expectOne({ method: 'GET', url: '/api/Person' });
    });

    it('edit_WhenPicked_ShouldLoadThePersonAndPutIt', async () => {
        const { fixture, http } = await create();

        await press(fixture, 'Editar');
        typeInto(fixture, 'name', 'Ana María');
        await submit(fixture);

        const { request } = http.expectOne({ method: 'PUT', url: '/api/Person/id-person-1' });
        expect(request.body.name).toBe('Ana María');
        expect(request.body.firstSurname).toBe('Pérez');
    });

    it('delete_WhenPersonHasAccounts_ShouldShowTheConflict', async () => {
        vi.spyOn(window, 'confirm').mockReturnValue(true);
        const { fixture, http } = await create();

        await press(fixture, 'Eliminar');
        http.expectOne({ method: 'DELETE', url: '/api/Person/id-person-1' }).flush(
            { Message: 'La persona tiene cuentas' },
            { status: 409, statusText: 'Conflict' },
        );
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'La persona tiene cuentas',
        );
    });
});
