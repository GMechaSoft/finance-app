# Basic manual tests

Run on 2026-12-06 against the stack started with `docker compose up -d --build` (UI :4200, API :8080, PostgreSQL :5432). Not part of the automated suites.

## 1. API flow through the `api-client` (live smoke test)

Command, from `finance-app-clients/packages/api-client`:

```bash
LIVE_API_URL=http://localhost:8080 npx vitest run src/smoke.live.spec.ts
```

Without `LIVE_API_URL` the test is skipped, so `npm test` stays offline.

| # | Step | Expected | Result |
|---|------|----------|--------|
| 1 | Register a new user (`POST api/User`) | 201 | Pass |
| 2 | Login with the user name (`POST api/Auth/login`) | JWT + profile | Pass |
| 3 | `GET api/User/me` | Same user name | Pass |
| 4 | Create a person | Person with id | Pass |
| 5 | Create an asset account with opening balance 100 | `initialBalance` = 100 | Pass |
| 6 | Debit note of 500 | 400 → `ValidationError` | Pass |
| 7 | Credit note of 50, then recalculate balance | `balance` = 150 | Pass |
| 8 | List the account notes | 1 note | Pass |
| 9 | Delete the account that has notes | 409 → `ConflictError` | Pass |

Since 2026-12-17 the test takes `financialInstitutionId` from the catalog (`GET api/FinancialInstitution`).

Since 2026-12-20 (HU-0027, ADR-0021) an account has no opening balance: step 5 expects `balance` = 0 and the test registers the 100 as a credit note, so step 8 lists 2 notes. Run again on that date against the API with an in-memory database: Pass.

Since 2026-12-20 (ADR-0012, section 4) this test no longer exists: it left with `finance-app-clients/`.

## 2. Angular UI (`finance-app-ui`, Playwright)

The only route is `/register`; `/` redirects to it. `app.html` still contains the Angular starter template and the `<router-outlet />` is at its end, so the form renders **below** the starter content (scroll down).

| # | Step | Expected | Result |
|---|------|----------|--------|
| 1 | Open `http://localhost:4200` | Redirect to `/register`, form rendered, submit disabled | Pass |
| 2 | Fill invalid values (`A1`, `ab`, `noemail`, `abc` / `xyz`) and tab out | Inline messages for name pattern, user name length, email format, password length and pattern, mismatch | Pass |
| 3 | Fill valid values and submit | `POST /api/user` → 201, success message, button back to "Registrarse" | Fail before the fix, **Pass** after |
| 4 | Submit the same user again | 409, error message shown, button re-enabled | Pass (after the fix) |

### Defect found and fixed: the register form stayed on "Registrando..."

The request returned `201 Created`, but the button kept "Registrando..." and the success message never appeared. Cause: `Register` is `OnPush` and the app has no zone-based change detection, so `isSubmitting`, `serverError` and `successMessage` were plain fields changed inside the `subscribe` callbacks and nothing re-rendered. Fix: they are now signals (`register.ts`, `register.html`). Verified after rebuilding the `finance.ui` container.

Known gap: the 409 message shown is the component's fallback text, because it reads `err.error.message` while the API sends PascalCase `Message`; for 400 it expects an array while the API sends `{Message, Validations}`. Not changed here.

The user `pwtest1206` was created in the local database by test 3 and `pwtest1206b` by tests 3 and 4 after the fix.

### 2026-12-17: accounts and movements (HU-0010)

Run with Playwright against `ng serve` and the API on a throwaway PostgreSQL 17. The starter template and the known gap described above no longer exist.

| # | Step | Expected | Result |
|---|------|----------|--------|
| 1 | Open `/cuentas` without a session | Sign in page, returns to `/cuentas` afterwards | Pass |
| 2 | Register, then sign in with a wrong and a right password | API message, then the accounts | Pass |
| 3 | Create a holder and three accounts, two with the same name | Balance, institution and type by holder; addresses `ahorros-nomina` and `ahorros-nomina-2` | Pass |
| 4 | Register movements out of date order | Listed newest first, balance updated with cents | Pass |
| 5 | Debit larger than the balance | The API's rule is shown, nothing stored | Pass |
| 6 | Correct and delete a movement | Balance follows | Pass |
| 7 | Recalculate with a right balance, and with one changed by hand in the database | "Ya coincide" / balance restored, the old one shown | Pass |
| 8 | Delete an account with movements | Conflict message | Pass |
| 9 | Rename an account and change its institution | List shows both changes | Pass |
| 10 | Look for UUIDs in the text and address of every page | None | Pass |
| 11 | 390 px wide screen | No horizontal overflow | Pass |
| 12 | Sign out and open `/titulares` | Sign in page | Pass |

### 2026-12-17: categories and concepts (HU-0003)

Same setup; the migration ran on a database that already had movements.

| # | Step | Expected | Result |
|---|------|----------|--------|
| 1 | Register and open `/categorias` | The six initial categories | Pass |
| 2 | Create, rename and delete a category without movements | List follows | Pass |
| 3 | Create a category with a taken name in another case | "Ya existe una categoría con ese nombre" | Pass |
| 4 | Register a movement with category and concept, and one without | Both stored; the first shows "Servicios · Internet" | Pass |
| 5 | Delete a category with movements | Rejected, only deactivation allowed | Pass |
| 6 | Deactivate it and register another movement | Not offered | Pass |
| 7 | Correct the amount of the movement that has it | Keeps its category and concept | Pass |
| 8 | Look for UUIDs; 390 px wide screen | None; no horizontal overflow | Pass |

### 2026-12-17: transfers (HU-0004)

Same setup. Savings with 1,000 and a card with a debt of 300.

| # | Step | Expected | Result |
|---|------|----------|--------|
| 1 | Open "Transferir" | Only the other accounts in the same currency | Pass |
| 2 | Transfer more than the balance | The API's rule is shown, nothing stored | Pass |
| 3 | Pay 120.50 to the card | Savings 879.50, debt 179.50; each side names the other | Pass |
| 4 | Correct it to 200 from the card | Type fixed; debt 100, savings 800, both notes 200 | Pass |
| 5 | Recalculate the balance of savings | "Ya coincide" | Pass |
| 6 | Delete it from savings | Both notes gone, balances 1,000 and -300 | Pass |
| 7 | Look for UUIDs; 390 px wide screen | None; no horizontal overflow | Pass |

### 2026-12-17: credit card data (HU-0005)

| Step | Expected | Result |
|------|----------|--------|
| Open "Tarjeta de crédito" from a card without data | Form, with the day of the account's statement date | OK |
| Save with 28 % as a monthly rate | Rejected with the allowed range; the form stays | OK |
| Save with 2 % MV and 30 % EA | 26.8242 % EA · 2 % MV and 30 % EA · 2.2104 % MV; available limit 700,000 of 1,000,000 with a debt of 300,000 | OK |
| Back to the account | Shows the available limit and the next statement date | OK |
| `PUT` on a savings account (API) | 409 | OK |

### 2026-12-17: purchases in instalments (HU-0006)

Card that closes on the 15th, 2 % for purchases and 2.210445 % for advances.

| Step | Expected | Result |
|------|----------|--------|
| New purchase: 1,200 on 2026-12-05 in 3 instalments | Instalments of 400; interest 8, 16 and 8; "1 de 3" billed, balance 800; the available limit drops 1,200 | OK |
| Tick "Es un avance en efectivo" | The rate changes to the one of advances, and back | OK |
| Advance of 1,200 in one instalment, with filing number (API) | Interest 8.84 | OK |
| Correct it to 6 instalments | "1 de 6", 200 each, interest 68 | OK |
| Delete a purchase | Disappears and the available limit goes back | OK |
| Correct it as a movement of the account | Type locked, with a notice; the API also rejects a credit or an empty comment | OK |

### 2026-12-17: statements and payment (HU-0007)

Card that closes on the 15th and is paid until the 5th, at 2 % a month, with three purchases: 600 in 2 instalments (2026-11-10), 1,200 in 3 (2026-12-05) and 90 in one (2026-12-16). Run on 2026-12-17.

| Step | Expected | Result |
|------|----------|--------|
| "Ver extractos" | Statement of 2026-12-15: instalment 1 of 3 (400 + 8, new) and 2 of 2 (300 + 6); total 714, 302 unpaid from November, payment until 2027-01-05 | OK |
| "Registrar intereses" | The notice goes away and the balance has a debit of 14 | OK |
| "Pagar" with 500 of the 1,016 proposed | Warns that the payment is less than the total: 516 left | OK |
| Pay the rest | Nothing left; the November statement is also paid | OK |
| "Corte siguiente" | Open: 90 (new) and instalment 2 of 3 (400 + 16), 506 | OK |
| Balance of the card | -890: exactly the instalments not billed yet | OK |
| Interest of an open statement, or statement of a savings account (API) | 409 | OK |

## 3. Not covered

- No automated test calls the API over HTTP since the live smoke test was removed.
- The web on the browser of a phone (the only mobile access since the connected mobile app was removed, ADR-0012 section 4) has not been checked by hand.
