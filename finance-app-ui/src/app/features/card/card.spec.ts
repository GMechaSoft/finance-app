import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Purchase, Card, AccountType, RateType } from '../../core/models';
import { PURCHASE, testAccount, CARD } from '../../testing/data';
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

    /** The purchases, read when there is card data and after every change. */
    async function respondPurchases(
        fixture: ComponentFixture<CardPage>,
        purchases: Purchase[],
    ): Promise<void> {
        http.expectOne('/api/Account/id-account-1/purchases').flush(purchases);
        http.expectOne('/api/Category').flush([]);
        http.expectOne('/api/Concept').flush([]);
        await fixture.whenStable();
    }

    async function open(
        card: Card | null,
        purchases: Purchase[] = [],
    ): Promise<ComponentFixture<CardPage>> {
        const fixture = TestBed.createComponent(CardPage);
        fixture.componentRef.setInput('slug', 'visa');
        fixture.detectChanges();
        http.expectOne('/api/Account').flush([VISA]);
        http.expectOne(URL).flush(card);
        await fixture.whenStable();
        if (card !== null) await respondPurchases(fixture, purchases);
        return fixture;
    }

    it('page_WhenCardHasData_ShouldShowTheLimitAndBothFormsOfEachRate', async () => {
        const fixture = await open(CARD);

        const text = fixture.nativeElement.textContent;
        expect(fixture.nativeElement.querySelector('.balance').textContent).toContain('700,00');
        expect(text).toContain('26,8242 % EA · 2 % MV');
        expect(text).toContain('15/01/2027');
        expect(text).not.toContain('id-account');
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
        await respondPurchases(fixture, []);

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

    it('purchases_WhenThereAreSome_ShouldShowWhatIsBilledAndTheInstalmentsOnDemand', async () => {
        const fixture = await open(CARD, [PURCHASE]);
        const tables = () => fixture.nativeElement.querySelectorAll('table');

        const row = tables()[0].querySelector('tbody').textContent;
        expect(row).toContain('Nevera');
        expect(row).toContain('1 de 3');
        expect(row).toContain('800,00');
        expect(row).toContain('32,00');
        expect(tables()).toHaveLength(1);

        await press(fixture, 'Cuotas');
        expect(tables()[1].querySelectorAll('tbody tr')).toHaveLength(3);
        expect(tables()[1].textContent).toContain('416,00');
        expect(fixture.nativeElement.textContent).not.toContain('id-');
    });

    it('purchase_WhenItIsAnAdvance_ShouldTakeTheRateOfAdvancesAndRefreshTheLimit', async () => {
        const fixture = await open(CARD);

        await press(fixture, 'Nueva compra');
        const rate = fixture.nativeElement.querySelector('[formControlName=monthlyRate]');
        expect(rate.value).toBe('2');
        fixture.nativeElement.querySelector('[formControlName=isAdvance]').click();
        await fixture.whenStable();
        expect(rate.value).toBe('2.210445');
        typeInto(fixture, 'description', 'Cajero');
        typeInto(fixture, 'date', '2026-12-05');
        typeInto(fixture, 'amount', '100');
        await submit(fixture);
        const call = http.expectOne('/api/Purchase');
        call.flush(PURCHASE);
        await respondPurchases(fixture, [PURCHASE]);
        http.expectOne(URL).flush({ ...CARD, availableCredit: 600 });
        await fixture.whenStable();

        expect(call.request.body).toEqual({
            accountId: 'id-account-1',
            date: '2026-12-05',
            description: 'Cajero',
            amount: 100,
            instalmentCount: 1,
            isAdvance: true,
            monthlyRate: 2.210445,
            filingNumber: null,
            categoryId: null,
            conceptId: null,
        });
        expect(fixture.nativeElement.querySelector('.balance').textContent).toContain('600,00');
    });

    it('purchase_WhenCorrected_ShouldKeepItsOwnRate', async () => {
        const fixture = await open(CARD, [{ ...PURCHASE, monthlyRate: 1.5 }]);

        await press(fixture, 'Corregir');
        typeInto(fixture, 'instalmentCount', '6');
        await submit(fixture);

        const { body, method } = http.expectOne('/api/Purchase/id-purchase-1').request;
        expect(method).toBe('PUT');
        expect(body.monthlyRate).toBe(1.5);
        expect(body.instalmentCount).toBe(6);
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
