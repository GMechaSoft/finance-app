import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { CATEGORIAS, CONCEPTOS } from '../../testing/datos';
import { enviar, escribir, pulsar } from '../../testing/dom';
import { Categorias } from './categorias';

describe('Categorias', () => {
    let http: HttpTestingController;

    async function crear() {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting()],
        });
        const fixture = TestBed.createComponent(Categorias);
        http = TestBed.inject(HttpTestingController);
        listar();
        await fixture.whenStable();
        return fixture;
    }

    function listar(): void {
        http.expectOne({ method: 'GET', url: '/api/Categoria' }).flush(CATEGORIAS);
        http.expectOne({ method: 'GET', url: '/api/Concepto' }).flush(CONCEPTOS);
    }

    afterEach(() => http.verify());

    it('lista_WhenLoaded_ShouldGroupConceptsAndMarkTheInactiveOnes', async () => {
        const fixture = await crear();

        const tarjetas = [...fixture.nativeElement.querySelectorAll('.tarjeta')].map(
            (t) => (t as HTMLElement).textContent,
        );
        expect(tarjetas[0]).toContain('Estudios (desactivada)');
        expect(tarjetas[1]).toContain('Arriendo');
        expect(tarjetas[2]).toContain('Telefonía (desactivado)');
        expect(fixture.nativeElement.innerHTML).not.toMatch(/id-(categoria|concepto)-/);
    });

    it('guardar_WhenCategoryIsNew_ShouldPostItAndRefresh', async () => {
        const fixture = await crear();

        await pulsar(fixture, 'Nueva categoría');
        escribir(fixture, 'nombre', ' Viajes ');
        await enviar(fixture);
        const llamada = http.expectOne({ method: 'POST', url: '/api/Categoria' });
        llamada.flush({});
        listar();
        await fixture.whenStable();

        expect(llamada.request.body).toEqual({ nombre: 'Viajes' });
        expect(fixture.nativeElement.querySelector('form')).toBeNull();
    });

    it('guardar_WhenConceptIsNew_ShouldPostItInItsCategory', async () => {
        const fixture = await crear();

        // The first card is "Estudios".
        await pulsar(fixture, 'Nuevo concepto');
        escribir(fixture, 'nombre', 'Libros');
        await enviar(fixture);

        const { request } = http.expectOne({ method: 'POST', url: '/api/Concepto' });
        expect(request.body).toEqual({ nombre: 'Libros', categoriaId: 'id-categoria-1' });
    });

    it('renombrar_WhenNameIsTaken_ShouldShowTheConflictAndKeepTheForm', async () => {
        const fixture = await crear();

        await pulsar(fixture, 'Renombrar');
        escribir(fixture, 'nombre', 'Hogar');
        await enviar(fixture);
        http.expectOne({ method: 'PUT', url: '/api/Categoria/id-categoria-1' }).flush(
            { Mensaje: 'Ya existe una categoría con ese nombre' },
            { status: 409, statusText: 'Conflict' },
        );
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'Ya existe',
        );
        expect(fixture.nativeElement.querySelector('form')).not.toBeNull();
    });

    it('cambiarEstado_WhenPressed_ShouldAskForTheOppositeState', async () => {
        const fixture = await crear();

        await pulsar(fixture, 'Activar');
        http.expectOne({ method: 'POST', url: '/api/Categoria/id-categoria-1/activar' });
    });
});
