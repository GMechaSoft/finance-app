import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountType, ScheduledMovement, ScheduledMovementKind } from '../../core/models';
import { CATEGORIES, CONCEPTS, testAccount, testPlan } from '../../testing/data';
import { choose, press, submit, typeInto } from '../../testing/dom';
import { describeScheduled } from '../../core/scheduled';
import { ScheduledForm } from './scheduled-form';
import { ScheduledPage } from './scheduled-page';

const URL = '/api/ScheduledMovement';
const SAVINGS = testAccount();
const VISA = testAccount({ id: 'id-visa', name: 'Visa', type: AccountType.Credit });
const CLASSIFICATION = { categories: CATEGORIES, concepts: CONCEPTS };

describe('scheduled movements', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
        vi.spyOn(window, 'confirm').mockReturnValue(true);
    });

    afterEach(() => {
        http.verify();
        vi.restoreAllMocks();
    });

    const text = (fixture: ComponentFixture<unknown>): string =>
        (fixture.nativeElement as HTMLElement).textContent ?? '';
    const buttons = (fixture: ComponentFixture<unknown>): string[] =>
        [...(fixture.nativeElement as HTMLElement).querySelectorAll('button')].map((b) =>
            b.textContent!.trim(),
        );

    /** The plans of December 2026, the month the page is opened on. */
    function respondMonth(plans: ScheduledMovement[]): void {
        http.expectOne(
            (r) => r.url === URL && r.method === 'GET' && r.params.get('month') === '2026-12',
        ).flush(plans);
    }

    describe('ScheduledPage', () => {
        async function open(plans: ScheduledMovement[]): Promise<ComponentFixture<ScheduledPage>> {
            const fixture = TestBed.createComponent(ScheduledPage);
            fixture.componentRef.setInput('mes', '2026-12');
            fixture.detectChanges();
            http.expectOne('/api/Account').flush([SAVINGS, VISA]);
            http.expectOne('/api/Category').flush(CATEGORIES);
            http.expectOne('/api/Concept').flush(CONCEPTS);
            respondMonth(plans);
            await fixture.whenStable();
            return fixture;
        }

        it('list_WhenThereArePendingAndDonePlans_ShouldShowBothWithoutIds', async () => {
            const done = testPlan({
                id: 'id-plan-2',
                kind: ScheduledMovementKind.Transfer,
                accountId: SAVINGS.id,
                destinationAccountId: VISA.id,
                isEstimate: false,
                isDone: true,
                noteId: 'id-note-9',
                doneDate: '2026-12-11',
                comment: null,
            });
            const fixture = await open([testPlan(), done]);

            const rows = [...(fixture.nativeElement as HTMLElement).querySelectorAll('tbody tr')];
            expect(rows[0].textContent).toContain('Cuenta por elegir');
            expect(rows[0].textContent).toContain('Servicios · Internet');
            expect(rows[0].textContent).toContain('Estimado');
            expect(rows[0].textContent).toContain('120,00');
            expect(rows[1].textContent).toContain('Desde Ahorros nómina hacia Visa');
            expect(rows[1].textContent).toContain('Efectuado el 11/12/2026');
            // Seen from the month, a transfer neither enters nor leaves.
            const amount = rows[1].querySelector('.amount')!.textContent!.trim();
            expect(amount).toMatch(/^\$\s120,00$/);
            // Only the pending one can be marked done or changed.
            expect(buttons(fixture).filter((b) => b === 'Efectuar')).toHaveLength(1);
            expect(buttons(fixture).filter((b) => b === 'Cambiar')).toHaveLength(1);
            expect(text(fixture)).toContain('diciembre de 2026');
            expect(text(fixture)).not.toContain('id-');
        });

        it('create_WhenNoAccountIsChosen_ShouldPostThePlanWithoutAccountsAndReadTheMonth', async () => {
            const fixture = await open([]);

            await press(fixture, 'Programar movimiento');
            typeInto(fixture, 'amount', '80');
            typeInto(fixture, 'date', '2026-12-15');
            typeInto(fixture, 'comment', 'Gas');
            await submit(fixture);
            const call = http.expectOne((r) => r.url === URL && r.method === 'POST');
            call.flush(testPlan());
            respondMonth([testPlan()]);
            await fixture.whenStable();

            expect(call.request.body).toEqual({
                kind: ScheduledMovementKind.Expense,
                amount: 80,
                date: '2026-12-15',
                isEstimate: false,
                isPreviousMonth: false,
                accountId: null,
                destinationAccountId: null,
                categoryId: null,
                conceptId: null,
                comment: 'Gas',
            });
            expect(text(fixture)).not.toContain('Guardar programado');
        });

        it('done_WhenThePlanHasNoAccount_ShouldAskForItAndPostTheRealValues', async () => {
            const fixture = await open([testPlan()]);

            await press(fixture, 'Efectuar');
            await submit(fixture);
            http.expectNone(`${URL}/id-plan-1/done`);
            expect(text(fixture)).toContain('Es obligatorio.');

            choose(fixture, 'accountId', 'Ahorros nómina · Ahorros o corriente');
            typeInto(fixture, 'amount', '118.4');
            typeInto(fixture, 'date', '2026-12-12');
            await submit(fixture);
            const call = http.expectOne(`${URL}/id-plan-1/done`);
            call.flush(testPlan({ isDone: true, noteId: 'id-note-1', doneDate: '2026-12-12' }));
            respondMonth([]);
            await fixture.whenStable();

            expect(call.request.method).toBe('POST');
            expect(call.request.body).toEqual({
                amount: 118.4,
                date: '2026-12-12',
                accountId: SAVINGS.id,
                destinationAccountId: null,
            });
        });

        it('done_WhenTheApiRejectsIt_ShouldShowItsMessage', async () => {
            const fixture = await open([testPlan({ accountId: SAVINGS.id })]);

            await press(fixture, 'Efectuar');
            await submit(fixture);
            http.expectOne(`${URL}/id-plan-1/done`).flush(
                { Message: 'x', Validations: ['El saldo no puede quedar negativo.'] },
                { status: 400, statusText: 'Bad Request' },
            );
            await fixture.whenStable();

            expect(text(fixture)).toContain('El saldo no puede quedar negativo.');
        });

        it('delete_WhenThePlanIsDone_ShouldSayTheMovementStays', async () => {
            const fixture = await open([
                testPlan({ isDone: true, noteId: 'id-note-1', doneDate: '2026-12-12' }),
            ]);

            await press(fixture, 'Eliminar');
            http.expectOne((r) => r.url === `${URL}/id-plan-1` && r.method === 'DELETE').flush(
                null,
            );
            respondMonth([]);
            await fixture.whenStable();

            expect(window.confirm).toHaveBeenCalledWith(expect.stringContaining('se conserva'));
            expect(text(fixture)).toContain('No hay movimientos programados en este mes.');
        });
    });

    describe('ScheduledForm', () => {
        function create(fromAccount: typeof SAVINGS | null): ComponentFixture<ScheduledForm> {
            const fixture = TestBed.createComponent(ScheduledForm);
            fixture.componentRef.setInput('accounts', [SAVINGS, VISA]);
            fixture.componentRef.setInput('classification', CLASSIFICATION);
            fixture.componentRef.setInput('fromAccount', fromAccount);
            fixture.detectChanges();
            return fixture;
        }

        it('new_WhenMadeFromACard_ShouldBeATransferToTheCardWithNoOriginYet', async () => {
            const fixture = create(VISA);

            typeInto(fixture, 'amount', '300');
            await submit(fixture);
            const call = http.expectOne(URL);

            expect(call.request.body).toMatchObject({
                kind: ScheduledMovementKind.Transfer,
                accountId: null,
                destinationAccountId: VISA.id,
            });
            call.flush(testPlan());
        });

        it('new_WhenMadeFromASavingsAccount_ShouldChooseItAsTheAccount', async () => {
            const fixture = create(SAVINGS);

            choose(fixture, 'kind', 'Ingreso');
            typeInto(fixture, 'amount', '2000');
            await submit(fixture);
            const call = http.expectOne(URL);

            expect(call.request.body).toMatchObject({
                kind: ScheduledMovementKind.Income,
                accountId: SAVINGS.id,
                destinationAccountId: null,
            });
            call.flush(testPlan());
        });

        const field = (fixture: ComponentFixture<unknown>, name: string): HTMLSelectElement =>
            (fixture.nativeElement as HTMLElement).querySelector(`[formcontrolname="${name}"]`)!;

        it.each(['Ingreso', 'Egreso'])(
            'new_WhenMadeFromASavingsAccountAs%s_ShouldLockTheAccount',
            async (kind) => {
                const fixture = create(SAVINGS);

                choose(fixture, 'kind', kind);
                await fixture.whenStable();

                expect(field(fixture, 'accountId').disabled).toBe(true);
            },
        );

        it('new_WhenMadeFromACard_ShouldKeepTheCardLockedThroughEveryKind', async () => {
            const fixture = create(VISA);
            expect(field(fixture, 'destinationAccountId').disabled).toBe(true);
            expect(field(fixture, 'accountId').disabled).toBe(false);

            choose(fixture, 'kind', 'Egreso');
            await fixture.whenStable();
            expect(field(fixture, 'accountId').disabled).toBe(true);

            choose(fixture, 'kind', 'Transferencia');
            typeInto(fixture, 'amount', '300');
            await submit(fixture);
            const call = http.expectOne(URL);

            expect(call.request.body).toMatchObject({
                accountId: null,
                destinationAccountId: VISA.id,
            });
            call.flush(testPlan());
        });

        it('new_WhenNotMadeFromAnAccount_ShouldLetTheUserChooseIt', () => {
            const fixture = create(null);

            expect(field(fixture, 'accountId').disabled).toBe(false);
        });
    });

    describe('describeScheduled', () => {
        const transfer = testPlan({
            kind: ScheduledMovementKind.Transfer,
            accountId: null,
            destinationAccountId: VISA.id,
        });
        const describe = (plan: ScheduledMovement, viewpoint: string | null) =>
            describeScheduled([plan], [SAVINGS, VISA], CATEGORIES, CONCEPTS, viewpoint)[0];

        it.each([
            [VISA.id, '+', false],
            [SAVINGS.id, '', false],
            [null, '', false],
        ])('money_WhenATransferIsSeenFrom%s_ShouldTakeItsSign', (viewpoint, sign, out) => {
            const row = describe(transfer, viewpoint);

            expect(row.money.startsWith(sign + '$')).toBe(true);
            expect(row.out).toBe(out);
        });

        it('accounts_WhenADonePlanHadNoAccount_ShouldNotAskToChooseIt', () => {
            const done = { ...transfer, isDone: true, noteId: 'id-note-1', doneDate: '2026-12-12' };

            expect(describe(transfer, null).accounts).toBe('Desde cuenta por elegir hacia Visa');
            expect(describe(done, null).accounts).toBe('Desde sin cuenta planeada hacia Visa');
        });
    });
});
