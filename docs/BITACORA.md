# Bitácora del proyecto

Registro cronológico de avances, decisiones y pendientes. Las entradas más recientes van arriba.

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

See [ADR-0013](adr/0013-financial-entities-catalog.md).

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

## 2026-11-29 — Proveedor PostgreSQL

**Rama:** `feat/postgresql` (desde `refactor/refactor`) · **Estado:** sin commit

### Contexto

`DbType.PostgreSql` existía, pero lanzaba una excepción al arrancar. La capa EF ya tenía todo el modelo en `ContextoPrincialEf`, y las configuraciones no tenían SQL propio de SQL Server. Bloqueaban dos cosas del modelo: `FechaCorte` (`DateTime`, que Npgsql rechaza si no es UTC) y la unicidad de usuario y email, que en PostgreSQL distingue mayúsculas.

### Decisiones

| Tema | Decisión |
|------|----------|
| Capa | Nuevo proyecto `Finance.Data.EfCore.PostgreSql` (→ `Finance.Data.EfCore`), igual que MSSQL e InMemory. Usa Npgsql 9.0.4. Ver ADR-0007 |
| `FechaCorte` | Pasa a `DateOnly` en todas las capas: es solo una fecha. Se guarda como `date` en ambos motores |
| Usuario y email | El dominio los normaliza a minúsculas (`Usuario.NormalizarIdentificador`), así la unicidad no depende de la intercalación |
| Migraciones | `InitialCreate` en el proyecto PostgreSQL. `PostgreSqlModelTests` falla si falta una migración |
| Docker | PostgreSQL 17 por defecto. SQL Server pasa a `docker-compose.mssql.yml`. Ver `finance-app-api/README_DOCKER.md` |

### Verificación

- Build sin errores ni advertencias nuevas. 157 tests correctos (Domain 98, Data.EfCore 33, Application 15, Api 11).
- `docker compose up --build`: la API aplicó `InitialCreate`. `POST /api/User` con `AnaPerez` / `Ana@Example.COM` guardó `anaperez` / `ana@example.com`, y un segundo registro con `anaperez` fue rechazado.

### Pendiente

- Migraciones de SQL Server (y Dapper): su base sigue vacía.
- ~~El registro duplicado responde 500 en lugar de 4xx (`InvalidOperationException` en `UsuarioService`).~~ → resuelto, `ConflictException` (409).
- ~~`NotaContable.Valor` es `float` (`real` en PostgreSQL). Para montos convendría `decimal`.~~ → resuelto, ahora es `decimal`.

---

## 2026-11-29 — Integración de la refactorización vieja (`refactor/refactor-old`)

**Rama:** `refactor/refactor` (antes `refactor/inline-sdk`) · **Estado:** sin commit

### Contexto

Las ramas `refactor/refactor` y `refactor/refactor-old` solo comparten el primer commit, porque se reescribió el historial. De los 33 commits de la vieja, 22 tienen un equivalente exacto. Los 11 restantes se compararon por contenido. El código (DI, puertos de infraestructura, AutoMapper parcheado, quitar `Gbso`) ya estaba integrado o superado. Faltaban Docker, las ADR y el diagrama del modelo.

### Decisiones

| Tema | Decisión |
|------|----------|
| Docker | Se rehace sobre la estructura actual: imágenes .NET 8, contexto `finance-app-api/`, SQL Server 2022 en lugar de PostgreSQL (que no está soportado) y configuración por variables de entorno. Ver ADR-0003 y `finance-app-api/README_DOCKER.md` |
| Host de Docker | Docker Engine en WSL (Ubuntu), no Docker Desktop |
| ADR | Las de Docker (0001–0005 viejas) se condensan en 0003. Las viejas 0006–0008 pasan a 0004–0006, reescritas según el código actual, porque describían clases que ya no existen |
| Diagrama | Se recupera `docs/diagrams/domain/DomainModel.mmd`, actualizado (ids Guid, `Email`, `Actualizar`, `Activar`/`Desactivar`). No se trae el `.drawio` desactualizado |
| No se traen | `AGENTS.md`, `GEMINI.md`, `.opencode/skills`, `README_DOCKER.md`/`DOCKER_UPGRADE_SUMMARY.md` viejos y el feed NuGet local (solo servía para Clean.Sdk) |

### Pendiente

- ~~Crear la primera migración de EF: sin ella, la base de Docker queda vacía.~~ → resuelto, `InitialCreate` (PostgreSQL).

---

## 2026-11-26 — Integración de Clean.Sdk en Finance API

**Rama:** `refactor/inline-sdk` (repo `finance-app`) · **Estado:** sin commit

### Contexto

El SDK `Clean.Sdk` nació para compartir código y buenas prácticas entre proyectos. Mantenerlo centralizado y actualizado resultó demasiado costoso. Además, con las herramientas de IA actuales ya no hace falta centralizar. Se decidió mover a `finance-app-api` todo el código del SDK que la API usa y dejar de consumirlo como paquete NuGet.

### Decisiones

| Tema | Decisión |
|------|----------|
| Namespaces | `Clean.Sdk.*` → `Finance.*`, aprovechando para corregir errores de escritura |
| Alcance | Solo se trae lo que la API usa; lo obsoleto o sin uso se descarta |
| Tests del SDK | Se migran los que cubren código que sigue existiendo |
| AutoMapper | Se elimina `[MapperProfile]`; los perfiles se registran escaneando el ensamblado (`cfg.AddMaps`) |
| Registro de servicios | Un `[Service]` se registra como clase concreta, y también como `I{Clase}` si esa interfaz existe. Un `[Repository]` sigue exigiendo interfaz |

### Avances

**Código movido** (cada proyecto del SDK a su equivalente)

| SDK | Destino | Contenido |
|-----|---------|-----------|
| `Clean.Sdk.Domain` | `Finance.Domain` | Excepciones (`AppException`, `NotFoundException`, `ValidationException`, `InvalidArgumentException`), `ValidationSet` y extensiones, puertos (`IRepository<T>`, `ILoggerService`, `IDateTimeProvider`), `Service`, atributos, helpers, `Messages.resx` |
| `Clean.Sdk.Data` | `Finance.Data` | `IDomainEntity`, `IAuditableEntity` |
| `Clean.Sdk.Data.EfCore` | `Finance.Data.EfCore` | `EfRepository<TModel, TEntity, TContext>`, `IEfDbContext` |
| `Clean.Sdk.Infrastructure` | `Finance.Infrastructure` | `AppSettingExtension` (fusionado con el de Finance), `ServiceExtension`, `LazyLoadingExtension`, `AssemblyTypeHelper`, `ConfigurationException` |

**Descartado por no tener uso:** `CrudService`, `SaveService`, `UpdateService`, `DeleteService`, `ActionService` y sus interfaces, `IService`, `NullException`, `NullOrEmptyException`, `NotAuthorizeException`, `EfDbContext`, `EntityHelper`, `EnumHelper`, `StringEnumConverter`, `StringNullableEnumConverter`, `SdkDomanAssemblyHelper`. Siguen disponibles en el historial del repo `Clean.Sdk`.

**Renombrados:** `AppExeption` → `AppException`, `SdkInfrastructureAssembly` → `AssemblyTypeHelper`, `dbConecction` → `dbConnection`, `secctionName` → `sectionName`, `AddConfiguratonSources` → `AddConfigurationSources`, `NotFoundExcepton` → `NotFoundException` (clave del recurso), `localTimeZone` → `LocalTimeZone`, `NotaRepository` → `NotaContableRepository`. El namespace `Viaje.PostVenta.Infrastructure.Extensions`, copiado de otro proyecto, pasó a `Finance.Infrastructure.Extensions`.

**Build y paquetes**
- Se eliminaron las `PackageReference` a `Clean.Sdk.*`, la configuración `DebugWithCore`, `Directory.Build.targets` y el feed `LocalFeed` de `nuget.config`.
- Se quitó `PrivateAssets="all"` de los paquetes de runtime en `src/`. Antes, EF Core, JwtBearer, Dapper, etc. no llegaban a la salida de `Finance.Api`. Solo siguen privados EF Design/Tools y las herramientas de contenedores.
- Se agregaron `Moq` y `Moq.EntityFrameworkCore` a `Directory.Packages.props`.

**Correcciones de problemas previos**
- `Finance.Application` no compilaba (21 errores): `using Finance.Domain.Recursos` apuntaba a una carpeta ya renombrada, se usaba un recurso `internal` de Domain y faltaba `using FluentValidation`. Ahora Application usa su propio `RecursosDeReglasDeValidacionDeAplicacion`.
- La ruta a `assets/api-assets` en `Finance.Infrastructure.csproj` estaba rota desde que el código se movió a `src/`.
- `CuentaContableMapProfile` y `NotaContableMapProfile` nunca se registraban porque no tenían el atributo. Además, `NotaContableMapProfile` tenía el constructor `protected`.
- `CuentaContableRepository` y `PersonaRepository` no tenían `[Repository]`.
- Nadie implementaba `ILoggerService` ni `IDateTimeProvider`. Se crearon `LoggerService` y `DateTimeProvider` en `Finance.Infrastructure/Providers/`, y `ProviderExtension.AddProviders()` (que también registra `IHasherProvider`).

**Tests**
- Proyectos nuevos: `tests/Finance.Domain.XUnit` (validaciones y modelo, 67 tests) y `tests/Finance.Data.EfCore.XUnit` (`EfRepository`, 6 tests). Ambos se agregaron a `finance-app-api.sln`.
- No se migraron los tests de servicios ni de conversores de enums, porque ese código se descartó.

**Documentación:** se actualizaron el `README.md` de la API y el `CLAUDE.md` del workspace.

### Verificación

- `dotnet build finance-app-api.sln` en Debug y Release: 0 errores.
- `dotnet test finance-app-api.sln`: 75 tests pasan (Domain 67, Data.EfCore 6, Application 2). `Finance.Api.XUnit` no tiene tests.
- Arranque de la API con InMemory, pasando la configuración por variables de entorno: Swagger responde 200. La DI por atributos, MediatR, FluentValidation con los mensajes del `.resx` y AutoMapper resuelven correctamente.

### Pendientes

1. **Configuración de arranque.** `AppSettings` espera `MainDbConnectionName`, `DbConnections:{nombre}:{DbType,ConnectionString}`, `AuthOptions` y `AllowCors`. Pero los `assets/api-assets/appsettings*.json` usan otra forma (`DbType`, `ConnectionStrings`) y nadie los carga (las constantes `FILE_CONFIGURATION_PATH` no se usan). Por eso `dotnet run` falla con `Connection "" not found`.
2. ~~**`POST /api/User` falla.** `UsuarioMProfile` no puede construir `Usuario`, que no tiene constructor sin parámetros.~~ → resuelto, `RegistrarUsuarioCommandHandler` construye el modelo.
3. ~~**Los errores de validación devuelven 500 en lugar de 400.** `ExceptionMiddleware` no está registrado en `Program.cs`.~~ → resuelto, se registra en `WebApiPosBuild`.
4. ~~**La validación de cuentas no aplica ninguna regla.** `RegistrarCuentaContableCommandHandler` usa el rule set `PARA_CREAR`, pero `CuentaContableValidationRules` no define ninguno.~~ → resuelto, el rule set ya está definido.
5. ~~**`finance-app-api.slnx` está vacía.** Hay que usar `finance-app-api.sln`.~~ → resuelto, es la única solución (se eliminó la `.sln`).
6. ~~**El workspace raíz sigue apuntando al SDK.** `finance-app-with-sdk.slnx`, `build.ps1`/`build.sh` y `.vscode/tasks.json` todavía referencian `Clean.Sdk` o rutas antiguas.~~ → ya no aplica, ese workspace está abandonado.
7. **Decidir qué hacer con el repo `Clean.Sdk`** (archivar o eliminar). La API ya no depende de él.
8. ~~**Hacer commit de la rama `refactor/inline-sdk`.**~~ → resuelto, integrado en `main`.
