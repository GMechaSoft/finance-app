# Project work log

Chronological record of progress, decisions and pending work. The newest entries come first.

Entries before the move to English (2026-12-17) keep the names that the code had on their date. [ADR-0019](adr/0019-english-code-spanish-texts.md) relates them to the current ones.

---

## 2026-12-28 — API on .NET 10

**Status:** merged (#66, 2026-12-28).

- The projects, tests and Docker images move from `net8.0` to `net10.0`.
- Packages at their latest stable version, except: the Microsoft family, EF Core and Npgsql stay on 10.0 (11 needs .NET 11); `Microsoft.Data.SqlClient` stays on 6.1.8, the version EF Core 10 is built against; `xunit` stays on v2 (v3 is a different package and a migration of the tests).
- Major upgrades: AutoMapper 17, MediatR 15, Swashbuckle 11 with Microsoft.OpenApi 3 (`Program.cs` adapted), coverlet 10, Test SDK 18, xUnit runner 4.
- The upgrade also clears the four high-severity advisories that `dotnet list package --vulnerable` reported.
- `docker-compose.yml` turns off GSS encryption in the PostgreSQL connection: Npgsql 10 tries it by default and the .NET 10 image lacks the Kerberos library.
- Checked with the new image on a throwaway copy of the test database: 28 queries answer the same as the .NET 8 API, and writes, registration, migrations on an empty database and Swagger work. SQL Server and Dapper were not run.
- Before the merge: 510 API tests and 114 web tests pass, and 18 browser flows with a new user on the test instance built from the branch.

---

## 2026-12-28 — HU-0008, HU-0055 and HU-0059 done

The author reviewed the three stories on the test instance (:4201), approved them and their issues were closed.

### Changes asked in the review

- #64 (HU-0008): an account page schedules movements with that account chosen and locked; the scheduled movements page and editing a plan leave both accounts free.
- #65 (HU-0055): with extra principal payments, the note under the amortization schedule says the final instalment differs because of them.
- #62: a branch is deleted on GitHub and locally once it is merged.

### Verification

- 114 web tests and the API tests pass.
- Browser tests on :4201: 34 cases from the account pages, 30 from the scheduled movements page, and a card purchase in instalments paid ahead, with the statements of the following months.
- HU-0059, seen in the review: without the box, a browser that restores its tabs on reopening also restores `sessionStorage`, so the session continues; a new tab does ask to sign in.

### Pending

- The personal instance does not have #64 or #65 yet.

---

## 2026-12-27 — Pending work merged, kept sessions tested in the browser, personal instance rebuilt

### Merged into `main`

- In this order, with merge commits: #58 (push every commit), #54 ([history reconstruction guide](HISTORY_RECONSTRUCTION.md)), #60 (session lifetime of the real instance), #53 (HU-0008), #56 (HU-0055) and #61 (HU-0059).
- #8, #55 and #59 moved to "In review"; their issues stay open until the author tests them on :4201.

### Browser tests of HU-0059

Run on the test instance with a headless browser before the merge; 17 cases passed:

- The box is there, unchecked; registration works. Without it: a reload keeps the session, a new tab or an expired token asks to sign in.
- With it: `HttpOnly` cookie that scripts cannot read; closing the tab or the browser keeps the session; an expired token is renewed, also with two tabs at once; `/login` goes to the accounts.
- Sign out removes the cookie and the server rejects the old one; without the server it warns and stays; another tab leaves when its token expires.
- The session ends after the maximum time, and a deactivated account cannot renew it.

Expiry was tested with shortened lifetimes, restored afterwards; the account was deactivated directly in the test database. Not tested: HTTPS and a phone browser. HU-0008 and HU-0055 had no browser tests that day.

### Instances

- The author now calls the instance with real data "personal" (:4200) and the other one "test" (:4201).
- The personal instance was rebuilt from `main` after a backup. `RememberedSessions` was applied; the number of movements and the account balances did not change.
- Pending: `AUTH_EXPIRE_TIMESPAN` in `.env.real` is still 7 days; with kept sessions it can go back to 1 h.

---

## 2026-12-26 — HU-0059: sessions kept by the browser (ADR-0024), API and web

**Branch:** `feat/hu-0059-remember-session` (on top of `feat/prepayments`) · **Status:** done (#61 merged 2026-12-27, approved 2026-12-28) · **Issue:** #59

### Decisions

- The author chose a secure cookie with renewal over keeping the token in the browser's local storage.
- The box stays unchecked by default and the kept session lasts 7 days from the sign in, the time the author had asked for the token.
- The test and real instances are plain HTTP, so the cookie is not `Secure` there. Known risk, recorded in the ADR.

### Changes

- `POST api/Auth/refresh` and `logout`, `rememberMe` in `login`. Migration `RememberedSessions` (PostgreSQL, one table).
- Web: "Mantener sesión iniciada" on the sign in page, renewal in the interceptor and guards, "Salir" ends the session on the server.
- nginx sends a `Content-Security-Policy`; critical CSS inlining is off so the page has no inline handler.
- Compose: cookie name per instance, `AUTH_REMEMBERED_SESSION`, `AUTH_SECURE_COOKIE`.

### Verification

- 510 API tests and 109 web tests pass.
- On the test instance through its network address: cookie attributes, rotation, the 30 s window, reuse ending the session, sign out, and in a browser: closing it and opening it again keeps the session.
- Approved by the author on :4201 (2026-12-28).

## 2026-12-22 — HU-0055: early payments of principal (ADR-0023), API and web

**Branch:** `feat/prepayments` (on top of `feat/hu-0008-scheduled-movements`) · **Status:** done (#56 merged 2026-12-27, approved 2026-12-28) · **Issue:** #55

### Decisions

- A first version let the user pick a card purchase and what to reduce. The author corrected it: on a card there is nothing to choose, the excess of a payment always shortens the oldest purchases; only loans let the user choose. The story was rewritten.

### Changes

- Card: `CardLedger` applies each payment to what was billed and then to principal. No new data.
- Loan: a credit note can be an extra payment to principal, reducing the term or the instalment. Migration `Prepayments` (PostgreSQL, one column).
- `GET api/Account/{id}/loan/prepayment/preview` and `POST api/Account/{id}/loan/prepayment`.
- Web: "Abonar a capital" on the loan page, comparing both options before saving. Card purchases show what was paid early and the instalments they have left.
- A purchase keeps the instalment count of its plan in `PurchaseDto.instalmentCount`, also when payments shorten it.
- A statement with registered interest charges that value instead of the computed one (ADR-0018), so the bank's figure can be kept and leaves nothing falsely pending. The statement page shows both when they differ.

### Verification

- 489 API tests and 107 web tests pass. Smoke test on the test instance (PostgreSQL, migration applied): card payment above what was billed, loan payment with a lower instalment, conflicts.
- Approved by the author on :4201 (2026-12-28).

---

## 2026-12-21 — HU-0008: scheduled movements (ADR-0022), API and web

**Branch:** `feat/hu-0008-scheduled-movements` · **Status:** done (#53 merged 2026-12-27, approved 2026-12-28) · **Issue:** #8

### Decisions

[ADR-0022](adr/0022-scheduled-and-done-movements.md) accepted after a review with the user:

- Scheduled movements live in their own table (`ScheduledMovement`), not in `Note`. Notes stay "what happened" and ADR-0021 does not change: no balance, recalculation, statement or instalment has to filter plans out.
- The action picks the state: "Nuevo movimiento" stores a done note, as today, and "Programar movimiento" stores a plan. The current note forms and endpoints do not change. A plan is created from an account page (that account pre-filled) or from the scheduled movements page.
- The accounts of a plan are optional and can change until it is done; marking it done requires them. Deleting an account leaves a pending plan without it.
- Marking a plan done creates the note (or the transfer) and marks the plan done with `NoteId`. The plan keeps its planned amount and flags for the month summary (#12); the note knows nothing about plans. A done plan cannot be edited; deleting its note reopens it.
- A plan is one occurrence of one month. Things that repeat (rent) are recurring movements of #9, which generate one plan per month.
- The card statement total can be scheduled as a transfer to the card, with no origin.

### Backlog changes

- #8 rewritten with these decisions (CA-01 to CA-12, technical notes point to ADR-0022).

### API

- `ScheduledMovement` model, repository and service; `api/ScheduledMovement` (list by month, account and state; create, update, delete, `POST {id}/done`). `NoteService.RegisterScheduledAsync` stores the note or transfer and marks the plan done in one unit of work; deleting the note reopens the plan.
- `POST api/Account/{id}/statement/payment` schedules a transfer to the card for the statement's pending amount, with no origin.
- Migration `ScheduledMovements` (PostgreSQL): only the new table. Its account foreign keys are `NO ACTION` and `AccountService` clears them before deleting an account, because SQL Server rejects two `SET NULL` paths to `Accounts`.
- A category or concept used by a plan cannot be deleted (409).

### Web

- "Programados" page (`/programados?mes=YYYY-MM`, in the menu): the plans of the month, pending and done, with month navigation.
- Account page: "Programar movimiento" next to "Nuevo movimiento" and a "Programados" section with the pending plans of the account. From a card or a loan a plan starts as a transfer to it with no origin.
- Mark done form: real amount, date and accounts (required). A done plan can only be deleted, and its movement stays.
- Statement page: "Programar pago".

### Checks

- API: 471 tests pass. Web: 103 tests pass and the build is clean.
- Manual run against an in-memory API: plan from a card with no origin, mark done from savings with another amount (card balance moved), month page shows it done, deleting the transfer reopens it.
- [HU-0008](stories/HU-0008.md) written.

### Next

Done: the author approved it on the test instance (2026-12-28).

---

## 2026-12-21 — Monthly budget decisions, backlog cleanup and test results

**Status:** record only, no code. Next: #8, starting with its ADR.

### Gap check against the personal spreadsheet

The user wants to move what they track in their spreadsheet into the app, starting with income and expense movements. Only its structure was used, no data. Per month it has an income table and an expense table with date, category, "previous month" flag, payment method (an account, "deducted" or "mix"), description, amount, "estimate" flag, estimated amount, paid flag and paid amount, plus month totals (movement, estimated, paid).

- Can be moved today: accounts (savings, digital wallets, cash, cards), movements already made with category and concept, card purchases, and card or loan payments as transfers.
- Missing: planned movements that are not paid yet (estimated vs paid, #8), payroll deductions, the month summary, and bulk import (#18).

### Decisions

- A movement can be **scheduled** (programado) or **done** (efectuado). Scheduled movements do not move any balance. The real amount and the account are set when it is marked done.
- **Estimated** is a separate flag on the amount, not a state.
- There is no payroll object and no bridge account. The salary is a fixed scheduled income that can go into any savings account. Each deduction (health, pension, withholding, contributions) is a plain fixed expense in an account, with the "Deducciones" category.
- Card and loan payments can be **scheduled transfers**: both notes are stored together when it is done.
- No "mix" payment method: a purchase paid with several means is two or more movements, one per means.
- Correction of the 2026-12-20 decision: what the app does not have is reports made for AI (the agent builds those through MCP, #39). In-app summaries, such as the month summary (#12), are allowed.

### Backlog changes

| Issue | Change |
|-------|--------|
| #8 | Rewritten: scheduled/done states, estimated flag, scheduled transfers, card statement as a scheduled payment, "previous month" flag, no mix. Scheduled movements stay out of the balance, "Recalcular saldo", statements and instalments. The month summary moved to #12 |
| #9 | Absorbs #17: salary, deductions, half-yearly bonus and severance as recurring movements that generate scheduled ones |
| #17 | Closed, merged into #9 |
| #12 | Gets the month summary (actual, scheduled, done) and leaves transfers out of income and expenses |
| #22 | Rewritten over scheduled movements, card instalments and loan schedules |
| #39 | No longer says the app has no reports; each movement says whether it is scheduled or done |

### Bugs and manual tests

- Bugs found on the test instance, all in Backlog: #44 (a new one-instalment purchase shows balance 0, the API container runs in UTC) and #45 ("notas contables" in a message), medium priority; #46 (raw field name "FechaPrimeraCuota"), #47 ("usted" tone in loan texts), #48 (decimal point in the variable rate points), #49 (the loan rate is shown converted to EA when edited), #50 (variable rate points not validated in the form), #51 (a payment on the statement day shows as "Saldo a favor"), no priority yet.
- Manual tests on :4201 passed: HU-0025 (card option name), HU-0029 (pay or increase debt), HU-0014 (regular case 94.560, cents, irregular first period 95.548, variable rate, validations, type change rejected, removing conditions, deleting a loan, wrong route, phone and desktop layout, persistence) and the basic walkthrough (login with user name and email, logout, no ids in URLs, phone size).

### Next

#8 needs an ADR first. It changes "the balance is the sum of the notes" (ADR-0021) into "the sum of the done notes", and must say how scheduled movements stay out of card statements (ADR-0018), instalments (ADR-0017) and the balance recalculation, and how a scheduled transfer is stored.

---

## 2026-12-20 — State of the backlog and decisions of the day

**Status:** record only, no code

### Stories

- #27 (HU-0027, no opening balance) merged in PR #37, tested by hand by the author on the test instance (:4201), closed and moved to "Done".
- New stories, all in "Backlog":
  - #38 optional origin or destination account in loans and cards (priority medium, epic "Créditos y deudas").
  - #39 MCP server of the app for AI assistants (medium, "Integraciones").
  - #40 local mobile app with its own MCP server (low, new epic "App móvil").
  - #41 trash to restore what was deleted (low, "Integraciones").
  - #43 integration tests of the API on Azure DevOps agents (low, "Herramientas").
- PR #42 removes the connected mobile app and the shared packages; merged to `main` on 2026-12-21.

### Decisions

- No reports made for AI in the app: the user's agent reads the data through MCP (#39) and builds its own report. Summaries in the app, such as the month summary (#12), are allowed (corrected on 2026-12-21).
- No connected mobile client: on a phone the web is used from the browser (ADR-0012, section 4).
- No shared TypeScript packages.
- The only planned app is the local one (#40): no authentication, its own local database, the business rules on the device, nothing shared with the server.
- The integration tests run on Azure DevOps agents (#43).

---

## 2026-12-20 — Connected mobile app and shared packages removed

**Branch:** `chore/remove-connected-mobile-app` · **Status:** merged to `main` (PR #42)

### What was done

- `finance-app-clients/apps/mobile` (Expo client of the API) was removed: the web already works from the browser of a phone, so a dedicated client is not worth it. ADR-0012 is amended (section 4): the only planned mobile app is the local one of #40.
- Then the rest of `finance-app-clients/` was removed too (`packages/core`, `packages/api-client`, the boundary test): the packages were there to be shared between apps, and no app will share them. The web never used them.
- The first commits of the branch fixed the lint errors of the live smoke test (HU-0027) and dropped `apps/mobile` from the boundary test and the lockfile; the last one removes the folder.
- README, CLAUDE.md, the `commit` skill and BASIC_TESTS no longer describe a mobile app or shared packages.

### Verification

- Before removing the folder, `npm run typecheck`, `npm test` and `npm run lint` passed and the live smoke test passed against the API with an in-memory database. Nothing in the API or the web changes.

### Pending

- No automated test calls the API over HTTP now (the live smoke test was the only one). Consider integration tests in `Finance.Api.XUnit` with `WebApplicationFactory` and an in-memory database.

---

## 2026-12-20 — HU-0027 reopened: no opening balance on any account

**Branch:** `fix/hu-0027-no-initial-balance` · **Status:** merged to `main` (PR #37), closed after the manual test · **Issue:** #27

### What was done

- HU-0027 was reopened: its first version only renamed the opening balance to "Deuda actual". The real problem was the loose opening balance itself ([ADR-0021](adr/0021-balance-is-the-sum-of-notes.md)).
- API: `Account.InitialBalance` is gone. A new account starts at 0 and its balance is always the sum of its notes; `RecalculateBalance` sets that sum. `CardStatement` no longer takes the account. Migration `DropInitialBalance` drops the column without turning it into notes (its `Down` rebuilds it as balance minus notes). Unused `GreaterThanOrEqualTo` messages removed.
- Web: the account form asks for no balance on any type and says that the account starts at 0; the detail no longer shows "Saldo inicial".
- Mobile: no "Opening balance" field; `initialBalance` removed from `@finance/core`.
- Review flow written down in the `commit` skill and in `CLAUDE.md`: a merged story goes to "In review" and is closed only after the author's manual test.

### Verification

- 440 API tests, 90 web tests and 22 mobile tests pass; the web production build and the clients' typecheck are fine; no new warnings. The live smoke test of the `api-client` passes against the API with an in-memory database. Nothing was run on the real database.

### Pending

- Manual review of the story on the test instance (:4201).
- The "invested amount" of an investment account, as a story of its own.

---

## 2026-12-20 — HU-0014 (part 1): loan conditions and amortization table

**Branch:** `feat/hu-0014-loan-schedule` · **Status:** merged to `main` (PR #34) · **Issue:** #14

### What was done

- API: `Loan` (1:1 table `Loans`, migration `Loans`) and `AmortizationSchedule`, computed from the conditions (ADR-0020). Endpoints `api/Account/{id}/loan` (GET, PUT, DELETE) and `GET api/Account/{id}/loan/schedule`.
- Rates can be typed as NMV (`RateType.NominalAnnual`) everywhere, and every `RateDto` returns EA, MV and NMV.
- Web: "Condiciones y cuotas" on a loan account, with the form, the summary and the table.
- Story: [HU-0014](stories/HU-0014.md).

### Verification

- 446 API tests (37 new) and 94 web tests (5 new) pass; the production build is fine and the full rebuild has no new warnings. The French instalment and the irregular first period were checked against a separate calculation. Checked in a browser against the API with an in-memory database, at 600 and 1280 px: the payment-day error, a 46-day first period on actual days and its table.

### Pending

- Next parts of HU-0014: insurance and charges (AC-10), real payments against the table (AC-02), extra payments (AC-03, AC-04), a loan in progress (AC-11).

---

## 2026-12-17 — HU-0029: clear movement types on loans

**Branch:** `feat/hu-0029-loan-movements` · **Status:** merged to `main` · **Issue:** #29

### What was done

- Web only. On a loan, "New movement" asks whether it is a payment (a transfer from an own account) or a rise of the debt, and says what each one does. The list names each movement (payment, rise of the debt, disbursement), and correcting one does not offer debit or credit.
- The payment form of the card now pays any debt.
- Story: [HU-0029](stories/HU-0029.md).

### Verification

- 89 web tests pass (5 new) and the production build is fine. Checked in a browser against the API with an in-memory database: a payment, a rise and an earlier disbursement, with both balances right.

---

## 2026-12-17 — Loan stories reviewed against a real fixed-instalment loan

**Status:** issues updated · **Issues:** #14 (rewritten and renamed "Loan with amortization table"), #31 overdue interest, #32 changes of conditions, #33 reconciliation with the bank statement

### What was done

- A real fixed-instalment (French) loan was checked against its bank statements, only to find what the loan stories miss. None of its data goes into the repository or the issues: the repository is public.
- Gaps found in #14: choice of amortization method; rates typed as NMV (nominal annual, monthly); disbursement date and an irregular first period; interest by days with the agreed basis (30/360, actual days on the monthly rate, actual days on the effective annual rate); insurance and other charges apart from the instalment, fixed or per mille of the balance, changing by date; a loan already in progress when it is registered; loan type; fixed or variable rate; rounding to the peso.
- Missing stories: overdue interest (rate, days late, overdue instalments, usury cap), changes of conditions (new rate, term, instalment or balance from a date, with history) and reconciliation of each bank statement with the expected figures.

### Calculation notes for #14

- French instalment: `C = P · i(1+i)^n / ((1+i)^n − 1)`, with `i` the monthly rate. An NMV rate is the monthly rate × 12.
- First period of `d` days whose interest is charged in the first instalment: `C = P · (1 + i·d/30) · (1+i)^(n−1) · i / ((1+i)^n − 1)`. It explains why a bank's instalment is above the plain formula.
- Paying before or after the due date changes how much of a fixed instalment goes to interest and how much to principal.
- An instalment skipped by agreement whose interest is added to the principal raises the later instalments; it cannot lower them. A lower instalment after such an agreement needs another explanation, which the reconciliation story must show.

### Decisions

- The French method is the first one, not the only one: the model must take other methods without changing stored loans.
- No rule of a particular bank is built in. An agreement such as moving an unpaid instalment to the end is registered as a change of conditions, with the figures the bank gives.
- An extra payment to principal lets the user choose between fewer instalments and a lower instalment, and shows the total interest of both before saving (in Colombia, Law 1555 of 2012 gives that choice). It is told apart from paying the next instalments in advance, which does not change the plan.
- No loans are in use yet, so the loan model can change without migrating data.

### Pending

- Each of #14, #31, #32 and #33 has a "to go deeper later" list: methods other than French, a loan in progress without its full history, how each bank charges overdue interest, refinancing, importing statements. They are refined when the story is built.

---

## 2026-12-17 — HU-0025: a «Tarjeta de crédito» option that is easy to understand

**Branch:** `feat/hu-0025-card-option` · **Status:** merged to `main` and pushed · **Issue:** #25

### What was done

- Web only. The option is now "Cupo, fechas y tasas", next to a new "Extractos" button in the account detail. A card without data shows a notice that says what the data is for, with "Completar datos de la tarjeta", instead of both buttons.
- Story: [HU-0025](stories/HU-0025.md).

### Verification

- 84 web tests pass (1 new) and the production build is fine. Checked in a browser against the API with an in-memory database: a card with data and one without.

---

## 2026-12-17 — HU-0006: annual rate in purchases, instalments next to their movement

**Branch:** `feat/hu-0006-annual-rate-and-inline-instalments` · **Status:** merged to `main` and pushed · **Issue:** #6

### What was done

- The rate of a purchase or an advance can be typed as annual or monthly. The API computes the monthly one and stores it, as it already did with the card data. `api/Purchase` takes and returns `rate` instead of `monthlyRate`. No migration.
- When the type changes in the form, a rate that the form filled in changes to its equivalent; one typed by the user stays as it is.
- "Cuotas" opens the instalments under their movement. They used to open below the whole list, out of sight, so the button seemed to do nothing. A movement with a single instalment no longer has the button.

### Verification

- 409 API tests (9 new) and 83 web tests (3 new) pass, and the production build is fine.

---

## 2026-12-17 — HU-0027: opening balance against limit when creating a card

**Branch:** `feat/hu-0027-initial-balance-vs-limit` · **Status:** merged to `main` and pushed · **Issue:** #27

### What was done

- Web only. A new card asks for "Deuda actual", typed as a positive number and stored as a negative balance, and says that the limit does not go there. Money in favor needs its own checkbox. Once created, the app opens the data of the card. A loan asks for its debt in the same way, without that checkbox. Other account types keep "Saldo inicial".
- Story: [HU-0027](stories/HU-0027.md).

### Verification

- 80 web tests pass (6 new) and the production build has no warnings. Checked in a browser against the API with an empty temporary database: debt, money in favor, zero, two cards with the same name and a loan.

### Pending

- Decide whether the opening balance can be corrected after creating the account.

---

## 2026-12-17 — HU-0023: clear movement types on the credit card

**Branch:** `feat/hu-0023-card-movements` · **Status:** merged to `main` and pushed · **Issue:** #23

### What was done

- Web only. On a card, "New movement" asks what it is (purchase, advance, payment or refund) and says what each one does to the debt. A purchase and an advance open the purchase form; a payment, the transfer from an own account; a refund, a credit without the choice of type.
- One list per card. The "Compras y avances" list of the card page is gone; the movements of the account show the kind of each one, and the instalments, balance and interest of each purchase. One "Corregir": it changes instalments and rate on purchases and advances.
- On narrow screens every table of movements stacks its rows, so the buttons are never cut off; the form opens in view and names the movement it corrects.
- Story: [HU-0023](stories/HU-0023.md).

### Decisions

| Topic | Decision |
|-------|----------|
| Kind of a movement | Not stored. It is derived: a debit outside the purchases is interest, a credit outside a transfer is a refund. A refund still counts as a payment in the statement (ADR-0018) |
| Stacked rows | For the tables of every account, not only cards: the cut-off buttons also happened there |

### Verification

- 74 web tests pass (the 3 of the purchases list moved to the account detail, with 10 new ones) and the production build has no warnings. Checked in a browser on a copy of the real data at 800 and 1280 px: nothing is cut off, the form opens in view, the purchase takes its rate and instalments. The real database was not touched.

### Pending

- #27 (current debt against limit when creating a card), #25 and #28 start from this list.
- A refund as a type of its own, if the statement should tell it from a payment.

---

## 2026-12-17 — Separate instance for the real data

**Branch:** `refactor/english-codebase` · **Status:** committed

- `docker-compose.real.yml` runs a second instance (project `finance-real`) with its own database, secrets, image tags and the external volume `finance-real-pgdata`. It publishes only the UI (4200). The test instance keeps its volume and moves to 4201.
- Two instances at once instead of one database that switches: with a switch, the same address would show real or test data depending on the day. Plain `docker compose` commands, `down -v` included, only reach the test instance.
- `scripts/real-db.sh` backs up and restores. Checked: the data survives a killed container and `down -v`, and a backup restores.

---

## 2026-12-17 — Code, contract and database in English

**Branch:** `refactor/english-codebase` (from `feat/cuentas-web-y-catalogo`) · **Status:** done, merged to `main` · **ADR:** [0019](adr/0019-english-code-spanish-texts.md)

### What was done

- API: identifiers, files, comments, routes and JSON in English. The messages for the user stay in Spanish.
- Database: migration `RenameToEnglish` renames 8 tables with their columns, keys, constraints and indexes. It keeps the data and can be reverted.
- Web and mobile: code, files, selectors and CSS classes in English, on the new contract. The texts do not change.
- Docs: this log was `BITACORA.md`. Originals in English and Spanish translations in `docs/es/`. The stories that were only GitHub issues and are already built (HU-0003 to HU-0007, HU-0010 and HU-0011) are now in `docs/stories/`.
- The README, the API reference and the development guide described an older state of the project. They were corrected.

### Decisions

| Topic | Decision |
|-------|----------|
| Migration | Written by hand. EF Core read the renames as drop and create, which would have deleted the data |
| `EntidadFinanciera` | `FinancialInstitution`: "entity" already means the persistence classes |
| URLs of the web | In Spanish (`/cuentas/ahorros-nomina/tarjeta`): the user sees them |
| Names of fields in the messages | From the new resource `FieldLabels`. The messages used `nameof`, so they would have said "Name" or "Balance" in the middle of a Spanish sentence |
| Seeded names ("Otra entidad", "Hogar") | In Spanish: the user reads them |

### What breaks

- Any client of the old contract: routes, parameters, fields and `Mensaje` (now `Message`) changed.
- Any SQL written by hand with the old table names.

### Verification

- 400 API tests, 66 web tests and 61 client tests pass.
- Migration on PostgreSQL 17: the migrated schema is the same as the one of the model, reverting it gives back the original, and data created with the old API is served by the new one.
- The old and the new API, on copies of the same database, gave the same 48 responses (200 to 409) once the names were translated. The messages only differ in two registration fields, which now say "Nombre" and "NombreUsuario" instead of "Name" and "UserName", and in the 404 text, which the web does not show.
- Web: the visible texts were compared before and after (345, all equal), and the main flows were run with Playwright against the new API. Live smoke test of the client.

### Defects found and fixed on the way

- The output `cambio` of the card purchases became `change`, the name of a native event that bubbles, so the card was read twice. It is now `changed`.

### Pending

- The mobile app has its texts in English; the web has them in Spanish.
- SQL Server still has no migrations.

---

## 2026-12-17 — HU-0007: card statement and payment

**Branch:** `feat/cuentas-web-y-catalogo` · **Status:** committed · **Issue:** #7 · **ADR:** [0018](adr/0018-card-statements.md)

### What was done

- API: `GET api/Cuenta/{id}/extracto?fecha=` and `POST api/Cuenta/{id}/extracto/intereses`. Migration `InteresesDelExtracto` (one nullable column and a unique index).
- Web: `/cuentas/:name/extracto`, with the previous and next statements, the payment (a transfer to the card) and the interest.

### Ambiguous points

| Point | Taken |
|-------|-------|
| "Al cerrar un corte… pasan al siguiente" | No closing process: each instalment has its date |
| "Pago registrado" | Every credit of the card after the closing day, the oldest debt first |
| Debt from earlier statements and opening debt | Shown apart; they count in what is left to pay but not in the total of the month |
| Interest and balance of the card | Charged with a button, as one debit per statement |
| Budget (CA-03) | HU-0008 does not exist yet. The statement already gives the amount and the date it will need |

### Defect found and fixed

A statement paid late, after the next one closed, stayed as overdue for ever, because only the payments of its own period counted. Now a payment settles the oldest statement first (`Pagado_WhenPaidLateInTheNextPeriod…`).

### Verification

- 400 API tests, 66 web tests and 61 client tests pass. Live check on PostgreSQL, live smoke test of the client, and the screens with Playwright (`BASIC_TESTS.md`, section 2).

### Where the work stopped

The credit card epic (HU-0005, HU-0006, HU-0007) is complete and committed on `feat/cuentas-web-y-catalogo`, not pushed. Issues are still open.

### Pending

- The link between statement and budget, with HU-0008.
- Mobile: card data, purchases and statements.
- SQL Server still has no migrations.

---

## 2026-12-17 — HU-0006: purchases in instalments and cash advances

**Branch:** `feat/cuentas-web-y-catalogo` · **Status:** committed · **Issue:** #6 · **ADR:** [0017](adr/0017-card-purchases-and-instalments.md)

### What was done

- API: `GET api/Cuenta/{id}/compras`, `POST` and `PUT api/Compra`. A purchase is a debit note with an instalment plan. Migration `ComprasACuotas` (nullable columns, existing notes are not touched). `NotaContableDto` has `numeroCuotas`.
- Web: purchases in the card page, with the instalments of each one; the category and concept fields are now one component shared by the two forms.
- Mobile: a purchase is marked as such and its type cannot be changed.

### Ambiguous points

| Point | Taken |
|-------|-------|
| Days of the month for the proportional interest | 30 (commercial month) |
| Balance to which the monthly rate applies | What was pending before the instalment that is being billed |
| Value not divisible by the instalments | Rounded down; the last one takes the rest |
| Purchase on the statement day | Billed that same day, with no interest in the first instalment |
| Debits already registered on a card | One instalment without interest; they can be deferred later |
| "Cuotas ya facturadas" | Those of statements closed before today |

### Verification

- 380 API tests, 56 web tests and 61 client tests pass. Live check on PostgreSQL, and the screens with Playwright (`BASIC_TESTS.md`, section 2).

### Pending

- Mobile: register purchases. Its screens are only type-checked, not run on a device.

---

## 2026-12-17 — HU-0005: credit card data

**Branch:** `feat/cuentas-web-y-catalogo` · **Status:** committed · **Issue:** #5 · **ADR:** [0016](adr/0016-credit-card-data.md)

### What was done

- API: `GET`/`PUT`/`DELETE api/Cuenta/{id}/tarjeta`. Migration `TarjetasDeCredito` (new table only).
- Web: `/cuentas/:name/tarjeta` with the data, both forms of each rate and the available limit; the account detail shows the limit too.

### Ambiguous points

| Point | Taken |
|-------|-------|
| Is the data required for a card? | No: the existing cards would become invalid |
| Days 29 to 31 in a short month | The last day of the month |
| "Límite de pago" | A day of the month, like the statement day: the first one after the statement closes |
| Balance in favour | Does not raise the available limit |
| `CuentaContable.FechaCorte` | Kept; a card with data uses `DiaCorte` |

### Verification

- 352 API tests and 53 web tests pass. Live check on PostgreSQL, and the screen with Playwright (`BASIC_TESTS.md`, section 2).

### Pending

- Mobile does not show the card data. It does not lose it either: it has its own endpoint.

---

## 2026-12-17 — HU-0004: transfers between own accounts

**Branch:** `feat/cuentas-web-y-catalogo` · **Status:** committed · **Issue:** #4 · **ADR:** [0015](adr/0015-transfers-between-accounts.md)

### What was done

- API: `POST api/Transferencia` creates the two linked notes; correcting or deleting either one (`api/Nota/{id}`) changes both and both balances. Migration `Transferencias`.
- Web: "Transferir" in the account detail; the list names the other account.
- Mobile: transfer screen, and notes of a transfer marked as such.

### Ambiguous points

| Point | Taken |
|-------|-------|
| What "corregir una afecta a ambas" covers | Value, date and comment. Category and concept are of each note |
| Changing the type of one side | Rejected: it would no longer be a transfer. Delete it and make the opposite one |
| Accounts in different currencies | Rejected: CA-01 asks for the same value |
| Category of a transfer | None on create; it can be added by correcting a note |

### Verification

- 322 API tests, 48 web tests and 61 client tests pass.
- Migration applied on a PostgreSQL database with notes. Live smoke test of the client, with a card payment and its deletion.
- Web screens with Playwright (`BASIC_TESTS.md`, section 2).

### Where the work stopped

The four stories of the session (HU-0011, HU-0010, HU-0003, HU-0004) are complete and committed on `feat/cuentas-web-y-catalogo`, not pushed. Issues are still open.

### Pending

- Run the mobile screens on an emulator or device.
- SQL Server still has no migrations.

---

## 2026-12-17 — HU-0003: categories and concepts

**Branch:** `feat/cuentas-web-y-catalogo` · **Status:** committed · **Issue:** #3 · **ADR:** [0014](adr/0014-categories-and-concepts.md)

### What was done

- API: `api/Categoria` and `api/Concepto` (list, create, rename, `activar`/`desactivar`, delete); optional `categoriaId` and `conceptoId` on notes; six initial categories at registration. Migration `CategoriasYConceptos` (new columns are nullable, existing notes are not touched).
- Web: `/categorias` screen; category and concept in the movement form and in the list of movements.
- Mobile: category and concept in the note form and in the account detail. It had to send them: a `PUT` without them would have cleared what was chosen on the web.

### Ambiguous points

| Point | Taken |
|-------|-------|
| Can a note have a category without a concept? | Yes. Both are optional, and the initial categories have no concepts |
| CA-03 speaks of categories; what about concepts? | Same rule: with notes, only deactivated |
| Deleting a category without notes that has concepts | Its concepts are deleted with it |
| Users registered before | They do not receive the initial set (CA-04 says "al registrarme") |

### Verification

- 311 API tests, 46 web tests and 60 client tests pass.
- Migration applied on a PostgreSQL database with notes: they stay, without category. Live smoke test of the client against that API.
- Web screens with Playwright (`BASIC_TESTS.md`, section 2).

### Pending

- Mobile: a screen to manage categories. The mobile screens are only type-checked, not run on a device.

---

## 2026-12-17 — HU-0010: web screens for accounts and movements

**Branch:** `feat/cuentas-web-y-catalogo` · **Status:** committed · **Issue:** #10

### Decisions

| Topic | Decision |
|-------|----------|
| Screens | `/login`, `/register`, `/cuentas` (accounts with balance, by holder), `/cuentas/:name` (detail, movements newest first, forms, recalculate), `/nueva-cuenta`, `/titulares`. The Angular starter page is gone |
| Ids (CA-03) | Also kept out of the address bar, which the user sees: an account is addressed by its name (`slugsDeCuentas`). Equal names get a suffix in creation order. The cost: the detail reads the account list first, and renaming an account changes its address |
| Session | Token in `sessionStorage`: survives a reload, ends with the tab. A 401 on a call with token, or an expired token, goes to sign in and returns to the page afterwards |
| Movements | Corrected and created in the detail page, without an address of their own |
| Financial entity | `<select>` grouped by type, required, nothing preselected. Completes CA-03 of HU-0011 |
| Errors | The API's messages are shown (`Mensaje`, `Validations`), except 404, whose text carries the id |
| Amounts | Always with two decimals: `Intl` rounds COP to whole pesos by default |
| Registration | Now shows the API's messages (known gap in `BASIC_TESTS.md`), asks for a password of 10–20 characters like the API (it said 8) and ends at sign in |

### Verification

- 38 unit tests pass (`npx ng test --watch=false`); production build without warnings.
- Playwright against the API on PostgreSQL: see `BASIC_TESTS.md`, section 2.

### Pending

- The list does not add up balances: accounts may have different currencies.
- No pagination of movements (neither does the API).

---

## 2026-12-17 — HU-0011: catalog of financial entities

**Branch:** `feat/cuentas-web-y-catalogo` · **Status:** committed · **Issue:** #11

### Decisions

See [ADR-0013](adr/0013-financial-institutions-catalog.md).

| Topic | Decision |
|-------|----------|
| Catalog | Global and read-only: 16 banks, 5 digital wallets, cash and "Otra entidad", seeded with fixed ids. `GET api/EntidadFinanciera` |
| Accounts | `IdEntidadFinanciera` is now a foreign key. An id that is not in the catalog answers 404 (create, or update when it changes) |
| Migration | `CatalogoDeEntidadesFinancieras`: accounts with an unknown id become "Otra entidad", which keeps the id the mobile app used to send |
| Name | Clients resolve it from the catalog; the account DTO does not change |
| InMemory | Startup calls `EnsureCreated`, otherwise the catalog would be empty |

### Built

- API: model, read-only port and repository, service, query, controller, migration. Clients: `EntidadFinanciera` in `core`, its repository in `api-client`, and in the mobile app the list in the account form (required, nothing preselected) and the name in the account detail.

### Verification

- 285 .NET tests pass (Domain 133, Data.EfCore 68, Application 32, Api 52). Clients: typecheck, lint and 59 tests pass.
- Migration run on a throwaway PostgreSQL 17 with two old accounts (placeholder id and a made-up id): both end as "Otra entidad".
- `smoke.live.spec.ts`, now using the catalog, passes against the API on PostgreSQL and on InMemory.

### Pending

- ~~CA-03, web: the Angular account form arrives with HU-0010.~~ → done, entry above.
- The mobile screens were type-checked, not run on a device.

---

## 2026-12-11 — CORS only allows the configured origins

**Branch:** `main` · **Status:** committed

### Context

`AddPosBuildWebApiCorsPolicies` called `UseCors` with `AllowAnyOrigin` and then one `UseCors(name)` per policy. The first CORS middleware answers every preflight, so any site could call the API from a browser (`Access-Control-Allow-Origin: *`) and the configured policies never applied.

### Decisions

| Topic | Decision |
|-------|----------|
| Pipeline | A single `UseCors()`; `OriginCorsPolicyProvider` picks the policy whose origin matches the request's `Origin`. Another origin gets no CORS headers and the browser blocks it. Without `AllowCors` no cross-origin call is allowed (the UI goes through its nginx or dev-server proxy, same origin) |
| Policy | Exact origin (a `*` in `AllowCors:{i}:Origin` stops startup with `ConfigurationException`), configured methods or any, any header. No `AllowCredentials`: the clients send the JWT in `Authorization`, not in cookies |
| Startup | Policies are built when services are registered, so a bad entry fails at startup |
| Naming | `Sdk/Settings/CorsOptions` renamed to `CorsPolicySettings`: ASP.NET Core has its own `CorsOptions` in `Microsoft.AspNetCore.Cors.Infrastructure`, and the clash needed an alias. Configuration keys don't change (binding uses the `AllowCors` property) |

### Verification

- 277 tests pass; `CorsPolicyTests` runs the real middleware: allowed origin → 204 with its headers, unknown origin or no policy → no `Access-Control-Allow-Origin`, only configured methods listed, wildcard or missing origin → `ConfigurationException`.
- Docker: preflight from `http://localhost:4200` → 204 with `Access-Control-Allow-Origin: http://localhost:4200`; from `https://evil.example` → no CORS headers (401 from the auth fallback).

---

## 2026-12-10 — Settings keep unconfigured keys `null`

**Branch:** `main` · **Status:** committed

### Decisions

| Topic | Decision |
|-------|----------|
| Classes | `AppSettings`, `AuthOptions`, `CorsOptions` and `DbConnection` have no constructor defaults: a key that is not configured stays `null` (same rule as the 2026-12-10 `null` entry) |
| Reading | Code that needs a setting reads it with `RequiredSetting.Get` (blank text counts as missing), `AppSettings.GetMainConnection` or `GetAuthOptions`, which throw `ConfigurationException` naming the key: `Setting 'AuthOptions:Issuer' is required.` |
| JWT | `JwtTokenProvider` validates issuer, audience, lifetime and signing key once and keeps the validated values; `SigningKey ?? string.Empty` is gone |
| CORS | Policies are checked at startup, outside the lazy `AddCors` callback (which only runs on the first request), and registered by `Name`: they were registered by `Origin` and applied by `Name`, so the named policy was never found. No `AllowCors` section means no policies |
| Migrations | Run on the main connection (`MainDbConnectionName`) instead of the first entry of `DbConnections` |

### Verification

- `dotnet test`: 270 pass (new `AppSettingsTests`, `JwtTokenProviderTests` with null options).
- Docker: the API starts with the compose settings and the CORS preflight answers 204; `docker compose run` with an empty `AuthOptions__Issuer` or `MainDbConnectionName` stops with a `ConfigurationException` naming the key.

### Pending

- ~~`AddPosBuildWebApiCorsPolicies` first calls `UseCors` with `AllowAnyOrigin`~~: fixed, see the CORS entry above.
- `AuthOptions.Roles` is unused (no roles, ADR-0008); it could be removed.

---

## 2026-12-10 — `null` means "no value"

**Branch:** `main` · **Status:** committed

### Decisions

| Topic | Decision |
|-------|----------|
| Absence | `null` is the only way to say "no value", in requests, models, database and responses. No `""`/`Guid.Empty`/`0` defaults to silence `CS8618` |
| Input | `Datos<Model>` records (inherited by the create/update commands), `UsuarioDto` and `IniciarSesionCommand` have every field nullable. Validators report missing fields; the domain validates them again (`DatoRequerido`) |
| Output | `<Model>Dto` are separate, sealed records: `required` for what is always present, `T?` for what is optional |
| Domain | Create constructors and `Actualizar` take nullable parameters. Optional text is stored as `null`; blank input becomes `null` (`TrimToNull`). `Validated.Required` reads validated values without `!` |
| Database | Migration `OpcionalesComoNull`: `Personas.SegundoNombre`/`SegundoApellido` and `CuentasContables.Observacion` become nullable, and existing `''` become NULL |

### Why

A missing enum or number in a request silently became a valid value: an account without `moneda` was created in USD (enum value 0), and `saldo` defaulted to 0. Now each missing field is a 400 that names it.

### Verification

- `dotnet test`: 261 pass. A full rebuild no longer shows `CS8618`.
- Against Docker: the migration converted the existing rows; a person without optional names returns `null` for them; an account without `tipo`/`moneda`/`saldo` returns 400 listing the three.
- `finance-app-clients`: `typecheck` and `test` pass. Models use `string | null`; forms send `null` for blank optional fields (`textoOpcional`).

### Pending

- `Guid.Empty` still means "not assigned yet" for model ids before persistence.

---

## 2026-12-10 — XML documentation required in `src/`

**Branch:** `main` · **Status:** committed

### Decisions

| Topic | Decision |
|-------|----------|
| Rule | Every public type and member in `src/` has a `/// <summary>` (English, what it means or guarantees), or `/// <inheritdoc />` when it implements or overrides a documented member |
| Enforcement | `Directory.Build.props` makes `CS1591` an error for every project except `*.XUnit`, which suppress it (they still generate the XML file, ReferenceTrimmer needs it) |
| Dead code | Removed instead of documented: `Infrastructure/Constants.cs`, `Sdk/Settings/AuthResponse.cs` and `Sdk/Settings/Environments.cs` (nothing used them). The constants of `MSSQLDbContextFactory` became private |

### Verification

- A full rebuild has no `CS1591` left (it used to show about 290 warnings); 257 tests pass.

---

## 2026-12-10 — Tests for `ExceptionMiddleware`

**Branch:** `main` · **Status:** committed

### Built

- `ExceptionMiddlewareTests` (10 tests in `Finance.Api.XUnit/Infrastructure`): each exception type maps to its status code (validation → 400, `NotFoundException` → 404 even though it derives from `ValidationException`, `ConflictException` → 409, `UnauthorizedException` → 401, anything else → 500), and a 500 never returns the exception's message.
- `Finance.Infrastructure` exposes its internals to `Finance.Api.XUnit` (`InternalsVisibleTo`); the test project references the ASP.NET Core framework, FluentValidation and `Logging.Abstractions` itself.

### Verification

- 257 tests pass (Api 36).

---

## 2026-12-10 — pgAdmin in the compose file

**Branch:** `main` · **Status:** committed

### Decisions

| Topic | Decision |
|-------|----------|
| Service | `finance.pgadmin` (`dpage/pgadmin4:9`) next to PostgreSQL, on <http://localhost:5050>, published on `127.0.0.1` only |
| Login | Desktop mode: no pgAdmin login, which is why the port is not exposed to the network |
| Server | "Finance (compose)" comes from `docker/pgadmin/servers.json`; the entrypoint fills the user and writes a pgpass from `POSTGRES_*` on every start, so it connects without asking for the password |
| SQL Server | `docker-compose.mssql.yml` puts pgAdmin under a profile nobody activates, so it does not start with SQL Server |

### Verification

- `docker compose up -d`: pgAdmin starts after the database is healthy and opens the `Finance` database without a password prompt.

---

## 2026-12-06 — Mobile client with React Native + Expo

**Branch:** `main` · **Status:** committed (`48de3d5`, `aab9e09`)

### Decisions

See [ADR-0012](adr/0012-mobile-clients-react-native-expo.md).

| Topic | Decision |
|-------|----------|
| Stack | React Native + Expo (Expo Router), Android first, like `gafete-system` |
| Two systems | Connected app (`apps/mobile`, API + auth, later also a React web app) and a future all-in-one app (`apps/mobile-local`: one user, no auth, local database and logic). Separate apps, not a mode |
| Packages | `core` (models, errors; no auth/RN/DOM), `api-client` (HTTP, token, repository interfaces). Rules are not re-implemented in TypeScript in this phase |

### Built

- `packages/core` (models, errors), `packages/api-client` (HTTP client, repository interfaces, adapters), `packages/architecture` (package-boundary tests) and `apps/mobile` (Expo SDK 58, Expo Router, TanStack Query, `expo-secure-store`): sign in/register, persons, accounts, notes, recalculate balance. No custom Metro config was needed: Expo resolves npm workspaces by itself.
- TypeScript moved to `~6.0.3` (what Expo 58 uses). ESLint + Prettier (tabs) at the workspace root.

### Verification

- `npm run typecheck`, `npm run lint`, `npm test` (core 5, api-client 20, architecture 11, mobile 19) and `npm run format:check` pass from `finance-app-clients/`; `npx expo export --platform android` bundles. Not yet run on a device or emulator against the API.

### Pending

- Run the app on Android (Expo Go) against `docker compose up -d --build` and walk the flow of the verification section of the plan.
- ~~`idEntidadFinanciera` is required by the API but there is no catalog of financial entities: the app sends a fixed placeholder id. Needs an entities endpoint.~~ → done on 2026-12-17 (ADR-0013).
- `npm audit` reports 3 moderate findings (`minimatch` through Expo's build tooling); the only fix offered is a breaking downgrade of `expo`, so it is left as is.
- All-in-one app: `expo-sqlite`, local business rules in TypeScript, decimal-safe money arithmetic.
- Generate API types from Swagger (`openapi-typescript`).

---

## 2026-12-03 — Balance recalculation and whole-app Docker

**Branch:** `feat/cuentas-notas-crud` · **Status:** committed (`e0e2cb5`, `5f891e8`)

### Decisions

| Topic | Decision |
|-------|----------|
| Balance concurrency | No concurrency token for now. Instead, a repeatable "recalculate balance" action: `POST api/Cuenta/{id}/recalcular-saldo` sets `Saldo = SaldoInicial + Σ notes` and stores it. New `CuentaContable.SaldoInicial` (opening balance, set on create, never changes); the sum is computed by the database (`SumarMovimientosAsync`). The result is applied even if it breaks the asset rule: the notes are the truth |
| Migration | `SaldoInicialDeCuenta` adds the column and back-fills existing accounts with `Saldo − Σ notes`, so recalculating does not change them |
| Docker | `docker-compose.yml` and `docker-compose.mssql.yml` moved to the repository root; the override was merged into the base file. New UI container (`finance-app-ui/Dockerfile`: Node 24 build + unprivileged nginx that proxies `/api/` to the API). See ADR-0011 |
| Visual Studio | Removed `docker-compose.dcproj` (and its solution entry), the compose `launchSettings.json`, the "Docker" launch profile, `DockerComposeProjectPath`/`DockerfileContext`, the Containers.Tools package and the `.dcproj` block in `Directory.Build.props` |
| Docs | `README_DOCKER.md` moved to the root and translated to English; `.env` added to `.gitignore` |

### Verification

- 247 tests pass (new: opening balance kept, recalculation in the model, recalculation over EF with a balance forced to drift, another user's account → 404).
- `docker compose up -d --build` from the root: the three containers start, migrations applied; end-to-end through the UI container's proxy (see the 2026-12-03 entry below for the API scenario).

### Pending

- ~~A UI button for "recalcular saldo" (the UI has no account screens yet).~~ → done on 2026-12-17 (HU-0010).
- If lost updates become frequent, add the concurrency token (`xmin` on PostgreSQL) in addition to the recalculation.

---

## 2026-12-03 — Authentication, authorization and HU-0002 (accounts and movements)

**Branch:** `feat/cuentas-notas-crud` · **Status:** committed (`c638d39`, together with the 2026-11-30 work)

### Context

The minimum deliverable needs sign in, per-user data and dated movements. There was no login, no endpoint required a token (`UseAuthentication` was missing), `Usuario` was not linked to the data, passwords were an unsalted SHA-256, and every account type used the asset balance rule. Scope fixed in `docs/stories/HU-0002.md`.

### Decisions

| Topic | Decision |
|-------|----------|
| Auth | `POST api/Auth/login` → JWT HS256 (`sub` = user id). Fallback policy: every endpoint needs a token except register and login. No roles. `GET api/User/me`. See ADR-0008 |
| Ownership | `Persona.UsuarioId` (FK `Restrict`). Services receive the user id from `ICurrentUserProvider` via the handlers; repositories filter by owner (`IRepositorioPorUsuario<T>`). Another user's data answers 404 |
| Passwords | PBKDF2-HMAC-SHA256, random salt, 600,000 iterations, self-describing format in `varchar(128)`. Same 401 message for every failed login; timing equalized for unknown users |
| User names | Cannot contain `@`, so a login identifier is unambiguously an email or a user name |
| Account types | Evaluated tag vs class/table per type: kept **one class + type tag**, rules in `TipoCuentaReglas`. Liabilities (`Credito`, `Deuda`) may go negative; assets (`Debito`, `Inversion`, new `Billetera`) may not. See ADR-0009 |
| Notes | Required `Fecha` (`DateOnly`); lists newest first; index `(CuentaId, Fecha)` |
| Ids | Backend-generated time-ordered UUIDs (UUIDv7 with Npgsql 9), no DB auto-increment; never shown in the UI. See ADR-0010 |
| Packages | `Microsoft.IdentityModel.*` pinned to 8.14.0; `Microsoft.OpenApi` referenced by `Finance.Api` for the Swagger bearer scheme |
| Migration | `AutenticacionPropiedadYFechaDeNota` (PostgreSQL). SQL Server and Dapper stay as open options without migrations |

### Verification

- Build without new warnings. 240 tests pass (Domain 126, Data.EfCore 59, Application 29, Api 26). New: account type rules, note date, owner isolation over the EF repositories, authentication service, login handler, PBKDF2 hasher, JWT issue/validate (expired, wrong key, bad options).
- API over HTTP, with InMemory and with a throwaway PostgreSQL 17 (all three migrations applied from scratch): 401 without/with a bad token, register 201/409, login 200/401/400, `me`, accounts and notes CRUD, credit card going to −150, asset rejecting overdraft (400), type change with debt rejected (400), another user gets 404 on every read/write and an empty list, delete 409/204. Stored hashes `pbkdf2-sha256.600000…` (90 chars); ids are UUIDv7.

### Pending

- Existing development databases must be recreated (`docker compose down -v`): old persons have no owner and old users have a SHA-256 hash.
- ~~UI: login screen, token storage/interceptor, accounts and notes screens (ids hidden).~~ → done on 2026-12-17 (HU-0010).
- Concurrency on the account balance: covered by the recalculation action (entry above).
- No refresh token or revocation; a token lives until `ExpireTimeSpan`. No rate limiting on login.
- ~~`IdEntidadFinanciera` is still a free Guid~~ (done on 2026-12-17, ADR-0013); credit-card data (limit, due date) waits for a later story (ADR-0009 describes how to add it).
- `assets/api-assets/appsettings*.json` still have the wrong shape for `dotnet run` (see CLAUDE.md).

---

## 2026-11-30 — CRUD for people, accounts and notes

**Branch:** `feat/cuentas-notas-crud` (from `docs/readme`) · **Status:** committed (`c638d39`)

### Context

Only `POST api/User` worked. `CuentaController`, `NotaController` and `PersonaController` were commented out, the account and note handlers existed only for create, and a note did not touch the account balance.

### Decisions

| Topic | Decision |
|-------|----------|
| Balance | Set when the account is created; afterwards it only changes through notes. Credit adds, debit subtracts (bank-statement convention). `Saldo` leaves `CuentaContable.Actualizar` and `PARA_MODIFICAR` |
| Note ↔ balance | `NotaContableService` changes the note and the balance in one `SaveChangesAsync`. A movement that leaves the balance below 0 is rejected (400) |
| Amounts | `NotaContable.Valor` goes from `float` to `decimal(18,2)` (migration `NotaContableValorDecimal`). The domain rejects more than 2 decimals |
| Deletes | Account with notes or person with accounts → `ConflictException` (409). No cascade: the history must be deleted explicitly |
| Services | `PersonaService`, `CuentaContableService`, `NotaContableService` behind `I…Service` ports (replace `RegistrarCuentaContableService`/`RegistrarNotaService`). They load, call `Actualizar` and store |
| HTTP errors | `ExceptionMiddleware`: `NotFoundException` → 404, `ConflictException` → 409, JSON content type. Duplicate user/email now 409 instead of 500 |
| `Observacion` | Optional in `CuentaContableDto` (`string?`): the non-nullable string made ASP.NET reject accounts without it |

### Verification

- Build without new warnings. 188 tests pass (Domain 110, Data.EfCore 45, Application 22, Api 11). New: balance movements, service integration tests over the EF repositories (InMemory), validation rules, update handler.
- API with InMemory: full flow over HTTPS (create person/account/notes, correct and delete notes, balance 100 → 150 → 80 → 100, 400/404/409 cases, duplicate user 409).

### Pending

- ~~Concurrency: two simultaneous notes on the same account can lose a balance update. Needs a concurrency token (`xmin` in PostgreSQL, `rowversion` in SQL Server).~~ → superseded, the recalculation repairs a drifted balance; the token stays as an option in the 2026-12-03 entry.
- ~~Authorization: the endpoints have no `[Authorize]` and `Usuario` is not linked to `Persona`, so anyone can read or change any account.~~ → done on 2026-12-03 (ADR-0008).
- ~~Account type semantics: `Credito`/`Deuda` accounts use the same rule as `Debito` (balance ≥ 0). If their balance should represent debt, the sign rule must depend on `TipoCuenta`.~~ → done, `TipoCuentaReglas.AdmiteSaldoNegativo` (ADR-0009).
- ~~Notes have no date; a statement or period report needs one.~~ → done, `NotaContable.Fecha` is required.
- ~~`IdEntidadFinanciera` is a free Guid: there is no financial-entity model yet.~~ → done on 2026-12-17 (ADR-0013).
- SQL Server migrations are still missing (the `Valor` change too).

---

## 2026-11-29 — PostgreSQL provider

**Branch:** `feat/postgresql` (from `refactor/refactor`) · **Status:** not committed

### Context

`DbType.PostgreSql` existed, but it threw an exception at startup. The EF layer already had the whole model in `ContextoPrincialEf`, and the configurations had no SQL specific to SQL Server. Two things of the model were in the way: `FechaCorte` (`DateTime`, which Npgsql rejects if it is not UTC) and the uniqueness of user name and email, which is case-sensitive on PostgreSQL.

### Decisions

| Topic | Decision |
|------|----------|
| Layer | New project `Finance.Data.EfCore.PostgreSql` (→ `Finance.Data.EfCore`), like MSSQL and InMemory. It uses Npgsql 9.0.4. See ADR-0007 |
| `FechaCorte` | Becomes `DateOnly` in every layer: it is only a date. It is stored as `date` in both engines |
| User name and email | The domain normalizes them to lower case (`Usuario.NormalizarIdentificador`), so uniqueness does not depend on the collation |
| Migrations | `InitialCreate` in the PostgreSQL project. `PostgreSqlModelTests` fails if a migration is missing |
| Docker | PostgreSQL 17 by default. SQL Server moves to `docker-compose.mssql.yml`. See `finance-app-api/README_DOCKER.md` |

### Verification

- Build without errors or new warnings. 157 tests pass (Domain 98, Data.EfCore 33, Application 15, Api 11).
- `docker compose up --build`: the API applied `InitialCreate`. `POST /api/User` with `AnaPerez` / `Ana@Example.COM` stored `anaperez` / `ana@example.com`, and a second registration with `anaperez` was rejected.

### Pending

- Migrations for SQL Server (and Dapper): their database is still empty.
- ~~A duplicate registration answers 500 instead of 4xx (`InvalidOperationException` in `UsuarioService`).~~ → solved, `ConflictException` (409).
- ~~`NotaContable.Valor` is `float` (`real` on PostgreSQL). `decimal` would be better for amounts.~~ → solved, it is now `decimal`.

---

## 2026-11-29 — Integration of the old refactor (`refactor/refactor-old`)

**Branch:** `refactor/refactor` (formerly `refactor/inline-sdk`) · **Status:** not committed

### Context

The branches `refactor/refactor` and `refactor/refactor-old` only share the first commit, because the history was rewritten. Of the 33 commits of the old one, 22 have an exact equivalent. The other 11 were compared by content. The code (DI, infrastructure ports, patched AutoMapper, removal of `Gbso`) was already integrated or superseded. Docker, the ADRs and the model diagram were missing.

### Decisions

| Topic | Decision |
|------|----------|
| Docker | Redone on the current structure: .NET 8 images, context `finance-app-api/`, SQL Server 2022 instead of PostgreSQL (which is not supported) and configuration through environment variables. See ADR-0003 and `finance-app-api/README_DOCKER.md` |
| Docker host | Docker Engine in WSL (Ubuntu), not Docker Desktop |
| ADRs | The Docker ones (old 0001–0005) are condensed in 0003. The old 0006–0008 become 0004–0006, rewritten for the current code, because they described classes that no longer exist |
| Diagram | `docs/diagrams/domain/DomainModel.mmd` is recovered and updated (Guid ids, `Email`, `Actualizar`, `Activar`/`Desactivar`). The outdated `.drawio` is not brought over |
| Not brought over | `AGENTS.md`, `GEMINI.md`, `.opencode/skills`, the old `README_DOCKER.md`/`DOCKER_UPGRADE_SUMMARY.md` and the local NuGet feed (it only served Clean.Sdk) |

### Pending

- ~~Create the first EF migration: without it, the Docker database stays empty.~~ → solved, `InitialCreate` (PostgreSQL).

---

## 2026-11-26 — Integration of Clean.Sdk into Finance API

**Branch:** `refactor/inline-sdk` (repo `finance-app`) · **Status:** not committed

### Context

The `Clean.Sdk` SDK was born to share code and good practices between projects. Keeping it centralized and up to date turned out to be too expensive. Besides, with today's AI tools there is no need to centralize any more. It was decided to move to `finance-app-api` all the SDK code that the API uses, and to stop consuming it as a NuGet package.

### Decisions

| Topic | Decision |
|------|----------|
| Namespaces | `Clean.Sdk.*` → `Finance.*`, fixing spelling mistakes on the way |
| Scope | Only what the API uses is brought over; what is obsolete or unused is dropped |
| SDK tests | Those that cover code that still exists are migrated |
| AutoMapper | `[MapperProfile]` is removed; profiles are registered by scanning the assembly (`cfg.AddMaps`) |
| Service registration | A `[Service]` is registered as a concrete class, and also as `I{Class}` if that interface exists. A `[Repository]` still needs an interface |

### Progress

**Moved code** (each SDK project to its equivalent)

| SDK | Target | Content |
|-----|---------|-----------|
| `Clean.Sdk.Domain` | `Finance.Domain` | Exceptions (`AppException`, `NotFoundException`, `ValidationException`, `InvalidArgumentException`), `ValidationSet` and extensions, ports (`IRepository<T>`, `ILoggerService`, `IDateTimeProvider`), `Service`, attributes, helpers, `Messages.resx` |
| `Clean.Sdk.Data` | `Finance.Data` | `IDomainEntity`, `IAuditableEntity` |
| `Clean.Sdk.Data.EfCore` | `Finance.Data.EfCore` | `EfRepository<TModel, TEntity, TContext>`, `IEfDbContext` |
| `Clean.Sdk.Infrastructure` | `Finance.Infrastructure` | `AppSettingExtension` (merged with the one of Finance), `ServiceExtension`, `LazyLoadingExtension`, `AssemblyTypeHelper`, `ConfigurationException` |

**Dropped because nothing used it:** `CrudService`, `SaveService`, `UpdateService`, `DeleteService`, `ActionService` and their interfaces, `IService`, `NullException`, `NullOrEmptyException`, `NotAuthorizeException`, `EfDbContext`, `EntityHelper`, `EnumHelper`, `StringEnumConverter`, `StringNullableEnumConverter`, `SdkDomanAssemblyHelper`. They are still available in the history of the `Clean.Sdk` repo.

**Renamed:** `AppExeption` → `AppException`, `SdkInfrastructureAssembly` → `AssemblyTypeHelper`, `dbConecction` → `dbConnection`, `secctionName` → `sectionName`, `AddConfiguratonSources` → `AddConfigurationSources`, `NotFoundExcepton` → `NotFoundException` (resource key), `localTimeZone` → `LocalTimeZone`, `NotaRepository` → `NotaContableRepository`. The namespace `Viaje.PostVenta.Infrastructure.Extensions`, copied from another project, became `Finance.Infrastructure.Extensions`.

**Build and packages**
- The `PackageReference` items to `Clean.Sdk.*`, the `DebugWithCore` configuration, `Directory.Build.targets` and the `LocalFeed` feed of `nuget.config` were removed.
- `PrivateAssets="all"` was removed from the runtime packages in `src/`. Before, EF Core, JwtBearer, Dapper, etc. did not reach the output of `Finance.Api`. Only EF Design/Tools and the container tools stay private.
- `Moq` and `Moq.EntityFrameworkCore` were added to `Directory.Packages.props`.

**Fixes of earlier problems**
- `Finance.Application` did not compile (21 errors): `using Finance.Domain.Recursos` pointed to a folder that had been renamed, an `internal` resource of Domain was used and `using FluentValidation` was missing. Application now uses its own `RecursosDeReglasDeValidacionDeAplicacion`.
- The path to `assets/api-assets` in `Finance.Infrastructure.csproj` was broken since the code moved to `src/`.
- `CuentaContableMapProfile` and `NotaContableMapProfile` were never registered because they lacked the attribute. Besides, `NotaContableMapProfile` had a `protected` constructor.
- `CuentaContableRepository` and `PersonaRepository` had no `[Repository]`.
- Nobody implemented `ILoggerService` or `IDateTimeProvider`. `LoggerService` and `DateTimeProvider` were created in `Finance.Infrastructure/Providers/`, with `ProviderExtension.AddProviders()` (which also registers `IHasherProvider`).

**Tests**
- New projects: `tests/Finance.Domain.XUnit` (validations and model, 67 tests) and `tests/Finance.Data.EfCore.XUnit` (`EfRepository`, 6 tests). Both were added to `finance-app-api.sln`.
- The tests of services and enum converters were not migrated, because that code was dropped.

**Documentation:** the `README.md` of the API and the `CLAUDE.md` of the workspace were updated.

### Verification

- `dotnet build finance-app-api.sln` in Debug and Release: 0 errors.
- `dotnet test finance-app-api.sln`: 75 tests pass (Domain 67, Data.EfCore 6, Application 2). `Finance.Api.XUnit` has no tests.
- API started with InMemory, with the configuration in environment variables: Swagger answers 200. Attribute-based DI, MediatR, FluentValidation with the `.resx` messages and AutoMapper resolve correctly.

### Pending

1. **Startup configuration.** `AppSettings` expects `MainDbConnectionName`, `DbConnections:{name}:{DbType,ConnectionString}`, `AuthOptions` and `AllowCors`. But the `assets/api-assets/appsettings*.json` files use another shape (`DbType`, `ConnectionStrings`) and nobody loads them (the `FILE_CONFIGURATION_PATH` constants are not used). That is why `dotnet run` fails with `Connection "" not found`.
2. ~~**`POST /api/User` fails.** `UsuarioMProfile` cannot build `Usuario`, which has no parameterless constructor.~~ → solved, `RegistrarUsuarioCommandHandler` builds the model.
3. ~~**Validation errors answer 500 instead of 400.** `ExceptionMiddleware` is not registered in `Program.cs`.~~ → solved, it is registered in `WebApiPosBuild`.
4. ~~**The validation of accounts applies no rule.** `RegistrarCuentaContableCommandHandler` uses the rule set `PARA_CREAR`, but `CuentaContableValidationRules` defines none.~~ → solved, the rule set is now defined.
5. ~~**`finance-app-api.slnx` is empty.** `finance-app-api.sln` must be used.~~ → solved, it is the only solution (the `.sln` was removed).
6. ~~**The root workspace still points to the SDK.** `finance-app-with-sdk.slnx`, `build.ps1`/`build.sh` and `.vscode/tasks.json` still refer to `Clean.Sdk` or old paths.~~ → no longer applies, that workspace is abandoned.
7. **Decide what to do with the `Clean.Sdk` repo** (archive or delete it). The API no longer depends on it.
8. ~~**Commit the branch `refactor/inline-sdk`.**~~ → solved, integrated in `main`.
