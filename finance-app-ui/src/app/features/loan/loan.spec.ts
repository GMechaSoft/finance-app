import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import {
    AccountType,
    AmortizationMethod,
    DayCountBasis,
    Loan,
    LoanSchedule,
    LoanType,
    RateIndex,
    RateType,
} from '../../core/models';
import { testAccount } from '../../testing/data';
import { choose, press, submit, typeInto } from '../../testing/dom';
import { LoanPage } from './loan-page';

const URL = '/api/Account/id-account-1/loan';
const MORTGAGE = testAccount({ name: 'Hipoteca', type: AccountType.Debt, balance: -925_440 });

/** 1 000 000 in 12 instalments at 2 % a month, rounded to the peso. */
const LOAN: Loan = {
    type: LoanType.Personal,
    principal: 1_000_000,
    disbursementDate: '2026-01-15',
    firstPaymentDate: '2026-02-15',
    paymentDay: 15,
    instalmentCount: 12,
    method: AmortizationMethod.FixedInstalment,
    rate: { effectiveAnnual: 26.824179, monthly: 2, nominalAnnual: 24 },
    isVariableRate: false,
    rateIndex: null,
    spread: null,
    dayCountBasis: DayCountBasis.Thirty360,
    roundingDecimals: 0,
    regularPayment: 94_560,
    owedBalance: 925_440,
};

const SCHEDULE: LoanSchedule = {
    regularPayment: 94_560,
    finalAdjustment: -5,
    totalInterest: 134_715,
    totalPaid: 1_134_715,
    totalPrepaid: 0,
    instalments: [
        {
            number: 1,
            dueDate: '2026-02-15',
            days: 30,
            openingBalance: 1_000_000,
            payment: 94_560,
            interest: 20_000,
            principal: 74_560,
            closingBalance: 925_440,
            prepaid: 0,
        },
    ],
};

describe('LoanPage', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    async function open(
        loan: Loan | null,
        schedule: LoanSchedule = SCHEDULE,
    ): Promise<ComponentFixture<LoanPage>> {
        const fixture = TestBed.createComponent(LoanPage);
        fixture.componentRef.setInput('slug', 'hipoteca');
        fixture.detectChanges();
        http.expectOne('/api/Account').flush([MORTGAGE]);
        http.expectOne(URL).flush(loan);
        if (loan !== null) http.expectOne(`${URL}/schedule`).flush(schedule);
        await fixture.whenStable();
        return fixture;
    }

    it('page_WhenLoanHasConditions_ShouldShowThePaymentAndTheSchedule', async () => {
        const fixture = await open(LOAN);

        const text = fixture.nativeElement.textContent;
        expect(fixture.nativeElement.querySelector('.balance').textContent).toContain('94.560,00');
        expect(text).toContain('26,8242 % EA · 2 % MV · 24 % NMV (fija)');
        expect(text).toContain('Tabla de amortización');
        expect(fixture.nativeElement.querySelectorAll('tbody tr').length).toBe(1);
        expect(text).toContain('74.560,00');
        // The last payment is 5 pesos below the others: the page says why.
        expect(text).toContain('La última cuota difiere');
        expect(text).toContain('es el redondeo');
        expect(text).not.toContain('id-account');
    });

    it('page_WhenThereArePrepayments_ShouldBlameTheFinalDifferenceOnThem', async () => {
        const fixture = await open(LOAN, { ...SCHEDULE, totalPrepaid: 100_000 });

        const text = fixture.nativeElement.textContent;
        expect(text).toContain('se debe a los abonos extraordinarios a capital');
        expect(text).not.toContain('es el redondeo');
    });

    it('save_WhenLoanHasNoConditions_ShouldSendThemAndShowTheSchedule', async () => {
        const fixture = await open(null);

        typeInto(fixture, 'principal', '1000000');
        typeInto(fixture, 'disbursementDate', '2026-01-15');
        typeInto(fixture, 'firstPaymentDate', '2026-02-15');
        fixture.nativeElement
            .querySelector('[formControlName=firstPaymentDate]')
            .dispatchEvent(new Event('change'));
        typeInto(fixture, 'instalmentCount', '12');
        typeInto(fixture, 'rate', '24');
        choose(fixture, 'rateType', 'Nominal anual mes vencido (NMV)');
        await submit(fixture);
        const call = http.expectOne({ method: 'PUT', url: URL });
        call.flush(LOAN);
        http.expectOne(URL).flush(LOAN);
        http.expectOne(`${URL}/schedule`).flush(SCHEDULE);
        await fixture.whenStable();

        expect(call.request.body).toEqual({
            type: LoanType.Personal,
            principal: 1_000_000,
            disbursementDate: '2026-01-15',
            firstPaymentDate: '2026-02-15',
            // Taken from the date of the first instalment.
            paymentDay: 15,
            instalmentCount: 12,
            method: AmortizationMethod.FixedInstalment,
            rate: { value: 24, type: RateType.NominalAnnual },
            isVariableRate: false,
            rateIndex: null,
            spread: null,
            dayCountBasis: DayCountBasis.Thirty360,
            // The account is in pesos.
            roundingDecimals: 0,
        });
        expect(fixture.nativeElement.querySelector('form')).toBeNull();
        expect(fixture.nativeElement.textContent).toContain('Tabla de amortización');
    });

    it('save_WhenRateIsVariable_ShouldSendItsIndexAndSpread', async () => {
        const fixture = await open(LOAN);

        await press(fixture, 'Editar condiciones');
        const variable = fixture.nativeElement.querySelector('[formControlName=isVariableRate]');
        variable.click();
        await fixture.whenStable();
        choose(fixture, 'rateIndex', 'IPC');
        typeInto(fixture, 'spread', '6.5');
        await submit(fixture);
        const { body } = http.expectOne({ method: 'PUT', url: URL }).request;

        expect(body).toEqual(
            expect.objectContaining({
                isVariableRate: true,
                rateIndex: RateIndex.Cpi,
                spread: 6.5,
                rate: { value: 26.824179, type: RateType.EffectiveAnnual },
            }),
        );
    });

    it('page_WhenAccountIsNotALoan_ShouldSaySo', async () => {
        const fixture = TestBed.createComponent(LoanPage);
        fixture.componentRef.setInput('slug', 'ahorros-nomina');
        fixture.detectChanges();
        http.expectOne('/api/Account').flush([testAccount()]);
        await fixture.whenStable();

        expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
            'No existe ese préstamo',
        );
    });
});
