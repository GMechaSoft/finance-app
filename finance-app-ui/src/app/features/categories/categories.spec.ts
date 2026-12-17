import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { CATEGORIES, CONCEPTS } from '../../testing/data';
import { submit, typeInto, press } from '../../testing/dom';
import { Categories } from './categories';

describe('Categories', () => {
    let http: HttpTestingController;

    async function create() {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting()],
        });
        const fixture = TestBed.createComponent(Categories);
        http = TestBed.inject(HttpTestingController);
        list();
        await fixture.whenStable();
        return fixture;
    }

    function list(): void {
        http.expectOne({ method: 'GET', url: '/api/Category' }).flush(CATEGORIES);
        http.expectOne({ method: 'GET', url: '/api/Concept' }).flush(CONCEPTS);
    }

    afterEach(() => http.verify());

    it('list_WhenLoaded_ShouldGroupConceptsAndMarkTheInactiveOnes', async () => {
        const fixture = await create();

        const cards = [...fixture.nativeElement.querySelectorAll('.card')].map(
            (t) => (t as HTMLElement).textContent,
        );
        expect(cards[0]).toContain('Estudios (desactivada)');
        expect(cards[1]).toContain('Arriendo');
        expect(cards[2]).toContain('Telefonía (desactivado)');
        expect(fixture.nativeElement.innerHTML).not.toMatch(/id-(category|concept)-/);
    });

    it('save_WhenCategoryIsNew_ShouldPostItAndRefresh', async () => {
        const fixture = await create();

        await press(fixture, 'Nueva categoría');
        typeInto(fixture, 'name', ' Viajes ');
        await submit(fixture);
        const call = http.expectOne({ method: 'POST', url: '/api/Category' });
        call.flush({});
        list();
        await fixture.whenStable();

        expect(call.request.body).toEqual({ name: 'Viajes' });
        expect(fixture.nativeElement.querySelector('form')).toBeNull();
    });

    it('save_WhenConceptIsNew_ShouldPostItInItsCategory', async () => {
        const fixture = await create();

        // The first card is "Estudios".
        await press(fixture, 'Nuevo concepto');
        typeInto(fixture, 'name', 'Libros');
        await submit(fixture);

        const { request } = http.expectOne({ method: 'POST', url: '/api/Concept' });
        expect(request.body).toEqual({ name: 'Libros', categoryId: 'id-category-1' });
    });

    it('rename_WhenNameIsTaken_ShouldShowTheConflictAndKeepTheForm', async () => {
        const fixture = await create();

        await press(fixture, 'Renombrar');
        typeInto(fixture, 'name', 'Hogar');
        await submit(fixture);
        http.expectOne({ method: 'PUT', url: '/api/Category/id-category-1' }).flush(
            { Message: 'Ya existe una categoría con ese nombre' },
            { status: 409, statusText: 'Conflict' },
        );
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'Ya existe',
        );
        expect(fixture.nativeElement.querySelector('form')).not.toBeNull();
    });

    it('changeStatus_WhenPressed_ShouldAskForTheOppositeState', async () => {
        const fixture = await create();

        await press(fixture, 'Activar');
        http.expectOne({ method: 'POST', url: '/api/Category/id-category-1/activate' });
    });
});
