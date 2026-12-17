import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Compra, Tarjeta, TipoCuenta, TipoTasa } from '../../core/modelos';
import { COMPRA, cuentaDePrueba, TARJETA } from '../../testing/datos';
import { elegir, enviar, escribir, pulsar } from '../../testing/dom';
import { PaginaTarjeta } from './pagina-tarjeta';

const URL = '/api/Cuenta/id-cuenta-1/tarjeta';
const VISA = cuentaDePrueba({ nombre: 'Visa', tipo: TipoCuenta.Credito, saldo: -300 });

describe('PaginaTarjeta', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    /** The purchases, read when there is card data and after every change. */
    async function responderCompras(
        fixture: ComponentFixture<PaginaTarjeta>,
        compras: Compra[],
    ): Promise<void> {
        http.expectOne('/api/Cuenta/id-cuenta-1/compras').flush(compras);
        http.expectOne('/api/Categoria').flush([]);
        http.expectOne('/api/Concepto').flush([]);
        await fixture.whenStable();
    }

    async function abrir(
        tarjeta: Tarjeta | null,
        compras: Compra[] = [],
    ): Promise<ComponentFixture<PaginaTarjeta>> {
        const fixture = TestBed.createComponent(PaginaTarjeta);
        fixture.componentRef.setInput('slug', 'visa');
        fixture.detectChanges();
        http.expectOne('/api/Cuenta').flush([VISA]);
        http.expectOne(URL).flush(tarjeta);
        await fixture.whenStable();
        if (tarjeta !== null) await responderCompras(fixture, compras);
        return fixture;
    }

    it('pagina_WhenCardHasData_ShouldShowTheLimitAndBothFormsOfEachRate', async () => {
        const fixture = await abrir(TARJETA);

        const texto = fixture.nativeElement.textContent;
        expect(fixture.nativeElement.querySelector('.saldo').textContent).toContain('700,00');
        expect(texto).toContain('26,8242 % EA · 2 % MV');
        expect(texto).toContain('15/01/2027');
        expect(texto).not.toContain('id-cuenta');
    });

    it('guardar_WhenCardHasNoData_ShouldSendEachRateAsItWasTyped', async () => {
        const fixture = await abrir(null);
        const dia = fixture.nativeElement.querySelector('[formControlName=diaCorte]');
        expect(dia.value).toBe('30');

        escribir(fixture, 'diaCorte', '15');
        escribir(fixture, 'diaLimitePago', '5');
        escribir(fixture, 'cupo', '1000');
        escribir(fixture, 'tasaCompras', '2');
        elegir(fixture, 'tipoTasaCompras', 'Mensual vencida (MV)');
        escribir(fixture, 'tasaAvances', '30');
        await enviar(fixture);
        const llamada = http.expectOne({ method: 'PUT', url: URL });
        llamada.flush(TARJETA);
        await fixture.whenStable();
        await responderCompras(fixture, []);

        expect(llamada.request.body).toEqual({
            diaCorte: 15,
            diaLimitePago: 5,
            cupo: 1000,
            tasaCompras: { valor: 2, tipo: TipoTasa.MensualVencida },
            tasaAvances: { valor: 30, tipo: TipoTasa.EfectivaAnual },
        });
        expect(fixture.nativeElement.querySelector('form')).toBeNull();
    });

    it('editar_WhenADayIsOutOfRange_ShouldNotCallTheApi', async () => {
        const fixture = await abrir(TARJETA);

        await pulsar(fixture, 'Editar datos');
        escribir(fixture, 'diaCorte', '32');
        await enviar(fixture);

        expect(fixture.nativeElement.textContent).toContain('Debe ser como máximo 31.');
    });

    it('compras_WhenThereAreSome_ShouldShowWhatIsBilledAndTheInstalmentsOnDemand', async () => {
        const fixture = await abrir(TARJETA, [COMPRA]);
        const tablas = () => fixture.nativeElement.querySelectorAll('table');

        const fila = tablas()[0].querySelector('tbody').textContent;
        expect(fila).toContain('Nevera');
        expect(fila).toContain('1 de 3');
        expect(fila).toContain('800,00');
        expect(fila).toContain('32,00');
        expect(tablas()).toHaveLength(1);

        await pulsar(fixture, 'Cuotas');
        expect(tablas()[1].querySelectorAll('tbody tr')).toHaveLength(3);
        expect(tablas()[1].textContent).toContain('416,00');
        expect(fixture.nativeElement.textContent).not.toContain('id-');
    });

    it('compra_WhenItIsAnAdvance_ShouldTakeTheRateOfAdvancesAndRefreshTheLimit', async () => {
        const fixture = await abrir(TARJETA);

        await pulsar(fixture, 'Nueva compra');
        const tasa = fixture.nativeElement.querySelector('[formControlName=tasaMensual]');
        expect(tasa.value).toBe('2');
        fixture.nativeElement.querySelector('[formControlName=esAvance]').click();
        await fixture.whenStable();
        expect(tasa.value).toBe('2.210445');
        escribir(fixture, 'descripcion', 'Cajero');
        escribir(fixture, 'fecha', '2026-12-05');
        escribir(fixture, 'valor', '100');
        await enviar(fixture);
        const llamada = http.expectOne('/api/Compra');
        llamada.flush(COMPRA);
        await responderCompras(fixture, [COMPRA]);
        http.expectOne(URL).flush({ ...TARJETA, cupoDisponible: 600 });
        await fixture.whenStable();

        expect(llamada.request.body).toEqual({
            cuentaId: 'id-cuenta-1',
            fecha: '2026-12-05',
            descripcion: 'Cajero',
            valor: 100,
            numeroCuotas: 1,
            esAvance: true,
            tasaMensual: 2.210445,
            radicado: null,
            categoriaId: null,
            conceptoId: null,
        });
        expect(fixture.nativeElement.querySelector('.saldo').textContent).toContain('600,00');
    });

    it('compra_WhenCorrected_ShouldKeepItsOwnRate', async () => {
        const fixture = await abrir(TARJETA, [{ ...COMPRA, tasaMensual: 1.5 }]);

        await pulsar(fixture, 'Corregir');
        escribir(fixture, 'numeroCuotas', '6');
        await enviar(fixture);

        const { body, method } = http.expectOne('/api/Compra/id-compra-1').request;
        expect(method).toBe('PUT');
        expect(body.tasaMensual).toBe(1.5);
        expect(body.numeroCuotas).toBe(6);
    });

    it('pagina_WhenAccountIsNotACard_ShouldSaySo', async () => {
        const fixture = TestBed.createComponent(PaginaTarjeta);
        fixture.componentRef.setInput('slug', 'ahorros-nomina');
        fixture.detectChanges();
        http.expectOne('/api/Cuenta').flush([cuentaDePrueba()]);
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'No existe esa tarjeta',
        );
    });
});
