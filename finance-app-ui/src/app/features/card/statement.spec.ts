import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { StatementStatus, Statement, AccountType, ScheduledMovementKind } from '../../core/models';
import { testAccount, testPlan, STATEMENT } from '../../testing/data';
import { submit, press, textsOf } from '../../testing/dom';
import { StatementPage } from './statement-page';

const URL = '/api/Account/id-visa/statement';
const VISA = testAccount({ id: 'id-visa', name: 'Visa', type: AccountType.Credit });
const SAVINGS = testAccount({ balance: 5000 });
const LOAN = testAccount({ id: 'id-loan', name: 'Moto', type: AccountType.Debt });

describe('StatementPage', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    async function open(changes: Partial<Statement> = {}): Promise<ComponentFixture<unknown>> {
        const fixture = TestBed.createComponent(StatementPage);
        fixture.componentRef.setInput('slug', 'visa');
        fixture.detectChanges();
        http.expectOne('/api/Account').flush([VISA, SAVINGS, LOAN]);
        http.expectOne(URL).flush({ ...STATEMENT, ...changes });
        await fixture.whenStable();
        return fixture;
    }

    const notice = (fixture: ComponentFixture<unknown>): HTMLElement =>
        (fixture.nativeElement as HTMLElement).querySelector('[role=status]')!;
    const buttons = (fixture: ComponentFixture<unknown>): string[] =>
        [...(fixture.nativeElement as HTMLElement).querySelectorAll('button')].map((b) =>
            b.textContent!.trim(),
        );

    it('statement_WhenItIsPending_ShouldShowItsInstalmentsTotalAndDueDate', async () => {
        const fixture = await open();

        const table = (fixture.nativeElement as HTMLElement).querySelector('table')!.textContent;
        for (const text of ['Nevera', 'Nueva', '1 de 3', '400,00', '8,00', '408,00', '800,00'])
            expect(table).toContain(text);
        expect(notice(fixture).textContent).toContain('a más tardar el 05/01/2027');
        expect((fixture.nativeElement as HTMLElement).textContent).not.toContain('id-');
    });

    it.each([
        [{ paid: 100, pending: 308 }, 'Lo pagado es menor que el total', false],
        [{ status: StatementStatus.Overdue }, 'Venció el 05/01/2027', true],
        [{ status: StatementStatus.Paid, pending: 0 }, 'No queda nada por pagar', false],
        [{ status: StatementStatus.Open }, 'todavía no ha cerrado', false],
    ])('statement_WhenItIs%j_ShouldWarn', async (changes, text, alert) => {
        const fixture = await open(changes);

        expect(notice(fixture).textContent).toContain(text);
        expect(notice(fixture).classList.contains('notice-error')).toBe(alert);
    });

    it.each([StatementStatus.Open, StatementStatus.Paid])(
        'pay_WhenStateIs%i_ShouldNotBeOffered',
        async (status) => {
            const fixture = await open({ status, pending: 0, registeredInterest: 8 });

            expect(buttons(fixture)).toEqual(['← Corte anterior', 'Corte siguiente →']);
        },
    );

    it('pay_WhenSaved_ShouldTransferWhatIsLeftToTheCardAndReadTheStatementAgain', async () => {
        const fixture = await open();

        await press(fixture, 'Pagar');
        // Neither the card itself nor a loan can pay it.
        expect(textsOf(fixture, 'sourceAccountId')).toHaveLength(2);
        await submit(fixture);
        const call = http.expectOne('/api/Transfer');
        call.flush({});
        http.expectOne('/api/Account').flush([VISA, SAVINGS]);
        http.expectOne(`${URL}?date=2026-12-15`).flush({
            ...STATEMENT,
            status: StatementStatus.Paid,
            paid: 408,
            pending: 0,
        });
        await fixture.whenStable();

        expect(call.request.body).toMatchObject({
            sourceAccountId: SAVINGS.id,
            destinationAccountId: VISA.id,
            amount: 408,
            comment: 'Pago del extracto del 15/12/2026',
        });
        expect(notice(fixture).textContent).toContain('No queda nada por pagar');
    });

    it('interest_WhenRegistered_ShouldStopOfferingIt', async () => {
        const fixture = await open();

        await press(fixture, 'Registrar intereses');
        http.expectOne({ method: 'POST', url: `${URL}/interest?date=2026-12-15` }).flush({
            ...STATEMENT,
            registeredInterest: 8,
        });
        await fixture.whenStable();

        expect(buttons(fixture)).not.toContain('Registrar intereses');
    });

    it('interest_WhenTheRegisteredOneDiffers_ShouldShowItAndOfferTheComputedOne', async () => {
        const fixture = await open({ registeredInterest: 7, total: 407, pending: 407 });

        const page = fixture.nativeElement as HTMLElement;
        const footer = page.querySelector('tfoot')!.textContent;
        expect(footer).toContain('7,00');
        expect(footer).toContain('407,00');
        expect(page.textContent).toContain('La app');
        expect(page.textContent).not.toContain('todavía no incluye los intereses');
        expect(buttons(fixture)).toContain('Usar los intereses calculados');
        expect(buttons(fixture)).not.toContain('Registrar intereses');
    });

    it('nextClosingDate_WhenPressed_ShouldReadThatStatement', async () => {
        const fixture = await open();

        await press(fixture, 'Corte siguiente →');
        http.expectOne(`${URL}?date=2027-01-15`).flush({ ...STATEMENT, closingDate: '2027-01-15' });
        await fixture.whenStable();

        expect((fixture.nativeElement as HTMLElement).querySelector('h2')!.textContent).toContain(
            '15/01/2027',
        );
    });

    it('schedulePayment_WhenPressed_ShouldPostItAndLinkToTheMonth', async () => {
        const fixture = await open();

        await press(fixture, 'Programar pago');
        const call = http.expectOne((r) => r.url === `${URL}/payment`);
        call.flush(testPlan({ kind: ScheduledMovementKind.Transfer, date: '2027-01-05' }));
        await fixture.whenStable();

        expect(call.request.method).toBe('POST');
        expect(call.request.params.get('date')).toBe(STATEMENT.closingDate);
        expect(notice(fixture).textContent).toContain('Pago programado para el 05/01/2027');
        expect(notice(fixture).querySelector('a')!.getAttribute('href')).toBe(
            '/programados?mes=2027-01',
        );
    });
});
