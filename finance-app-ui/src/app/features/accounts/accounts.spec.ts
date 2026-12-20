import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { Account, Currency, Note, AccountType, NoteType, RateType } from '../../core/models';
import {
    BANK,
    CATEGORIES,
    CONCEPTS,
    testAccount,
    testNote,
    PERSON,
    CARD,
    PURCHASE,
} from '../../testing/data';
import { choose, submit, typeInto, press, textsOf } from '../../testing/dom';
import { AccountDetail } from './account-detail';
import { AccountForm } from './account-form';
import { AccountList } from './account-list';

describe('account screens', () => {
    let http: HttpTestingController;

    beforeEach(() => {
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
        });
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    const respond = (url: string, body: unknown) => http.expectOne(url).flush(body as object);

    function create<T>(component: Type<T>, slug?: string): ComponentFixture<T> {
        const fixture = TestBed.createComponent(component);
        if (slug !== undefined) fixture.componentRef.setInput('slug', slug);
        fixture.detectChanges();
        return fixture;
    }

    /** No id may reach what the user sees: neither the text nor the address of a link. */
    function expectNoIds(fixture: ComponentFixture<unknown>): void {
        const element = fixture.nativeElement as HTMLElement;
        const links = [...element.querySelectorAll('a')].map((a) => a.getAttribute('href'));
        const visible = [element.textContent, ...links].join(' ');
        expect(visible).not.toMatch(/id-(person|account|note|institution|category|concept)-/);
    }

    describe('AccountList', () => {
        it('list_WhenThereAreAccounts_ShouldShowBalanceInstitutionAndLinkByName', async () => {
            const fixture = create(AccountList);
            respond('/api/Account', [testAccount({ balance: -1250.5 })]);
            respond('/api/Person', [PERSON]);
            respond('/api/FinancialInstitution', [BANK]);
            await fixture.whenStable();

            const text = fixture.nativeElement.textContent;
            expect(text).toContain('Ana Pérez');
            expect(text).toContain('Bancolombia · Ahorros o corriente');
            expect(text).toContain('1.250,50');
            expect(fixture.nativeElement.querySelector('a.row').getAttribute('href')).toBe(
                '/cuentas/ahorros-nomina',
            );
            expectNoIds(fixture);
        });

        it('list_WhenThereAreNoHolders_ShouldSendToCreateOne', async () => {
            const fixture = create(AccountList);
            respond('/api/Account', []);
            respond('/api/Person', []);
            respond('/api/FinancialInstitution', [BANK]);
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('a[href="/titulares"]')).not.toBeNull();
            expect(fixture.nativeElement.querySelector('a[href="/nueva-cuenta"]')).toBeNull();
        });
    });

    describe('AccountDetail', () => {
        async function open(account: Account, notes: Note[], others: Account[] = []) {
            const fixture = create(AccountDetail, 'ahorros-nomina');
            respond('/api/Account', [account, ...others]);
            respond('/api/FinancialInstitution', [BANK]);
            respond('/api/Category', CATEGORIES);
            respond('/api/Concept', CONCEPTS);
            refresh(account, notes);
            await fixture.whenStable();
            return fixture;
        }

        function refresh(account: Account, notes: Note[]): void {
            respond(`/api/Account/${account.id}`, account);
            respond(`/api/Account/${account.id}/notes`, notes);
        }

        it('detail_WhenAccountHasMovements_ShouldKeepTheApiOrderAndHideIds', async () => {
            const fixture = await open(testAccount(), [
                testNote({
                    id: 'id-note-2',
                    date: '2026-12-05',
                    type: NoteType.Debit,
                    amount: 20,
                }),
                testNote(),
            ]);

            const rows = [...fixture.nativeElement.querySelectorAll('tbody tr')].map(
                (row) => (row as HTMLElement).textContent,
            );
            expect(rows[0]).toContain('05/12/2026');
            expect(rows[0]).toContain('−');
            expect(rows[1]).toContain('02/12/2026');
            expect(rows[1]).toContain('+');
            expect(fixture.nativeElement.textContent).toContain('Bancolombia');
            expectNoIds(fixture);
        });

        it('recalculate_WhenBalanceDrifted_ShouldShowTheNewBalanceAndTheOldOne', async () => {
            const fixture = await open(testAccount({ balance: 999 }), []);

            await press(fixture, 'Recalcular saldo');
            const call = http.expectOne('/api/Account/id-account-1/recalculate-balance');
            call.flush(testAccount({ balance: 150 }));
            refresh(testAccount({ balance: 150 }), []);
            await fixture.whenStable();

            expect(call.request.method).toBe('POST');
            expect(fixture.nativeElement.querySelector('.balance').textContent).toContain('150,00');
            expect(fixture.nativeElement.querySelector('[role=status]').textContent).toContain(
                '999,00',
            );
        });

        it('note_WhenRegistered_ShouldPostItAndReadTheBalanceAgain', async () => {
            const fixture = await open(testAccount(), []);

            await press(fixture, 'Nuevo movimiento');
            choose(fixture, 'type', 'Crédito (entra)');
            typeInto(fixture, 'amount', '25.5');
            typeInto(fixture, 'date', '2026-12-10');
            await submit(fixture);
            const call = http.expectOne('/api/Note');
            call.flush(testNote());
            refresh(testAccount({ balance: 175.5 }), [testNote({ amount: 25.5 })]);
            await fixture.whenStable();

            expect(call.request.body).toEqual({
                type: NoteType.Credit,
                amount: 25.5,
                date: '2026-12-10',
                comment: null,
                accountId: 'id-account-1',
                categoryId: null,
                conceptId: null,
            });
            expect(fixture.nativeElement.querySelector('.balance').textContent).toContain('175,50');
            expect(fixture.nativeElement.querySelector('form')).toBeNull();
        });

        it('note_WhenClassified_ShouldOfferActiveOptionsOfTheCategoryAndSendThem', async () => {
            const fixture = await open(testAccount(), []);

            await press(fixture, 'Nuevo movimiento');
            expect(textsOf(fixture, 'categoryId')).toEqual([
                'Sin clasificar',
                'Hogar',
                'Servicios',
            ]);
            expect(textsOf(fixture, 'conceptId')).toEqual(['Sin concepto']);
            choose(fixture, 'categoryId', 'Servicios');
            await fixture.whenStable();
            expect(textsOf(fixture, 'conceptId')).toEqual(['Sin concepto', 'Internet']);
            choose(fixture, 'conceptId', 'Internet');
            typeInto(fixture, 'amount', '10');
            await submit(fixture);

            const { body } = http.expectOne('/api/Note').request;
            expect(body.categoryId).toBe('id-category-3');
            expect(body.conceptId).toBe('id-concept-2');
        });

        it('note_WhenCategoryChanges_ShouldDropTheConcept', async () => {
            const fixture = await open(testAccount(), [
                testNote({ categoryId: 'id-category-3', conceptId: 'id-concept-2' }),
            ]);

            await press(fixture, 'Corregir');
            choose(fixture, 'categoryId', 'Hogar');
            await submit(fixture);

            const { body } = http.expectOne('/api/Note/id-note-1').request;
            expect(body.categoryId).toBe('id-category-2');
            expect(body.conceptId).toBeNull();
        });

        it('note_WhenItsCategoryIsInactive_ShouldShowItAndKeepItWhenCorrected', async () => {
            const fixture = await open(testAccount(), [testNote({ categoryId: 'id-category-1' })]);
            expect(fixture.nativeElement.querySelector('tbody').textContent).toContain('Estudios');

            await press(fixture, 'Corregir');
            expect(textsOf(fixture, 'categoryId')).toContain('Estudios');
            await submit(fixture);

            const { body } = http.expectOne('/api/Note/id-note-1').request;
            expect(body.categoryId).toBe('id-category-1');
            expectNoIds(fixture);
        });

        it('detail_WhenAccountIsACard_ShouldShowTheAvailableLimitAndLinkToItsDataAndStatements', async () => {
            const visa = testAccount({ type: AccountType.Credit, balance: -300 });
            const fixture = create(AccountDetail, 'ahorros-nomina');
            respond('/api/Account', [visa]);
            respond('/api/FinancialInstitution', [BANK]);
            respond('/api/Category', []);
            respond('/api/Concept', []);
            refresh(visa, []);
            respond('/api/Account/id-account-1/card', CARD);
            respond('/api/Account/id-account-1/purchases', []);
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('dl').textContent).toContain('700,00');
            const link = (path: string) =>
                fixture.nativeElement.querySelector(`a[href="/cuentas/ahorros-nomina/${path}"]`);
            expect(link('tarjeta').textContent.trim()).toBe('Cupo, fechas y tasas');
            expect(link('extracto').textContent.trim()).toBe('Extractos');
            expect(fixture.nativeElement.textContent).not.toContain('Faltan los datos');
        });

        it('detail_WhenTheCardHasNoData_ShouldSayWhatTheyAreForAndLeadToThem', async () => {
            const visa = testAccount({ type: AccountType.Credit, balance: -300 });
            const fixture = create(AccountDetail, 'ahorros-nomina');
            respond('/api/Account', [visa]);
            respond('/api/FinancialInstitution', [BANK]);
            respond('/api/Category', []);
            respond('/api/Concept', []);
            refresh(visa, []);
            respond('/api/Account/id-account-1/card', null);
            await fixture.whenStable();

            const notice = fixture.nativeElement.querySelector('[role=status]') as HTMLElement;
            expect(notice.textContent).toContain('Faltan los datos de esta tarjeta.');
            expect(notice.textContent).toContain('los extractos');
            const links = [...fixture.nativeElement.querySelectorAll('a')].map((a) =>
                a.getAttribute('href'),
            );
            expect(links.filter((href) => href === '/cuentas/ahorros-nomina/tarjeta')).toHaveLength(
                1,
            );
            expect(links).not.toContain('/cuentas/ahorros-nomina/extracto');
            expect(notice.querySelector('a')?.textContent?.trim()).toBe(
                'Completar datos de la tarjeta',
            );
        });

        const VISA = testAccount({
            id: 'id-account-2',
            name: 'Tarjeta Visa',
            type: AccountType.Credit,
            balance: -80,
        });

        it('transfer_WhenRegistered_ShouldOfferSameCurrencyAccountsAndPostIt', async () => {
            const dollars = testAccount({ id: 'id-account-3', currency: Currency.USD });
            const fixture = await open(testAccount(), [], [VISA, dollars]);

            await press(fixture, 'Transferir');
            expect(textsOf(fixture, 'destinationAccountId')).toEqual([
                'Elige una cuenta',
                'Tarjeta Visa · Bancolombia · Tarjeta de crédito',
            ]);
            await submit(fixture);
            http.expectNone('/api/Transfer');

            choose(
                fixture,
                'destinationAccountId',
                'Tarjeta Visa · Bancolombia · Tarjeta de crédito',
            );
            typeInto(fixture, 'amount', '40');
            typeInto(fixture, 'date', '2026-12-10');
            await submit(fixture);
            const call = http.expectOne({ method: 'POST', url: '/api/Transfer' });
            call.flush({});
            refresh(testAccount({ balance: 110 }), []);
            await fixture.whenStable();

            expect(call.request.body).toEqual({
                sourceAccountId: 'id-account-1',
                destinationAccountId: 'id-account-2',
                amount: 40,
                date: '2026-12-10',
                comment: null,
            });
            expect(fixture.nativeElement.querySelector('.balance').textContent).toContain('110,00');
            expect(fixture.nativeElement.querySelector('form')).toBeNull();
        });

        it('transfer_WhenListed_ShouldNameTheOtherAccountAndFixTheTypeWhenCorrected', async () => {
            const payment = testNote({
                type: NoteType.Debit,
                transferId: 'id-note-1',
                counterpartAccountId: VISA.id,
            });
            const fixture = await open(testAccount(), [payment], [VISA]);
            expect(fixture.nativeElement.querySelector('tbody').textContent).toContain(
                'Transferencia a Tarjeta Visa',
            );
            expectNoIds(fixture);

            await press(fixture, 'Corregir');
            const type = fixture.nativeElement.querySelector('select[formControlName=type]');
            expect(type.disabled).toBe(true);
            typeInto(fixture, 'amount', '60');
            await submit(fixture);

            // The disabled type is still sent: the API requires it.
            const { body } = http.expectOne('/api/Note/id-note-1').request;
            expect(body.type).toBe(NoteType.Debit);
            expect(body.amount).toBe(60);
        });

        it('note_WhenRejectedByTheBalanceRule_ShouldShowTheReasonAndKeepTheForm', async () => {
            const fixture = await open(testAccount(), []);

            await press(fixture, 'Nuevo movimiento');
            typeInto(fixture, 'amount', '500');
            await submit(fixture);
            http.expectOne('/api/Note').flush(
                { Message: 'Error', Validations: ['Saldo: por debajo de 0'] },
                { status: 400, statusText: 'Bad Request' },
            );
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('form').textContent).toContain(
                'Saldo: por debajo de 0',
            );
        });

        it('note_WhenCorrectingAnotherOne_ShouldLoadItInTheForm', async () => {
            const fixture = await open(testAccount(), [
                testNote(),
                testNote({ id: 'id-note-2', amount: 70, date: '2026-12-01' }),
            ]);
            const amount = () =>
                fixture.nativeElement.querySelector('[formControlName=amount]').value;

            await press(fixture, 'Corregir');
            expect(amount()).toBe('50');
            fixture.nativeElement.querySelectorAll('tbody tr')[1].querySelector('button').click();
            await fixture.whenStable();
            expect(amount()).toBe('70');

            await submit(fixture);
            expect(http.expectOne('/api/Note/id-note-2').request.method).toBe('PUT');
        });

        describe('credit card', () => {
            const CARD_ACCOUNT = testAccount({ type: AccountType.Credit, balance: -1500 });
            const SAVINGS = testAccount({ id: 'id-account-9', name: 'Ahorros' });
            const PURCHASE_NOTE = testNote({
                id: PURCHASE.id,
                type: NoteType.Debit,
                amount: PURCHASE.amount,
                date: PURCHASE.date,
                comment: 'Nevera',
                instalmentCount: 3,
            });
            const ADVANCE = {
                ...PURCHASE,
                id: 'id-purchase-2',
                isAdvance: true,
                instalmentCount: 1,
                description: 'Cajero',
            };
            const ADVANCE_NOTE = testNote({
                id: ADVANCE.id,
                type: NoteType.Debit,
                amount: 100,
                comment: 'Cajero',
                instalmentCount: 1,
            });
            const REFUND = testNote({
                id: 'id-note-7',
                amount: 60,
                comment: 'Devolución de la nevera',
            });
            const PAYMENT = testNote({
                id: 'id-note-8',
                amount: 200,
                comment: 'Pago de la tarjeta',
                transferId: 'id-note-9',
                counterpartAccountId: SAVINGS.id,
            });

            /** The card detail: its movements and, with data, its purchases. */
            async function openCard(
                notes: Note[],
                purchases: unknown[] = [],
                card: unknown = CARD,
            ): Promise<ComponentFixture<AccountDetail>> {
                const fixture = create(AccountDetail, 'ahorros-nomina');
                respond('/api/Account', [CARD_ACCOUNT, SAVINGS]);
                respond('/api/FinancialInstitution', [BANK]);
                respond('/api/Category', CATEGORIES);
                respond('/api/Concept', CONCEPTS);
                readCard(notes, purchases, card);
                await fixture.whenStable();
                return fixture;
            }

            function readCard(notes: Note[], purchases: unknown[], card: unknown = CARD): void {
                refresh(CARD_ACCOUNT, notes);
                respond('/api/Account/id-account-1/card', card);
                if (card !== null) respond('/api/Account/id-account-1/purchases', purchases);
            }

            const rows = (fixture: ComponentFixture<unknown>) =>
                [...fixture.nativeElement.querySelectorAll('tbody tr')].map(
                    (row) => (row as HTMLElement).textContent ?? '',
                );

            it('list_WhenItIsACard_ShouldNameEveryMovementAndShowTheInstalmentsOfPurchases', async () => {
                const fixture = await openCard(
                    [PURCHASE_NOTE, ADVANCE_NOTE, REFUND, PAYMENT],
                    [PURCHASE, ADVANCE],
                );

                const [purchase, advance, refund, payment] = rows(fixture);
                expect(purchase).toContain('Compra');
                expect(purchase).toContain('1 de 3 cuotas');
                expect(purchase).toContain('400,00 c/u');
                expect(purchase).toMatch(/saldo\s+\$\s*800,00/);
                expect(advance).toContain('Avance');
                expect(refund).toContain('Devolución');
                expect(payment).toContain('Pago');
                expect(payment).toContain('Transferencia desde Ahorros');
                expect(fixture.nativeElement.textContent).not.toContain('Compras y avances');
                expectNoIds(fixture);

                await press(fixture, 'Cuotas');
                expect(fixture.nativeElement.querySelectorAll('tbody')).toHaveLength(2);
                const row = fixture.nativeElement.querySelector('tr.instalments') as HTMLElement;
                expect(row.previousElementSibling?.textContent).toContain('Nevera');
                expect(fixture.nativeElement.textContent).toContain('Cuotas: Nevera');
                expect(fixture.nativeElement.textContent).toContain('416,00');
            });

            it('list_WhenAPurchaseHasASingleInstalment_ShouldNotOfferItsInstalments', async () => {
                const fixture = await openCard([ADVANCE_NOTE], [ADVANCE]);

                expect(rows(fixture)[0]).toContain('Una cuota');
                const buttons = [...fixture.nativeElement.querySelectorAll('tbody button')];
                expect(buttons.map((b: HTMLElement) => b.textContent?.trim())).toEqual([
                    'Corregir',
                    'Eliminar',
                ]);
            });

            it('correct_WhenOnlyTheAnnualRateIsKnown_ShouldSendItAsAnnual', async () => {
                const fixture = await openCard([PURCHASE_NOTE], [PURCHASE]);

                await press(fixture, 'Corregir');
                choose(fixture, 'rateType', 'Efectiva anual (EA)');
                await fixture.whenStable();
                const rate = fixture.nativeElement.querySelector('[formControlName=rate]');
                // The same rate in its annual form: 2 % a year would be another one.
                expect(rate.value).toBe('26.8242');
                typeInto(fixture, 'rate', '28.5');
                await submit(fixture);

                const { body } = http.expectOne('/api/Purchase/id-purchase-1').request;
                expect(body.rate).toEqual({ value: 28.5, type: RateType.EffectiveAnnual });
            });

            it('correct_WhenTheFormIsChangedTwice_ShouldKeepTheSameRateInEachForm', async () => {
                const fixture = await openCard([PURCHASE_NOTE], [PURCHASE]);

                await press(fixture, 'Corregir');
                choose(fixture, 'rateType', 'Efectiva anual (EA)');
                choose(fixture, 'rateType', 'Nominal anual mes vencido (NMV)');
                await fixture.whenStable();

                const rate = fixture.nativeElement.querySelector('[formControlName=rate]');
                expect(rate.value).toBe('24');
            });

            it('correct_WhenTheRateWasTypedBeforeItsType_ShouldKeepTheNumber', async () => {
                const fixture = await openCard([PURCHASE_NOTE], [PURCHASE]);

                await press(fixture, 'Corregir');
                typeInto(fixture, 'rate', '28.5');
                choose(fixture, 'rateType', 'Efectiva anual (EA)');
                await submit(fixture);

                const { body } = http.expectOne('/api/Purchase/id-purchase-1').request;
                expect(body.rate).toEqual({ value: 28.5, type: RateType.EffectiveAnnual });
            });

            it('new_WhenOpened_ShouldSayWhatEachKindDoesToTheDebt', async () => {
                const fixture = await openCard([]);

                await press(fixture, 'Nuevo movimiento');

                expect(textsOf(fixture, 'kind')).toEqual([
                    'Compra',
                    'Avance en efectivo',
                    'Pago de la tarjeta',
                    'Devolución',
                ]);
                expect(fixture.nativeElement.textContent).toContain('Aumenta tu deuda.');
                expect(fixture.nativeElement.textContent).not.toContain('Débito');
                choose(fixture, 'kind', 'Devolución');
                await fixture.whenStable();
                expect(fixture.nativeElement.textContent).toContain('Reduce tu deuda.');
            });

            it('new_WhenItIsAPurchase_ShouldAskTheInstalmentsAndTheRateOfTheCard', async () => {
                const fixture = await openCard([]);

                await press(fixture, 'Nuevo movimiento');
                const element = fixture.nativeElement as HTMLElement;
                expect(element.querySelector('[formControlName=instalmentCount]')).not.toBeNull();
                expect(element.querySelector('[formControlName=isAdvance]')).toBeNull();
                expect(
                    (element.querySelector('[formControlName=rate]') as HTMLInputElement).value,
                ).toBe('2');
                typeInto(fixture, 'description', 'Nevera');
                typeInto(fixture, 'date', '2026-12-05');
                typeInto(fixture, 'amount', '1200');
                typeInto(fixture, 'instalmentCount', '3');
                await submit(fixture);

                const call = http.expectOne({ method: 'POST', url: '/api/Purchase' });
                call.flush(PURCHASE);
                readCard([PURCHASE_NOTE], [PURCHASE]);
                await fixture.whenStable();
                expect(call.request.body).toMatchObject({
                    accountId: 'id-account-1',
                    amount: 1200,
                    instalmentCount: 3,
                    isAdvance: false,
                    rate: { value: 2, type: RateType.Monthly },
                });
                expect(rows(fixture)[0]).toContain('Compra');
            });

            it('new_WhenItIsAnAdvance_ShouldTakeTheRateOfAdvances', async () => {
                const fixture = await openCard([]);

                await press(fixture, 'Nuevo movimiento');
                choose(fixture, 'kind', 'Avance en efectivo');
                await fixture.whenStable();
                typeInto(fixture, 'description', 'Cajero');
                typeInto(fixture, 'amount', '100');
                await submit(fixture);

                const call = http.expectOne({ method: 'POST', url: '/api/Purchase' });
                call.flush(ADVANCE);
                readCard([ADVANCE_NOTE], [ADVANCE]);
                await fixture.whenStable();
                expect(call.request.body).toMatchObject({
                    isAdvance: true,
                    rate: { value: 2.210445, type: RateType.Monthly },
                });
            });

            it('new_WhenItIsAPayment_ShouldBeATransferFromAnotherAccount', async () => {
                const fixture = await openCard([]);

                await press(fixture, 'Nuevo movimiento');
                choose(fixture, 'kind', 'Pago de la tarjeta');
                await fixture.whenStable();
                expect(textsOf(fixture, 'sourceAccountId')[1]).toContain('Ahorros');
                typeInto(fixture, 'amount', '200');
                typeInto(fixture, 'date', '2026-12-10');
                choose(fixture, 'sourceAccountId', textsOf(fixture, 'sourceAccountId')[1]);
                await submit(fixture);

                const call = http.expectOne({ method: 'POST', url: '/api/Transfer' });
                call.flush({});
                readCard([PAYMENT], []);
                await fixture.whenStable();
                expect(call.request.body).toEqual({
                    sourceAccountId: 'id-account-9',
                    destinationAccountId: 'id-account-1',
                    amount: 200,
                    date: '2026-12-10',
                    comment: 'Pago de la tarjeta',
                });
            });

            it('new_WhenItIsARefund_ShouldBeACreditWithoutAskingForTheType', async () => {
                const fixture = await openCard([]);

                await press(fixture, 'Nuevo movimiento');
                choose(fixture, 'kind', 'Devolución');
                await fixture.whenStable();
                expect(
                    fixture.nativeElement.querySelector('select[formControlName=type]'),
                ).toBeNull();
                typeInto(fixture, 'amount', '60');
                await submit(fixture);

                const call = http.expectOne({ method: 'POST', url: '/api/Note' });
                call.flush(REFUND);
                readCard([REFUND], []);
                await fixture.whenStable();
                expect(call.request.body).toMatchObject({ type: NoteType.Credit, amount: 60 });
            });

            it('new_WhenTheCardHasNoData_ShouldExplainWhatPurchasesNeedAndStillAllowARefund', async () => {
                const fixture = await openCard([], [], null);

                await press(fixture, 'Nuevo movimiento');
                const element = fixture.nativeElement as HTMLElement;
                expect(element.textContent).toContain('la tarjeta necesita sus datos');
                expect(
                    element.querySelector('a[href="/cuentas/ahorros-nomina/tarjeta"]'),
                ).not.toBeNull();
                expect(element.querySelector('form')).toBeNull();

                choose(fixture, 'kind', 'Devolución');
                await fixture.whenStable();
                expect(element.querySelector('form')).not.toBeNull();
            });

            it('correct_WhenItIsAPurchase_ShouldChangeItsInstalmentsAndRateInTheSameList', async () => {
                const fixture = await openCard(
                    [PURCHASE_NOTE],
                    [
                        {
                            ...PURCHASE,
                            rate: { effectiveAnnual: 19.5618, monthly: 1.5, nominalAnnual: 18 },
                        },
                    ],
                );

                await press(fixture, 'Corregir');
                expect(fixture.nativeElement.textContent).toContain(
                    'Corregir compra: 05/12/2026 · Nevera',
                );
                expect(fixture.nativeElement.querySelector('tr.editing')).not.toBeNull();
                typeInto(fixture, 'instalmentCount', '6');
                await submit(fixture);

                const { body, method } = http.expectOne('/api/Purchase/id-purchase-1').request;
                expect(method).toBe('PUT');
                expect(body.instalmentCount).toBe(6);
                expect(body.rate).toEqual({ value: 1.5, type: RateType.Monthly });
            });

            it('correct_WhenItIsARefund_ShouldKeepItACreditWithoutOfferingInstalments', async () => {
                const fixture = await openCard([REFUND], []);

                await press(fixture, 'Corregir');
                const element = fixture.nativeElement as HTMLElement;
                expect(element.textContent).toContain('Corregir devolución');
                expect(element.querySelector('[formControlName=instalmentCount]')).toBeNull();
                expect(element.querySelector('select[formControlName=type]')).toBeNull();
                typeInto(fixture, 'amount', '70');
                await submit(fixture);

                const { body } = http.expectOne('/api/Note/id-note-7').request;
                expect(body).toMatchObject({ type: NoteType.Credit, amount: 70 });
            });

            it('movements_WhenTheAccountIsNotACard_ShouldKeepTheChoiceOfTypeAndNoCardColumns', async () => {
                const fixture = await open(testAccount(), [testNote()]);

                expect(rows(fixture)[0]).not.toContain('Compra');
                expect(rows(fixture)[0]).not.toContain('Devolución');
                await press(fixture, 'Nuevo movimiento');
                expect(
                    fixture.nativeElement.querySelector('select[formControlName=type]'),
                ).not.toBeNull();
                expect(fixture.nativeElement.querySelector('select[name=kind]')).toBeNull();
            });
        });

        describe('loan', () => {
            const LOAN = testAccount({ type: AccountType.Debt, balance: -5000 });
            const SAVINGS = testAccount({ id: 'id-account-9', name: 'Ahorros' });
            const PAYMENT = testNote({
                id: 'id-note-8',
                amount: 300,
                comment: 'Pago del préstamo',
                transferId: 'id-note-9',
                counterpartAccountId: SAVINGS.id,
            });
            const INTEREST = testNote({
                id: 'id-note-7',
                type: NoteType.Debit,
                amount: 40,
                comment: 'Intereses',
            });
            const DISBURSEMENT = testNote({
                id: 'id-note-6',
                type: NoteType.Debit,
                amount: 1000,
                transferId: 'id-note-6',
                counterpartAccountId: SAVINGS.id,
            });
            const OLD_PAYMENT = testNote({ id: 'id-note-5', amount: 100, comment: 'Abono' });

            const openLoan = (notes: Note[]) => open(LOAN, notes, [SAVINGS]);
            const rows = (fixture: ComponentFixture<unknown>) =>
                [...fixture.nativeElement.querySelectorAll('tbody tr')].map(
                    (row) => (row as HTMLElement).textContent ?? '',
                );

            it('list_WhenItIsALoan_ShouldNameEveryMovementAndKeepItsValue', async () => {
                const fixture = await openLoan([PAYMENT, INTEREST, DISBURSEMENT, OLD_PAYMENT]);

                const [payment, interest, disbursement, old] = rows(fixture);
                expect(payment).toContain('Pago');
                expect(payment).toContain('Transferencia desde Ahorros');
                expect(payment).toContain('+');
                expect(interest).toContain('Aumento de la deuda');
                expect(interest).toContain('−');
                expect(disbursement).toContain('Desembolso');
                expect(old).toContain('Pago');
                expectNoIds(fixture);
            });

            it('new_WhenOpened_ShouldAskWhatItIsInsteadOfDebitOrCredit', async () => {
                const fixture = await openLoan([]);

                await press(fixture, 'Nuevo movimiento');
                expect(textsOf(fixture, 'kind')).toEqual([
                    'Pago del préstamo',
                    'Aumento de la deuda',
                ]);
                expect(fixture.nativeElement.textContent).toContain('Reduce tu deuda.');
                expect(
                    fixture.nativeElement.querySelector('select[formControlName=type]'),
                ).toBeNull();
                choose(fixture, 'kind', 'Aumento de la deuda');
                await fixture.whenStable();
                expect(fixture.nativeElement.textContent).toContain('Aumenta tu deuda');
            });

            it('new_WhenItIsAPayment_ShouldBeATransferFromAnotherAccount', async () => {
                const fixture = await openLoan([]);

                await press(fixture, 'Nuevo movimiento');
                expect(fixture.nativeElement.textContent).toContain('Pagar el préstamo');
                expect(textsOf(fixture, 'sourceAccountId')).toHaveLength(2);
                typeInto(fixture, 'amount', '300');
                typeInto(fixture, 'date', '2026-12-10');
                await submit(fixture);

                const call = http.expectOne({ method: 'POST', url: '/api/Transfer' });
                call.flush({});
                refresh(LOAN, [PAYMENT]);
                await fixture.whenStable();
                expect(call.request.body).toEqual({
                    sourceAccountId: 'id-account-9',
                    destinationAccountId: 'id-account-1',
                    amount: 300,
                    date: '2026-12-10',
                    comment: 'Pago del préstamo',
                });
            });

            it('new_WhenTheDebtGrows_ShouldBeADebitWithoutAskingForTheType', async () => {
                const fixture = await openLoan([]);

                await press(fixture, 'Nuevo movimiento');
                choose(fixture, 'kind', 'Aumento de la deuda');
                await fixture.whenStable();
                expect(fixture.nativeElement.textContent).toContain('Nuevo aumento de la deuda');
                typeInto(fixture, 'amount', '40');
                await submit(fixture);

                const call = http.expectOne({ method: 'POST', url: '/api/Note' });
                call.flush(INTEREST);
                refresh(LOAN, [INTEREST]);
                await fixture.whenStable();
                expect(call.request.body).toMatchObject({ type: NoteType.Debit, amount: 40 });
            });

            it('correct_WhenItIsALoanMovement_ShouldNameItAndKeepItsType', async () => {
                const fixture = await openLoan([INTEREST]);

                await press(fixture, 'Corregir');
                const element = fixture.nativeElement as HTMLElement;
                expect(element.textContent).toContain('Corregir aumento de la deuda');
                expect(element.querySelector('select[formControlName=type]')).toBeNull();
                typeInto(fixture, 'amount', '45');
                await submit(fixture);

                const { body } = http.expectOne('/api/Note/id-note-7').request;
                expect(body).toMatchObject({ type: NoteType.Debit, amount: 45 });
            });
        });

        it('deleteAccount_WhenItHasMovements_ShouldShowTheConflict', async () => {
            vi.spyOn(window, 'confirm').mockReturnValue(true);
            const fixture = await open(testAccount(), [testNote()]);

            await press(fixture, 'Eliminar cuenta');
            http.expectOne('/api/Account/id-account-1').flush(
                { Message: 'La cuenta tiene notas contables' },
                { status: 409, statusText: 'Conflict' },
            );
            await fixture.whenStable();

            expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain(
                'La cuenta tiene notas contables',
            );
        });

        it('detail_WhenNameDoesNotMatchAnyAccount_ShouldSaySo', async () => {
            const fixture = create(AccountDetail, 'otra-cuenta');
            respond('/api/Account', [testAccount()]);
            respond('/api/FinancialInstitution', [BANK]);
            respond('/api/Category', []);
            respond('/api/Concept', []);
            await fixture.whenStable();

            expect(fixture.nativeElement.textContent).toContain('No existe esa cuenta');
        });
    });

    describe('AccountForm', () => {
        async function open(slug?: string, accounts: Account[] = []) {
            const navigate = vi
                .spyOn(TestBed.inject(Router), 'navigateByUrl')
                .mockResolvedValue(true);
            const fixture = create(AccountForm, slug);
            respond('/api/Person', [PERSON]);
            respond('/api/FinancialInstitution', [BANK]);
            respond('/api/Account', accounts);
            await fixture.whenStable();
            return { fixture, navigate };
        }

        it('create_WhenInstitutionIsNotChosen_ShouldNotCallTheApi', async () => {
            const { fixture } = await open();
            typeInto(fixture, 'name', 'Ahorros nómina');

            await submit(fixture);

            expect(fixture.nativeElement.querySelectorAll('.error')).toHaveLength(1);
            http.expectNone((request) => request.method === 'POST');
        });

        async function fillCard(fixture: ComponentFixture<AccountForm>, balance: string) {
            typeInto(fixture, 'name', 'Tarjeta Visa');
            choose(fixture, 'financialInstitutionId', 'Bancolombia');
            choose(fixture, 'type', 'Tarjeta de crédito');
            await fixture.whenStable();
            typeInto(fixture, 'balance', balance);
            typeInto(fixture, 'cutoffDate', '2026-12-30');
        }

        it('create_WhenItIsACard_ShouldAskTheCurrentDebtNotTheLimit', async () => {
            const { fixture } = await open();
            const text = () => fixture.nativeElement.textContent as string;
            expect(text()).toContain('Saldo inicial');

            choose(fixture, 'type', 'Tarjeta de crédito');
            await fixture.whenStable();

            expect(text()).toContain('Deuda actual');
            expect(text()).not.toContain('Saldo inicial');
            expect(text()).toContain('El cupo no va aquí');
            expect(text()).toContain('La tarjeta empieza con saldo a favor');
        });

        it('create_WhenTheDebtIsNegative_ShouldAskForItWithoutSignAndNotCallTheApi', async () => {
            const { fixture } = await open();
            await fillCard(fixture, '-200');

            await submit(fixture);

            expect(fixture.nativeElement.textContent).toContain('Escríbelo en positivo');
            http.expectNone((request) => request.method === 'POST');
        });

        it('create_WhenANegativeBalanceWasTypedBeforeChoosingCard_ShouldRejectIt', async () => {
            const { fixture } = await open();
            typeInto(fixture, 'name', 'Tarjeta Visa');
            choose(fixture, 'financialInstitutionId', 'Bancolombia');
            typeInto(fixture, 'balance', '-200');
            choose(fixture, 'type', 'Tarjeta de crédito');

            await submit(fixture);

            expect(fixture.nativeElement.textContent).toContain('Escríbelo en positivo');
            http.expectNone((request) => request.method === 'POST');
        });

        it('create_WhenItIsALoan_ShouldStoreTheDebtAsNegativeAndGoToTheList', async () => {
            const { fixture, navigate } = await open();
            typeInto(fixture, 'name', 'Préstamo carro');
            choose(fixture, 'financialInstitutionId', 'Bancolombia');
            // A mark left on the card checkbox must not turn the loan into money in favor.
            choose(fixture, 'type', 'Tarjeta de crédito');
            await fixture.whenStable();
            fixture.nativeElement.querySelector('[formControlName=inFavor]').click();
            choose(fixture, 'type', 'Préstamo o deuda');
            await fixture.whenStable();
            expect(fixture.nativeElement.textContent).toContain('Deuda actual');
            expect(fixture.nativeElement.textContent).not.toContain('cupo');
            expect(fixture.nativeElement.querySelector('[formControlName=inFavor]')).toBeNull();

            typeInto(fixture, 'balance', '-300');
            await submit(fixture);
            expect(fixture.nativeElement.textContent).toContain('Escríbelo en positivo');
            http.expectNone((request) => request.method === 'POST');

            typeInto(fixture, 'balance', '300');
            await submit(fixture);
            const call = http.expectOne({ method: 'POST', url: '/api/Account' });
            call.flush(testAccount({ type: AccountType.Debt }));

            expect(call.request.body.balance).toBe(-300);
            expect(call.request.body).not.toHaveProperty('inFavor');
            expect(navigate).toHaveBeenCalledWith('/cuentas');
        });

        it('create_WhenItIsAnAsset_ShouldSendTheOpeningBalanceAsTyped', async () => {
            const { fixture } = await open();
            typeInto(fixture, 'name', 'Ahorros nómina');
            choose(fixture, 'financialInstitutionId', 'Bancolombia');
            typeInto(fixture, 'balance', '300');
            expect(fixture.nativeElement.textContent).toContain('Saldo inicial');

            await submit(fixture);

            const call = http.expectOne({ method: 'POST', url: '/api/Account' });
            expect(call.request.body.balance).toBe(300);
        });

        it('create_WhenTheCardStartsWithMoneyInFavor_ShouldStoreItPositive', async () => {
            const { fixture } = await open();
            await fillCard(fixture, '50');
            fixture.nativeElement.querySelector('[formControlName=inFavor]').click();

            await submit(fixture);

            const call = http.expectOne({ method: 'POST', url: '/api/Account' });
            expect(call.request.body.balance).toBe(50);
        });

        it('create_WhenDataIsValid_ShouldPostTheDebtAsNegativeBalanceAndGoToTheCardData', async () => {
            const { fixture, navigate } = await open();
            await fillCard(fixture, '200.5');

            await submit(fixture);
            const call = http.expectOne({ method: 'POST', url: '/api/Account' });
            call.flush(testAccount({ type: AccountType.Credit, name: 'Tarjeta Visa' }));

            expect(call.request.body).toEqual({
                personId: PERSON.id,
                name: 'Tarjeta Visa',
                type: AccountType.Credit,
                financialInstitutionId: BANK.id,
                currency: Currency.COP,
                balance: -200.5,
                cutoffDate: '2026-12-30',
                remarks: null,
            });
            expect(navigate).toHaveBeenCalledWith('/cuentas/tarjeta-visa/tarjeta');
            expectNoIds(fixture);
        });

        it('edit_WhenAccountExists_ShouldLoadItWithoutOwnerNorBalanceAndPutIt', async () => {
            const { fixture } = await open('ahorros-nomina', [
                testAccount({ currency: Currency.USD }),
            ]);
            const field = (name: string) =>
                fixture.nativeElement.querySelector(`[formControlName=${name}]`);
            expect(field('name').value).toBe('Ahorros nómina');
            expect(field('personId')).toBeNull();
            expect(field('balance')).toBeNull();

            await submit(fixture);
            const call = http.expectOne({ method: 'PUT', url: '/api/Account/id-account-1' });

            expect(call.request.body.currency).toBe(Currency.USD);
            expect(call.request.body.financialInstitutionId).toBe(BANK.id);
        });
    });
});
