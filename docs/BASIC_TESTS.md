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
| 5 | Create an asset account with opening balance 100 | `saldoInicial` = 100 | Pass |
| 6 | Debit note of 500 | 400 → `ValidationError` | Pass |
| 7 | Credit note of 50, then recalculate balance | `saldo` = 150 | Pass |
| 8 | List the account notes | 1 note | Pass |
| 9 | Delete the account that has notes | 409 → `ConflictError` | Pass |

The API accepts the placeholder `idEntidadFinanciera` (`00000000-0000-0000-0000-000000000001`) because there is no catalog of financial entities.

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

Known gap: the 409 message shown is the component's fallback text, because it reads `err.error.message` while the API sends PascalCase `Mensaje`; for 400 it expects an array while the API sends `{Mensaje, Validations}`. Not changed here.

The user `pwtest1206` was created in the local database by test 3 and `pwtest1206b` by tests 3 and 4 after the fix.

## 3. Not covered

- The Expo app (`finance-app-clients/apps/mobile`) has not been run on an emulator or device.
- The UI has no login or accounts screens yet, so only registration could be exercised.
