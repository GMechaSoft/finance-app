import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AccountType, PrepaymentEffect, PrepaymentOptions, Purchase } from '../../core/models';
import { choose, submit, textsOf, typeInto } from '../../testing/dom';
import { PURCHASE, testAccount } from '../../testing/data';
import { PrepaymentForm } from './prepayment-form';

const URL = '/api/Account/id-account-1/prepayment';
const VISA = testAccount({ name: 'Visa', type: AccountType.Credit, balance: -800 });
const SAVINGS = testAccount({ id: 'id-account-2', name: 'Ahorros', balance: 1000 });
const OPTIONS: PrepaymentOptions = {
    available: 800,
    current: {
        instalmentsLeft: 2,
        nextInstalment: 400,
        remainingInterest: 24,
        lastDate: '2027-02-15',
    },
    reduceTerm: {
        instalmentsLeft: 1,
        nextInstalment: 400,
        remainingInterest: 12,
        lastDate: '2027-01-15',
    },
    reduceInstalment: {
        instalmentsLeft: 2,
        nextInstalment: 200,
        remainingInterest: 16,
        lastDate: '2027-02-15',
    },
};

describe('PrepaymentForm', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting()],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    async function open(purchase: Purchase | null): Promise<ComponentFixture<PrepaymentForm>> {
        const fixture = TestBed.createComponent(PrepaymentForm);
        fixture.componentRef.setInput('debt', VISA);
        fixture.componentRef.setInput('accounts', [VISA, SAVINGS]);
        fixture.componentRef.setInput('purchase', purchase);
        await fixture.whenStable();
        return fixture;
    }

    async function preview(fixture: ComponentFixture<PrepaymentForm>): Promise<void> {
        typeInto(fixture, 'date', '2026-12-20');
        await submit(fixture);
        http.expectOne((request) => request.url === `${URL}/preview`).flush(OPTIONS);
        await fixture.whenStable();
    }

    it('form_WhenItPaysAPurchase_ShouldProposeWhatIsLeftAndCompareBeforeSaving', async () => {
        const fixture = await open(PURCHASE);
        expect(fixture.nativeElement.querySelector('[formControlName=amount]').value).toBe('800');

        await preview(fixture);

        const text = fixture.nativeElement.textContent;
        expect(text).toContain('Sin abonar');
        expect(text).toContain('Menos cuotas');
        expect(text).toContain('Guardar abono');
    });

    it('form_WhenTheValueChanges_ShouldAskForTheComparisonAgain', async () => {
        const fixture = await open(PURCHASE);
        await preview(fixture);

        typeInto(fixture, 'amount', '500');
        await fixture.whenStable();

        expect(fixture.nativeElement.textContent).toContain('Ver opciones');
        expect(fixture.nativeElement.querySelector('table')).toBeNull();
    });

    it('save_WhenAnOptionAndASourceAreChosen_ShouldSendThem', async () => {
        const fixture = await open(PURCHASE);
        await preview(fixture);
        choose(fixture, 'sourceAccountId', textsOf(fixture, 'sourceAccountId')[1]);
        fixture.nativeElement.querySelectorAll('input[type=radio]')[1].click();

        await submit(fixture);

        const call = http.expectOne({ method: 'POST', url: URL });
        expect(call.request.body).toEqual({
            purchaseId: PURCHASE.id,
            amount: 800,
            date: '2026-12-20',
            effect: PrepaymentEffect.ReduceInstalment,
            sourceAccountId: SAVINGS.id,
        });
        call.flush({});
    });
});
