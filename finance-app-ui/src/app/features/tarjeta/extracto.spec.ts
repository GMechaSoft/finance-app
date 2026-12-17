import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { EstadoExtracto, Extracto, TipoCuenta } from '../../core/modelos';
import { cuentaDePrueba, EXTRACTO } from '../../testing/datos';
import { enviar, pulsar, textosDe } from '../../testing/dom';
import { PaginaExtracto } from './pagina-extracto';

const URL = '/api/Cuenta/id-visa/extracto';
const VISA = cuentaDePrueba({ id: 'id-visa', nombre: 'Visa', tipo: TipoCuenta.Credito });
const AHORROS = cuentaDePrueba({ saldo: 5000 });
const PRESTAMO = cuentaDePrueba({ id: 'id-prestamo', nombre: 'Moto', tipo: TipoCuenta.Deuda });

describe('PaginaExtracto', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    async function abrir(cambios: Partial<Extracto> = {}): Promise<ComponentFixture<unknown>> {
        const fixture = TestBed.createComponent(PaginaExtracto);
        fixture.componentRef.setInput('slug', 'visa');
        fixture.detectChanges();
        http.expectOne('/api/Cuenta').flush([VISA, AHORROS, PRESTAMO]);
        http.expectOne(URL).flush({ ...EXTRACTO, ...cambios });
        await fixture.whenStable();
        return fixture;
    }

    const aviso = (fixture: ComponentFixture<unknown>): HTMLElement =>
        (fixture.nativeElement as HTMLElement).querySelector('[role=status]')!;
    const botones = (fixture: ComponentFixture<unknown>): string[] =>
        [...(fixture.nativeElement as HTMLElement).querySelectorAll('button')].map((b) =>
            b.textContent!.trim(),
        );

    it('extracto_WhenItIsPending_ShouldShowItsInstalmentsTotalAndDueDate', async () => {
        const fixture = await abrir();

        const tabla = (fixture.nativeElement as HTMLElement).querySelector('table')!.textContent;
        for (const texto of ['Nevera', 'Nueva', '1 de 3', '400,00', '8,00', '408,00', '800,00'])
            expect(tabla).toContain(texto);
        expect(aviso(fixture).textContent).toContain('a más tardar el 05/01/2027');
        expect((fixture.nativeElement as HTMLElement).textContent).not.toContain('id-');
    });

    it.each([
        [{ pagado: 100, pendiente: 308 }, 'Lo pagado es menor que el total', false],
        [{ estado: EstadoExtracto.Vencido }, 'Venció el 05/01/2027', true],
        [{ estado: EstadoExtracto.Pagado, pendiente: 0 }, 'No queda nada por pagar', false],
        [{ estado: EstadoExtracto.Abierto }, 'todavía no ha cerrado', false],
    ])('extracto_WhenItIs%j_ShouldWarn', async (cambios, texto, alerta) => {
        const fixture = await abrir(cambios);

        expect(aviso(fixture).textContent).toContain(texto);
        expect(aviso(fixture).classList.contains('aviso-error')).toBe(alerta);
    });

    it.each([EstadoExtracto.Abierto, EstadoExtracto.Pagado])(
        'pagar_WhenStateIs%i_ShouldNotBeOffered',
        async (estado) => {
            const fixture = await abrir({ estado, pendiente: 0, interesesRegistrados: 8 });

            expect(botones(fixture)).toEqual(['← Corte anterior', 'Corte siguiente →']);
        },
    );

    it('pagar_WhenSaved_ShouldTransferWhatIsLeftToTheCardAndReadTheStatementAgain', async () => {
        const fixture = await abrir();

        await pulsar(fixture, 'Pagar');
        // Neither the card itself nor a loan can pay it.
        expect(textosDe(fixture, 'cuentaOrigenId')).toHaveLength(2);
        await enviar(fixture);
        const llamada = http.expectOne('/api/Transferencia');
        llamada.flush({});
        http.expectOne('/api/Cuenta').flush([VISA, AHORROS]);
        http.expectOne(`${URL}?fecha=2026-12-15`).flush({
            ...EXTRACTO,
            estado: EstadoExtracto.Pagado,
            pagado: 408,
            pendiente: 0,
        });
        await fixture.whenStable();

        expect(llamada.request.body).toMatchObject({
            cuentaOrigenId: AHORROS.id,
            cuentaDestinoId: VISA.id,
            valor: 408,
            comentario: 'Pago del extracto del 15/12/2026',
        });
        expect(aviso(fixture).textContent).toContain('No queda nada por pagar');
    });

    it('intereses_WhenRegistered_ShouldStopOfferingIt', async () => {
        const fixture = await abrir();

        await pulsar(fixture, 'Registrar intereses');
        http.expectOne({ method: 'POST', url: `${URL}/intereses?fecha=2026-12-15` }).flush({
            ...EXTRACTO,
            interesesRegistrados: 8,
        });
        await fixture.whenStable();

        expect(botones(fixture)).not.toContain('Registrar intereses');
    });

    it('corteSiguiente_WhenPressed_ShouldReadThatStatement', async () => {
        const fixture = await abrir();

        await pulsar(fixture, 'Corte siguiente →');
        http.expectOne(`${URL}?fecha=2027-01-15`).flush({ ...EXTRACTO, corte: '2027-01-15' });
        await fixture.whenStable();

        expect((fixture.nativeElement as HTMLElement).querySelector('h2')!.textContent).toContain(
            '15/01/2027',
        );
    });
});
