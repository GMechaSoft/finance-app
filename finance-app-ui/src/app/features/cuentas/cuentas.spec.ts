import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { Cuenta, Moneda, Nota, TipoCuenta, TipoNota } from '../../core/modelos';
import {
    BANCO,
    CATEGORIAS,
    CONCEPTOS,
    cuentaDePrueba,
    notaDePrueba,
    PERSONA,
    TARJETA,
} from '../../testing/datos';
import { elegir, enviar, escribir, pulsar, textosDe } from '../../testing/dom';
import { DetalleCuenta } from './detalle-cuenta';
import { FormularioCuenta } from './formulario-cuenta';
import { ListaCuentas } from './lista-cuentas';

describe('account screens', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    const responder = (url: string, cuerpo: unknown) => http.expectOne(url).flush(cuerpo as object);

    function crear<T>(componente: Type<T>, slug?: string): ComponentFixture<T> {
        const fixture = TestBed.createComponent(componente);
        if (slug !== undefined) fixture.componentRef.setInput('slug', slug);
        fixture.detectChanges();
        return fixture;
    }

    /** No id may reach what the user sees: neither the text nor the address of a link. */
    function esperarSinIds(fixture: ComponentFixture<unknown>): void {
        const elemento = fixture.nativeElement as HTMLElement;
        const enlaces = [...elemento.querySelectorAll('a')].map((a) => a.getAttribute('href'));
        const visible = [elemento.textContent, ...enlaces].join(' ');
        expect(visible).not.toMatch(/id-(persona|cuenta|nota|entidad|categoria|concepto)-/);
    }

    describe('ListaCuentas', () => {
        it('lista_WhenThereAreAccounts_ShouldShowBalanceEntityAndLinkByName', async () => {
            const fixture = crear(ListaCuentas);
            responder('/api/Cuenta', [cuentaDePrueba({ saldo: -1250.5 })]);
            responder('/api/Persona', [PERSONA]);
            responder('/api/EntidadFinanciera', [BANCO]);
            await fixture.whenStable();

            const texto = fixture.nativeElement.textContent;
            expect(texto).toContain('Ana Pérez');
            expect(texto).toContain('Bancolombia · Ahorros o corriente');
            expect(texto).toContain('1.250,50');
            expect(fixture.nativeElement.querySelector('a.fila').getAttribute('href')).toBe(
                '/cuentas/ahorros-nomina',
            );
            esperarSinIds(fixture);
        });

        it('lista_WhenThereAreNoHolders_ShouldSendToCreateOne', async () => {
            const fixture = crear(ListaCuentas);
            responder('/api/Cuenta', []);
            responder('/api/Persona', []);
            responder('/api/EntidadFinanciera', [BANCO]);
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('a[href="/titulares"]')).not.toBeNull();
            expect(fixture.nativeElement.querySelector('a[href="/nueva-cuenta"]')).toBeNull();
        });
    });

    describe('DetalleCuenta', () => {
        async function abrir(cuenta: Cuenta, notas: Nota[], otras: Cuenta[] = []) {
            const fixture = crear(DetalleCuenta, 'ahorros-nomina');
            responder('/api/Cuenta', [cuenta, ...otras]);
            responder('/api/EntidadFinanciera', [BANCO]);
            responder('/api/Categoria', CATEGORIAS);
            responder('/api/Concepto', CONCEPTOS);
            refrescar(cuenta, notas);
            await fixture.whenStable();
            return fixture;
        }

        function refrescar(cuenta: Cuenta, notas: Nota[]): void {
            responder(`/api/Cuenta/${cuenta.id}`, cuenta);
            responder(`/api/Cuenta/${cuenta.id}/notas`, notas);
        }

        it('detalle_WhenAccountHasMovements_ShouldKeepTheApiOrderAndHideIds', async () => {
            const fixture = await abrir(cuentaDePrueba(), [
                notaDePrueba({
                    id: 'id-nota-2',
                    fecha: '2026-12-05',
                    tipo: TipoNota.Debito,
                    valor: 20,
                }),
                notaDePrueba(),
            ]);

            const filas = [...fixture.nativeElement.querySelectorAll('tbody tr')].map(
                (fila) => (fila as HTMLElement).textContent,
            );
            expect(filas[0]).toContain('05/12/2026');
            expect(filas[0]).toContain('−');
            expect(filas[1]).toContain('02/12/2026');
            expect(filas[1]).toContain('+');
            expect(fixture.nativeElement.textContent).toContain('Bancolombia');
            esperarSinIds(fixture);
        });

        it('recalcular_WhenBalanceDrifted_ShouldShowTheNewBalanceAndTheOldOne', async () => {
            const fixture = await abrir(cuentaDePrueba({ saldo: 999 }), []);

            await pulsar(fixture, 'Recalcular saldo');
            const llamada = http.expectOne('/api/Cuenta/id-cuenta-1/recalcular-saldo');
            llamada.flush(cuentaDePrueba({ saldo: 150 }));
            refrescar(cuentaDePrueba({ saldo: 150 }), []);
            await fixture.whenStable();

            expect(llamada.request.method).toBe('POST');
            expect(fixture.nativeElement.querySelector('.saldo').textContent).toContain('150,00');
            expect(fixture.nativeElement.querySelector('[role=status]').textContent).toContain(
                '999,00',
            );
        });

        it('nota_WhenRegistered_ShouldPostItAndReadTheBalanceAgain', async () => {
            const fixture = await abrir(cuentaDePrueba(), []);

            await pulsar(fixture, 'Nuevo movimiento');
            elegir(fixture, 'tipo', 'Crédito (entra)');
            escribir(fixture, 'valor', '25.5');
            escribir(fixture, 'fecha', '2026-12-10');
            await enviar(fixture);
            const llamada = http.expectOne('/api/Nota');
            llamada.flush(notaDePrueba());
            refrescar(cuentaDePrueba({ saldo: 175.5 }), [notaDePrueba({ valor: 25.5 })]);
            await fixture.whenStable();

            expect(llamada.request.body).toEqual({
                tipo: TipoNota.Credito,
                valor: 25.5,
                fecha: '2026-12-10',
                comentario: null,
                cuentaId: 'id-cuenta-1',
                categoriaId: null,
                conceptoId: null,
            });
            expect(fixture.nativeElement.querySelector('.saldo').textContent).toContain('175,50');
            expect(fixture.nativeElement.querySelector('form')).toBeNull();
        });

        it('nota_WhenClassified_ShouldOfferActiveOptionsOfTheCategoryAndSendThem', async () => {
            const fixture = await abrir(cuentaDePrueba(), []);

            await pulsar(fixture, 'Nuevo movimiento');
            expect(textosDe(fixture, 'categoriaId')).toEqual([
                'Sin clasificar',
                'Hogar',
                'Servicios',
            ]);
            expect(textosDe(fixture, 'conceptoId')).toEqual(['Sin concepto']);
            elegir(fixture, 'categoriaId', 'Servicios');
            await fixture.whenStable();
            expect(textosDe(fixture, 'conceptoId')).toEqual(['Sin concepto', 'Internet']);
            elegir(fixture, 'conceptoId', 'Internet');
            escribir(fixture, 'valor', '10');
            await enviar(fixture);

            const { body } = http.expectOne('/api/Nota').request;
            expect(body.categoriaId).toBe('id-categoria-3');
            expect(body.conceptoId).toBe('id-concepto-2');
        });

        it('nota_WhenCategoryChanges_ShouldDropTheConcept', async () => {
            const fixture = await abrir(cuentaDePrueba(), [
                notaDePrueba({ categoriaId: 'id-categoria-3', conceptoId: 'id-concepto-2' }),
            ]);

            await pulsar(fixture, 'Corregir');
            elegir(fixture, 'categoriaId', 'Hogar');
            await enviar(fixture);

            const { body } = http.expectOne('/api/Nota/id-nota-1').request;
            expect(body.categoriaId).toBe('id-categoria-2');
            expect(body.conceptoId).toBeNull();
        });

        it('nota_WhenItsCategoryIsInactive_ShouldShowItAndKeepItWhenCorrected', async () => {
            const fixture = await abrir(cuentaDePrueba(), [
                notaDePrueba({ categoriaId: 'id-categoria-1' }),
            ]);
            expect(fixture.nativeElement.querySelector('tbody').textContent).toContain('Estudios');

            await pulsar(fixture, 'Corregir');
            expect(textosDe(fixture, 'categoriaId')).toContain('Estudios');
            await enviar(fixture);

            const { body } = http.expectOne('/api/Nota/id-nota-1').request;
            expect(body.categoriaId).toBe('id-categoria-1');
            esperarSinIds(fixture);
        });

        it('detalle_WhenAccountIsACard_ShouldShowTheAvailableLimitAndLinkToTheCard', async () => {
            const visa = cuentaDePrueba({ tipo: TipoCuenta.Credito, saldo: -300 });
            const fixture = crear(DetalleCuenta, 'ahorros-nomina');
            responder('/api/Cuenta', [visa]);
            responder('/api/EntidadFinanciera', [BANCO]);
            responder('/api/Categoria', []);
            responder('/api/Concepto', []);
            refrescar(visa, []);
            responder('/api/Cuenta/id-cuenta-1/tarjeta', TARJETA);
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('dl').textContent).toContain('700,00');
            expect(
                fixture.nativeElement.querySelector('a[href="/cuentas/ahorros-nomina/tarjeta"]'),
            ).not.toBeNull();
        });

        const VISA = cuentaDePrueba({
            id: 'id-cuenta-2',
            nombre: 'Tarjeta Visa',
            tipo: TipoCuenta.Credito,
            saldo: -80,
        });

        it('transferencia_WhenRegistered_ShouldOfferSameCurrencyAccountsAndPostIt', async () => {
            const dolares = cuentaDePrueba({ id: 'id-cuenta-3', moneda: Moneda.USD });
            const fixture = await abrir(cuentaDePrueba(), [], [VISA, dolares]);

            await pulsar(fixture, 'Transferir');
            expect(textosDe(fixture, 'cuentaDestinoId')).toEqual([
                'Elige una cuenta',
                'Tarjeta Visa · Bancolombia · Tarjeta de crédito',
            ]);
            await enviar(fixture);
            http.expectNone('/api/Transferencia');

            elegir(fixture, 'cuentaDestinoId', 'Tarjeta Visa · Bancolombia · Tarjeta de crédito');
            escribir(fixture, 'valor', '40');
            escribir(fixture, 'fecha', '2026-12-10');
            await enviar(fixture);
            const llamada = http.expectOne({ method: 'POST', url: '/api/Transferencia' });
            llamada.flush({});
            refrescar(cuentaDePrueba({ saldo: 110 }), []);
            await fixture.whenStable();

            expect(llamada.request.body).toEqual({
                cuentaOrigenId: 'id-cuenta-1',
                cuentaDestinoId: 'id-cuenta-2',
                valor: 40,
                fecha: '2026-12-10',
                comentario: null,
            });
            expect(fixture.nativeElement.querySelector('.saldo').textContent).toContain('110,00');
            expect(fixture.nativeElement.querySelector('form')).toBeNull();
        });

        it('transferencia_WhenListed_ShouldNameTheOtherAccountAndFixTheTypeWhenCorrected', async () => {
            const pago = notaDePrueba({
                tipo: TipoNota.Debito,
                transferenciaId: 'id-nota-1',
                cuentaContraparteId: VISA.id,
            });
            const fixture = await abrir(cuentaDePrueba(), [pago], [VISA]);
            expect(fixture.nativeElement.querySelector('tbody').textContent).toContain(
                'Transferencia a Tarjeta Visa',
            );
            esperarSinIds(fixture);

            await pulsar(fixture, 'Corregir');
            const tipo = fixture.nativeElement.querySelector('select[formControlName=tipo]');
            expect(tipo.disabled).toBe(true);
            escribir(fixture, 'valor', '60');
            await enviar(fixture);

            // The disabled type is still sent: the API requires it.
            const { body } = http.expectOne('/api/Nota/id-nota-1').request;
            expect(body.tipo).toBe(TipoNota.Debito);
            expect(body.valor).toBe(60);
        });

        it('nota_WhenRejectedByTheBalanceRule_ShouldShowTheReasonAndKeepTheForm', async () => {
            const fixture = await abrir(cuentaDePrueba(), []);

            await pulsar(fixture, 'Nuevo movimiento');
            escribir(fixture, 'valor', '500');
            await enviar(fixture);
            http.expectOne('/api/Nota').flush(
                { Mensaje: 'Error', Validations: ['Saldo: por debajo de 0'] },
                { status: 400, statusText: 'Bad Request' },
            );
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('form').textContent).toContain(
                'Saldo: por debajo de 0',
            );
        });

        it('nota_WhenCorrectingAnotherOne_ShouldLoadItInTheForm', async () => {
            const fixture = await abrir(cuentaDePrueba(), [
                notaDePrueba(),
                notaDePrueba({ id: 'id-nota-2', valor: 70, fecha: '2026-12-01' }),
            ]);
            const valor = () =>
                fixture.nativeElement.querySelector('[formControlName=valor]').value;

            await pulsar(fixture, 'Corregir');
            expect(valor()).toBe('50');
            fixture.nativeElement.querySelectorAll('tbody tr')[1].querySelector('button').click();
            await fixture.whenStable();
            expect(valor()).toBe('70');

            await enviar(fixture);
            expect(http.expectOne('/api/Nota/id-nota-2').request.method).toBe('PUT');
        });

        it('eliminarCuenta_WhenItHasMovements_ShouldShowTheConflict', async () => {
            vi.spyOn(window, 'confirm').mockReturnValue(true);
            const fixture = await abrir(cuentaDePrueba(), [notaDePrueba()]);

            await pulsar(fixture, 'Eliminar cuenta');
            http.expectOne('/api/Cuenta/id-cuenta-1').flush(
                { Mensaje: 'La cuenta tiene notas contables' },
                { status: 409, statusText: 'Conflict' },
            );
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
                'La cuenta tiene notas contables',
            );
        });

        it('detalle_WhenNameDoesNotMatchAnyAccount_ShouldSaySo', async () => {
            const fixture = crear(DetalleCuenta, 'otra-cuenta');
            responder('/api/Cuenta', [cuentaDePrueba()]);
            responder('/api/EntidadFinanciera', [BANCO]);
            responder('/api/Categoria', []);
            responder('/api/Concepto', []);
            await fixture.whenStable();

            expect(fixture.nativeElement.textContent).toContain('No existe esa cuenta');
        });
    });

    describe('FormularioCuenta', () => {
        async function abrir(slug?: string, cuentas: Cuenta[] = []) {
            const navegar = vi
                .spyOn(TestBed.inject(Router), 'navigateByUrl')
                .mockResolvedValue(true);
            const fixture = crear(FormularioCuenta, slug);
            responder('/api/Persona', [PERSONA]);
            responder('/api/EntidadFinanciera', [BANCO]);
            responder('/api/Cuenta', cuentas);
            await fixture.whenStable();
            return { fixture, navegar };
        }

        it('crear_WhenEntityIsNotChosen_ShouldNotCallTheApi', async () => {
            const { fixture } = await abrir();
            escribir(fixture, 'nombre', 'Ahorros nómina');

            await enviar(fixture);

            expect(fixture.nativeElement.querySelectorAll('.error')).toHaveLength(1);
            http.expectNone((peticion) => peticion.method === 'POST');
        });

        it('crear_WhenDataIsValid_ShouldPostTheChosenEntityAndGoToTheList', async () => {
            const { fixture, navegar } = await abrir();
            escribir(fixture, 'nombre', 'Tarjeta Visa');
            elegir(fixture, 'idEntidadFinanciera', 'Bancolombia');
            elegir(fixture, 'tipo', 'Tarjeta de crédito');
            escribir(fixture, 'saldo', '-200.5');
            escribir(fixture, 'fechaCorte', '2026-12-30');

            await enviar(fixture);
            const llamada = http.expectOne({ method: 'POST', url: '/api/Cuenta' });
            llamada.flush(cuentaDePrueba());

            expect(llamada.request.body).toEqual({
                personaId: PERSONA.id,
                nombre: 'Tarjeta Visa',
                tipo: TipoCuenta.Credito,
                idEntidadFinanciera: BANCO.id,
                moneda: Moneda.COP,
                saldo: -200.5,
                fechaCorte: '2026-12-30',
                observacion: null,
            });
            expect(navegar).toHaveBeenCalledWith('/cuentas');
            esperarSinIds(fixture);
        });

        it('editar_WhenAccountExists_ShouldLoadItWithoutOwnerNorBalanceAndPutIt', async () => {
            const { fixture } = await abrir('ahorros-nomina', [
                cuentaDePrueba({ moneda: Moneda.USD }),
            ]);
            const campo = (nombre: string) =>
                fixture.nativeElement.querySelector(`[formControlName=${nombre}]`);
            expect(campo('nombre').value).toBe('Ahorros nómina');
            expect(campo('personaId')).toBeNull();
            expect(campo('saldo')).toBeNull();

            await enviar(fixture);
            const llamada = http.expectOne({ method: 'PUT', url: '/api/Cuenta/id-cuenta-1' });

            expect(llamada.request.body.moneda).toBe(Moneda.USD);
            expect(llamada.request.body.idEntidadFinanciera).toBe(BANCO.id);
        });
    });
});
