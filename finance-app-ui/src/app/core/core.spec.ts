import { HttpErrorResponse } from '@angular/common/http';
import { FormControl } from '@angular/forms';
import { cuentaDePrueba, PERSONA } from '../testing/datos';
import { mensajeDeError } from './errores';
import { formatearFecha, formatearImporte, hoyIso, nombreCompleto, textoOpcional } from './formato';
import { Moneda } from './modelos';
import { slugsDeCuentas } from './slugs';
import { dosDecimales, textoObligatorio } from './validadores';

describe('slugsDeCuentas', () => {
    it('slug_WhenNameHasAccentsAndSymbols_ShouldBeUrlSafe', () => {
        const slugs = slugsDeCuentas([cuentaDePrueba({ nombre: ' Ahorros  Nómina (año 2) ' })]);

        expect([...slugs.values()]).toEqual(['ahorros-nomina-ano-2']);
    });

    it('slug_WhenNamesCollide_ShouldNumberThemByCreationWhateverTheListOrder', () => {
        const vieja = cuentaDePrueba({ id: 'a' });
        const nueva = cuentaDePrueba({ id: 'b' });

        const slugs = slugsDeCuentas([nueva, vieja]);

        expect(slugs.get('a')).toBe('ahorros-nomina');
        expect(slugs.get('b')).toBe('ahorros-nomina-2');
    });

    it('slug_WhenNumberedNameIsTaken_ShouldStillBeUnique', () => {
        const slugs = slugsDeCuentas([
            cuentaDePrueba({ id: 'a', nombre: 'Caja 2' }),
            cuentaDePrueba({ id: 'b', nombre: 'Caja' }),
            cuentaDePrueba({ id: 'c', nombre: 'Caja' }),
            cuentaDePrueba({ id: 'd', nombre: '💰💰' }),
        ]);

        expect([...slugs.values()]).toEqual(['caja-2', 'caja', 'caja-3', 'cuenta']);
    });
});

describe('mensajeDeError', () => {
    const respuesta = (status: number, error: unknown) => new HttpErrorResponse({ status, error });

    it('mensaje_WhenApiSendsValidations_ShouldListThem', () => {
        const error = respuesta(400, { Mensaje: 'Error', Validations: ['Uno', 'Dos'] });

        expect(mensajeDeError(error)).toBe('Uno\nDos');
    });

    it('mensaje_WhenApiSendsOnlyMessage_ShouldShowIt', () => {
        expect(mensajeDeError(respuesta(409, { Mensaje: 'La cuenta tiene notas' }))).toBe(
            'La cuenta tiene notas',
        );
    });

    it('mensaje_WhenRecordIsMissing_ShouldNotShowTheIdOfTheApiMessage', () => {
        expect(
            mensajeDeError(respuesta(404, { Mensaje: 'Cuenta 123-abc not found' })),
        ).not.toContain('123-abc');
    });

    it('mensaje_WhenServerIsDownOrBodyIsUnknown_ShouldStillSaySomething', () => {
        expect(mensajeDeError(respuesta(0, null))).toContain('no responde');
        expect(mensajeDeError(respuesta(400, 'texto'))).not.toBe('');
    });
});

describe('formato', () => {
    it('importe_WhenFormatted_ShouldUseColombianSeparatorsAndTwoDecimals', () => {
        expect(formatearImporte(1500000.5, Moneda.COP)).toContain('1.500.000,50');
        expect(formatearImporte(-10, Moneda.USD)).toContain('10,00');
    });

    it('fechas_WhenConverted_ShouldKeepTheLocalDay', () => {
        expect(formatearFecha('2026-12-01')).toBe('01/12/2026');
        expect(hoyIso(new Date(2026, 0, 5, 23, 59))).toBe('2026-01-05');
    });

    it('textos_WhenOptionalPartsAreMissing_ShouldSkipThem', () => {
        expect(nombreCompleto(PERSONA)).toBe('Ana Pérez');
        expect(textoOpcional('  ')).toBeNull();
        expect(textoOpcional(' nota ')).toBe('nota');
    });
});

describe('validadores', () => {
    it('dosDecimales_WhenAmountHasMore_ShouldReject', () => {
        expect(dosDecimales(new FormControl(19.99))).toBeNull();
        expect(dosDecimales(new FormControl(1234567.1))).toBeNull();
        expect(dosDecimales(new FormControl(0.005))).toEqual({ decimales: true });
    });

    it('textoObligatorio_WhenBlank_ShouldReject', () => {
        expect(textoObligatorio(new FormControl('  '))).toEqual({ required: true });
        expect(textoObligatorio(new FormControl('a'))).toBeNull();
    });
});
