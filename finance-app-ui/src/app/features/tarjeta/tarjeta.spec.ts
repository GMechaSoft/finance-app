import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Tarjeta, TipoCuenta, TipoTasa } from '../../core/modelos';
import { cuentaDePrueba, TARJETA } from '../../testing/datos';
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

    async function abrir(tarjeta: Tarjeta | null): Promise<ComponentFixture<PaginaTarjeta>> {
        const fixture = TestBed.createComponent(PaginaTarjeta);
        fixture.componentRef.setInput('slug', 'visa');
        fixture.detectChanges();
        http.expectOne('/api/Cuenta').flush([VISA]);
        http.expectOne(URL).flush(tarjeta);
        await fixture.whenStable();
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
