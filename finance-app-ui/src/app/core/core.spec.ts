import { HttpErrorResponse } from '@angular/common/http';
import { FormControl } from '@angular/forms';
import { testAccount, PERSON } from '../testing/data';
import { errorMessage } from './errors';
import { formatDate, formatMoney, todayIso, fullName, optionalText } from './format';
import { Currency } from './models';
import { accountSlugs } from './slugs';
import { twoDecimals, requiredText } from './validators';

describe('accountSlugs', () => {
    it('slug_WhenNameHasAccentsAndSymbols_ShouldBeUrlSafe', () => {
        const slugs = accountSlugs([testAccount({ name: ' Ahorros  Nómina (año 2) ' })]);

        expect([...slugs.values()]).toEqual(['ahorros-nomina-ano-2']);
    });

    it('slug_WhenNamesCollide_ShouldNumberThemByCreationWhateverTheListOrder', () => {
        const old = testAccount({ id: 'a' });
        const newItem = testAccount({ id: 'b' });

        const slugs = accountSlugs([newItem, old]);

        expect(slugs.get('a')).toBe('ahorros-nomina');
        expect(slugs.get('b')).toBe('ahorros-nomina-2');
    });

    it('slug_WhenNumberedNameIsTaken_ShouldStillBeUnique', () => {
        const slugs = accountSlugs([
            testAccount({ id: 'a', name: 'Caja 2' }),
            testAccount({ id: 'b', name: 'Caja' }),
            testAccount({ id: 'c', name: 'Caja' }),
            testAccount({ id: 'd', name: '💰💰' }),
        ]);

        expect([...slugs.values()]).toEqual(['caja-2', 'caja', 'caja-3', 'cuenta']);
    });
});

describe('errorMessage', () => {
    const response = (status: number, error: unknown) => new HttpErrorResponse({ status, error });

    it('message_WhenApiSendsValidations_ShouldListThem', () => {
        const error = response(400, { Message: 'Error', Validations: ['Uno', 'Dos'] });

        expect(errorMessage(error)).toBe('Uno\nDos');
    });

    it('message_WhenApiSendsOnlyMessage_ShouldShowIt', () => {
        expect(errorMessage(response(409, { Message: 'La cuenta tiene notas' }))).toBe(
            'La cuenta tiene notas',
        );
    });

    it('message_WhenRecordIsMissing_ShouldNotShowTheIdOfTheApiMessage', () => {
        expect(errorMessage(response(404, { Message: 'Cuenta 123-abc not found' }))).not.toContain(
            '123-abc',
        );
    });

    it('message_WhenServerIsDownOrBodyIsUnknown_ShouldStillSaySomething', () => {
        expect(errorMessage(response(0, null))).toContain('no responde');
        expect(errorMessage(response(400, 'text'))).not.toBe('');
    });
});

describe('format', () => {
    it('money_WhenFormatted_ShouldUseColombianSeparatorsAndTwoDecimals', () => {
        expect(formatMoney(1500000.5, Currency.COP)).toContain('1.500.000,50');
        expect(formatMoney(-10, Currency.USD)).toContain('10,00');
    });

    it('dates_WhenConverted_ShouldKeepTheLocalDay', () => {
        expect(formatDate('2026-12-01')).toBe('01/12/2026');
        expect(todayIso(new Date(2026, 0, 5, 23, 59))).toBe('2026-01-05');
    });

    it('texts_WhenOptionalPartsAreMissing_ShouldSkipThem', () => {
        expect(fullName(PERSON)).toBe('Ana Pérez');
        expect(optionalText('  ')).toBeNull();
        expect(optionalText(' nota ')).toBe('nota');
    });
});

describe('validators', () => {
    it('twoDecimals_WhenAmountHasMore_ShouldReject', () => {
        expect(twoDecimals(new FormControl(19.99))).toBeNull();
        expect(twoDecimals(new FormControl(1234567.1))).toBeNull();
        expect(twoDecimals(new FormControl(0.005))).toEqual({ decimals: true });
    });

    it('requiredText_WhenBlank_ShouldReject', () => {
        expect(requiredText(new FormControl('  '))).toEqual({ required: true });
        expect(requiredText(new FormControl('a'))).toBeNull();
    });
});
