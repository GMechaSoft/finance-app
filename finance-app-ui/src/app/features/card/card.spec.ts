import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Card, AccountType, RateType } from '../../core/models';
import { testAccount, CARD } from '../../testing/data';
import { choose, submit, typeInto, press } from '../../testing/dom';
import { CardPage } from './card-page';

const URL = '/api/Account/id-account-1/card';
const VISA = testAccount({ name: 'Visa', type: AccountType.Credit, balance: -300 });

describe('CardPage', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    async function open(card: Card | null): Promise<ComponentFixture<CardPage>> {
        const fixture = TestBed.createComponent(CardPage);
        fixture.componentRef.setInput('slug', 'visa');
        fixture.detectChanges();
        http.expectOne('/api/Account').flush([VISA]);
        http.expectOne(URL).flush(card);
        await fixture.whenStable();
        return fixture;
    }

    it('page_WhenCardHasData_ShouldShowTheLimitAndBothFormsOfEachRate', async () => {
        const fixture = await open(CARD);

        const text = fixture.nativeElement.textContent;
        expect(fixture.nativeElement.querySelector('.balance').textContent).toContain('700,00');
        expect(text).toContain('26,8242 % EA · 2 % MV · 24 % NMV');
        expect(text).toContain('15/01/2027');
        expect(text).not.toContain('id-account');
    });

    it('page_WhenCardHasData_ShouldPointToTheMovementsInsteadOfListingPurchases', async () => {
        const fixture = await open(CARD);

        expect(fixture.nativeElement.textContent).not.toContain('Compras y avances');
        expect(fixture.nativeElement.querySelector('a[href="/cuentas/visa"]')).not.toBeNull();
    });

    it('save_WhenCardHasNoData_ShouldSendEachRateAsItWasTyped', async () => {
        const fixture = await open(null);
        const day = fixture.nativeElement.querySelector('[formControlName=closingDay]');
        expect(day.value).toBe('30');

        typeInto(fixture, 'closingDay', '15');
        typeInto(fixture, 'paymentDueDay', '5');
        typeInto(fixture, 'creditLimit', '1000');
        typeInto(fixture, 'purchaseRate', '2');
        choose(fixture, 'purchaseRateType', 'Mensual vencida (MV)');
        typeInto(fixture, 'advanceRate', '30');
        await submit(fixture);
        const call = http.expectOne({ method: 'PUT', url: URL });
        call.flush(CARD);
        await fixture.whenStable();

        expect(call.request.body).toEqual({
            closingDay: 15,
            paymentDueDay: 5,
            creditLimit: 1000,
            purchaseRate: { value: 2, type: RateType.Monthly },
            advanceRate: { value: 30, type: RateType.EffectiveAnnual },
        });
        expect(fixture.nativeElement.querySelector('form')).toBeNull();
    });

    it('edit_WhenADayIsOutOfRange_ShouldNotCallTheApi', async () => {
        const fixture = await open(CARD);

        await press(fixture, 'Editar datos');
        typeInto(fixture, 'closingDay', '32');
        await submit(fixture);

        expect(fixture.nativeElement.textContent).toContain('Debe ser como máximo 31.');
    });

    it('page_WhenAccountIsNotACard_ShouldSaySo', async () => {
        const fixture = TestBed.createComponent(CardPage);
        fixture.componentRef.setInput('slug', 'ahorros-nomina');
        fixture.detectChanges();
        http.expectOne('/api/Account').flush([testAccount()]);
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'No existe esa tarjeta',
        );
    });
});
