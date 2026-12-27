# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Approach
- Think before acting. Read existing files before writing code.
- Be concise in output but thorough in reasoning.
- Prefer editing over rewriting whole files.
- Do not re-read files you have already read unless the file may have changed.
- Skip files over 100KB unless explicitly required.
- Suggest running /cost when a session is running long to monitor cache ratio.
- Recommend starting a new session when switching to an unrelated task.
- Test your code before declaring done.
- No sycophantic openers or closing fluff.
- Keep solutions simple and direct.
- User instructions always override this file.

## Repository layout

This repo (`finance-app`) is the whole project: API, UI and docs. It used to sit inside the `finance-app-with-sdk` workspace repo, next to `Clean.Sdk`. That workspace is abandoned: don't commit there or rely on its files (`finance-app-with-sdk.slnx`, root build scripts, root `AGENTS.md`).

`Clean.Sdk` is **legacy**: its code was moved into the `Finance.*` projects (see `docs/WORK_LOG.md`), and the API no longer references it. Don't reintroduce `Clean.Sdk.*` references.

| Path | What it is |
|------|------------|
| `finance-app-api/src/` | ASP.NET Core 8 API: `Finance.{Api,Application,Domain,Data,Data.EfCore,Data.EfCore.MSSQL,Data.EfCore.PostgreSql,Data.EfCore.InMemory,Data.Dapper.MSSQL,Infrastructure}` |
| `finance-app-api/tests/` | `Finance.{Domain,Data.EfCore,Application,Api}.XUnit` |
| `finance-app-ui/` | Angular 22 frontend (`npm start` / `npm run build` / `npx ng test --watch=false`; `proxy.conf.json` proxies to the API). Never show ids, not even in the URL: accounts are addressed by name (`core/slugs.ts`). Code in English, texts and URLs in Spanish. Business rules stay in the API; the screens show its messages. 4-space indentation (its own `.editorconfig`). `Dockerfile` + `nginx.conf`: production build served by nginx, which proxies `/api/` to the API container |
| `docker-compose.yml`, `docker-compose.mssql.yml` | Whole app in Docker (UI + API + PostgreSQL + pgAdmin on 127.0.0.1:5050, server pre-registered from `docker/pgadmin/servers.json`; the second file switches to SQL Server and leaves pgAdmin out). Guide: `README_DOCKER.md`, ADR-0011. There is no Visual Studio container project: don't add `.dcproj`, compose overrides for VS or the Containers.Tools package back |
| `docker-compose.real.yml`, `scripts/real-db.sh` | Second instance with the user's REAL data (`docker compose --env-file .env.real …`, containers `finance-real.*`, volume `finance-real-pgdata`, UI on :4200). Never use it for tests, and back it up before updating it. Plain `docker compose` is the test instance (UI on :4201 through `.env`, open to the local network) |
| `docs/` | ADRs (`adr/`), user stories (`stories/HU-*.md`), `WORK_LOG.md` (refactor log, newest first: decisions and pending work) and `HISTORY_RECONSTRUCTION.md` (process guide: rebuild a user's past movements from statements, receipts and their spreadsheet, review them, then load them through the API); `es/`: Spanish translations |

There is no mobile app and there are no shared TypeScript packages (ADR-0012, section 4): on a phone the web is used from the browser. Don't add a connected mobile client or a shared package back. The only planned app is the local one (#40: Android first, no auth, its own local database, business rules on the device, nothing shared with the server); its location is decided when it is built.

`finance-app-api/docs/ARCHITECTURE.md` predates the refactor (it mentions `Clean.Sdk`, `Gbso.Finanzas`, `finance-dotnet-webapi`). Where it disagrees with this file, this file wins.

All .NET projects target `net8.0` and use Central Package Management (`finance-app-api/Directory.Packages.props`). Package versions live there, not in the `.csproj` files. Transitive pinning is on (`CentralPackageTransitivePinningEnabled`), and every `Microsoft.Extensions.*` package uses the same version, written directly on each `PackageVersion` (currently 10.0.15). It can't go below 10.0.0, because AutoMapper 16 and MediatR 14 require it. When you upgrade, change them all together. When EF Core or another package pulls in a new `Microsoft.Extensions.*` transitively, add it with that same version.

## Commands

Run from `finance-app-api/`. The solution is `finance-app-api.slnx` only (the `.sln` was removed); it needs a .NET SDK that reads `.slnx` (9.0.200+; the machine has 10.0.x). The projects still target `net8.0`.

```bash
dotnet build finance-app-api.slnx
dotnet test  finance-app-api.slnx
dotnet test  finance-app-api.slnx --filter "FullyQualifiedName~ClassName.MethodName"

# Run the API
dotnet run --project src/Finance.Api

# Docker, from the REPOSITORY ROOT (not finance-app-api/): UI + API + PostgreSQL; SQL Server via
# -f docker-compose.yml -f docker-compose.mssql.yml. On Windows Docker Engine runs inside WSL Ubuntu, not Docker
# Desktop. See README_DOCKER.md and docs/adr/0003, 0007, 0011.
docker compose up -d --build      # UI on :4200, API on :8080 (Swagger at /swagger), PostgreSQL on 5432, pgAdmin on :5050

# EF migrations: one set per provider, in that provider's project (each has a design-time *DbContextFactory)
dotnet ef migrations add <Name> --project src/Finance.Data.EfCore.PostgreSql --startup-project src/Finance.Data.EfCore.PostgreSql --output-dir Migrations
dotnet ef migrations add <Name> --startup-project src/Finance.Api --project src/Finance.Data.EfCore.MSSQL
```

Baseline: the build has 0 errors. A full rebuild (`--no-incremental`) shows only a few `CS1574`/`SYSLIB0051` warnings; a missing doc comment in `src/` is an error (see Conventions). When you check a change, look for warnings that weren't there before, not for a clean build. The test run has 440 tests and all pass: Domain 240, Data.EfCore 111, Application 37, Api 52 (architecture, plus `Infrastructure/` tests of `Hasher`, `JwtTokenProvider`, `ExceptionMiddleware`, `AppSettings` and CORS, the only test project that references Infrastructure). The SDK output is in Spanish ("Correctas!", "Con error").

Known broken things (don't rely on them without fixing them first):
- Startup settings: `AppSettings` expects `MainDbConnectionName`, `DbConnections:{name}:{DbType,ConnectionString}`, `AuthOptions` and `AllowCors`, but `assets/api-assets/appsettings*.json` use a different shape (`DbType`, `ConnectionStrings`) and nothing loads them. So `dotnet run` fails with `ConfigurationException: Setting 'MainDbConnectionName' is required.` unless you supply those keys (e.g. as env vars `MainDbConnectionName=main`, `DbConnections__main__DbType=InMemory`, …, plus `AuthOptions__Issuer`, `AuthOptions__Audience`, `AuthOptions__SigningKey` (≥ 32 bytes) and `AuthOptions__ExpireTimeSpan`, or startup throws `ConfigurationException`).
- `[AppSettingProvider]` is only scanned in the Domain assembly, so settings classes in Infrastructure (`AuthOptions`) are not bound as `IOptions<T>`: read them from `IOptions<AppSettings>`.
- Only PostgreSQL has EF migrations (`InitialCreate`, `NotaContableValorDecimal`, `AutenticacionPropiedadYFechaDeNota`, `SaldoInicialDeCuenta`, `OpcionalesComoNull`, `CatalogoDeEntidadesFinancieras`, `CategoriasYConceptos`, `Transferencias`, `TarjetasDeCredito`, `ComprasACuotas`, `InteresesDelExtracto`, `RenameToEnglish`, `Loans`, `DropInitialBalance`). The names before `RenameToEnglish` are in Spanish because applied migrations are never renamed. `AutenticacionPropiedadYFechaDeNota` adds `Persons.UserId` (FK): a database with persons created before it cannot be migrated, recreate it (`docker compose down -v`). Users with the old SHA-256 hash cannot sign in. `WebApiPosBuild` runs `Migrate()`, which leaves an MSSQL database empty: create the first MSSQL migration before using MSSQL or Dapper. When the model changes, add a migration for every provider in use (`PostgreSqlModelTests` fails if PostgreSQL's is missing).

## Architecture

The dependency direction is Api → Infrastructure (composition root) → Application → Domain ← Data.EfCore/Dapper. `Finance.Data` holds the persistence entities (`IDomainEntity`, `IAuditableEntity`). Each provider project (`Data.EfCore.MSSQL`, `Data.EfCore.PostgreSql`, `Data.EfCore.InMemory`, `Data.Dapper.MSSQL`) exposes its own `Add…` extension.

**Layer boundaries:** these are enforced by `tests/Finance.Api.XUnit/ArchitectureTests.cs`. When you change a project reference, update the allow-list there, which is the source of truth.
- `Finance.Api` references only Application and Infrastructure. It has no access to Domain (repositories, models, domain services) or to Data. Anything the API host needs from the lower layers goes in Infrastructure. For example, `Sdk/Middlewares/ExceptionMiddleware` maps validation exceptions (`ValidationSetException`, FluentValidation's) to 400, `UnauthorizedException` to 401, `NotFoundException` to 404, `ConflictException` to 409 and anything else to 500, and is registered first in `WebApiPosBuild`.
- Application → Domain. Data → Domain. Data.EfCore → Data + Domain. Data.EfCore.MSSQL/PostgreSql/InMemory → Data.EfCore. Data.Dapper.MSSQL → Data + Domain. Domain → nothing. Infrastructure → everything.
- Application must not use `Finance.Domain.Ports.Repositories` or `IRepository<T>`, not even inside a method body (NetArchTest checks the IL). It goes through domain services.

**Reusable code lives in `Sdk/` (formerly Clean.Sdk):** in each project, anything that knows nothing about finance (no `User`, `Account`…) goes in an `Sdk/` folder with namespace `Finance.<Layer>.Sdk.*`. Finance-specific code stays outside it. Keep that split when you add code. `Finance.Api` has no `Sdk/` because it has nothing reusable.
- `Finance.Domain/Sdk`: `Exceptions/` (base `AppException`), `Validations/` (`ValidationSet`, extensions such as `IfChanged`), `Model/IDomainModel`, `Ports/` (`IRepository<T>`, `ILoggerService`, `IDateTimeProvider`, `RepositoryAttribute`, `Providers/` (`IHasherProvider`, `ITokenProvider`, `ICurrentUserProvider`)), `Services/` (`Service`, `ServiceAttribute`), `Attributes/`, `Helpers/`, `Resources/Messages.resx`. Not in Sdk: `Models/`, `Ports/Repositories`, `Ports/Services`, `Services/`, `Resources/ValidationMessages.resx`.
- `Finance.Application/Sdk`: `Exceptions/` and `Validations/ValidationRuleSets`
- `Finance.Data/Sdk`: `Entities/` (`IDomainEntity`, `IAuditableEntity`) and `Mappers/IEntityMapper<TModel,TEntity>`
- `Finance.Data.EfCore/Sdk`: `EfRepository<TModel, TEntity, TContext>`, `IEfDbContext`, `ModelBuilderExtensions.AddAuditProperties`. `Finance.Data.Dapper.MSSQL/Sdk`: `SqlConnectionFactory`
- `Finance.Infrastructure/Sdk`: `Extensions/` (`AppSettingExtension`, `ServiceExtension`, `WebApiExtension`, `LazyLoadingExtension`, `ProviderExtension`, `AutoMapperExtension`, `KeyVaultExtensions`), `Middlewares/ExceptionMiddleware`, `Providers/` (`LoggerService`, `DateTimeProvider`, `Hasher`), `Settings/`, `Exceptions/`, `Utilities/`. `Extensions/InfrastructureExtension` and `EfCoreExtension` are Finance's composition root and stay outside `Sdk`.

**Persistence:** entities and models are separate types.
- `Finance.Data/Entities/*Entity` are plain POCOs and don't inherit from the models. `Finance.Data/Mappers/*Mapper` (`IEntityMapper`, stateless, `Instance`) convert in both directions: `ToModel` uses the rehydrate constructor. The EF and Dapper repositories share the same entities and mappers, so Dapper references `Finance.Data`.
- EF repositories live in `Data.EfCore/Repositories` (namespace `Finance.Data.EfCore.Repositories`), one per model, and inherit `EfRepository`. `EfRepository` uses the mapper, not AutoMapper (Data.EfCore doesn't reference AutoMapper). `SaveAsync` adds the entity (EF generates the sequential Guid at that point) and returns the rehydrated model with its id. `UpdateAsync` copies the model onto the tracked entity with `SetValues`.
- EF configuration: `Data.EfCore/Configurations/*Configuration` (`IEntityTypeConfiguration`, applied with `ApplyConfigurationsFromAssembly`) takes lengths and limits from the model constants (`HasMaxLength(User.NameMaxLength)`). Required/nullable follows the model: optional strings (`Person.MiddleName`/`SecondSurname`, `Account.Remarks`, `Note.Comment`) are nullable columns and hold NULL when there is no value; everything else is NOT NULL. It also sets unique indexes on `UserName`/`Email`, fixed `CHAR(64)` for the hash, `decimal(18,2)` for `Balance`, and FKs with `Restrict`. When you change a limit in the model, the column follows; `MainContextModelTests` checks this. You'll need a migration.
- Audit: only `IAuditableEntity` entities (for now `AccountEntity`) get the `SaveDate`/`LastUpdate` shadow properties (`AddAuditProperties`, called after the configurations). `SaveChangesAsync` stamps only those.

**Composition root:** `Program.cs` only calls `builder.AddInfrastructureServices(out appSettings)` and `app.WebApiPosBuild(...)`, both in `Finance.Infrastructure/Extensions/InfrastructureExtension.cs`. That method wires:
- settings: `AddAppSettingProviders` scans the Domain assembly for `[AppSettingProvider]` types
- JWT auth and CORS (`WebApiExtension`): one policy per `AllowCors` entry (exact origin, no wildcard, no credentials), picked by the request's `Origin` through `OriginCorsPolicyProvider` and a single `UseCors()`. An origin that is not configured gets no CORS headers
- AutoMapper: every `Profile` in the Application assembly (`cfg.AddMaps`, no attribute needed)
- MediatR handlers from the Application assembly
- `AddDomainServices` for `[Service]` classes in Domain: registered as the concrete type, plus `I{ClassName}` if that interface exists
- `AddRepositories` for `[Repository]` classes in Data.EfCore: they **must** implement `I{ClassName}`, otherwise startup throws
- the persistence provider, picked at runtime by `DbConnection.DbType` (`MSSQL` | `PostgreSql` | `InMemory` | `Dapper`) in `EfCoreExtension.AddEntityFrameworkContext`
- `AddProviders()` (logger, clock, `IHasherProvider` → PBKDF2 `Hasher`, `ITokenProvider` → `JwtTokenProvider`, `ICurrentUserProvider` → reads `sub` from the request) and `AddLazySupport()` (`Lazy<T>` resolves from DI)

Assemblies are located through `*AssemblyHelper` classes (`DomainAssemblyHelper`, `ApplicationAssemblyHelper`, `EfCoreAssemblyHelper`) in each layer's `Utilities/`. `WebApiPosBuild` runs EF migrations on startup for the main connection (`MainDbConnectionName`). Registration is attribute- and name-driven, so a missing `[Service]`/`[Repository]` or a mismatched interface name fails at runtime, not at compile time.

**Request flow:** these are vertical slices under `Finance.Application/Features/<Feature>/`, each with Commands, a Handler per command, an input record `<Model>Input` that the create/update commands inherit, an output `<Model>Dto`, a MapProfile and ValidationRules (over the `*Input` record). Handlers are plain MediatR `IRequestHandler<,>` (`internal sealed`). Each one:
1. runs a FluentValidation validator with a rule set from `ValidationRuleSets` (e.g. `FOR_CREATE`) and `ThrowOnFailures()`
2. maps the command → domain model
3. calls a domain service through its port (`Finance.Domain/Ports/Services/I…Service`, implemented by `[Service] sealed class … : Service`)
4. maps the result → Dto

**Domain models** (`Finance.Domain/Models`) protect their own invariants. There is no separate validator class:
- Each model has exactly two constructors. The **create** constructor has no `Id`: takes nullable parameters (what the client sent), normalizes text with `TrimToNull`, validates everything (a missing required value is `Required`, via `AddRequiredValidation`) with `InvalidEntityToCreate` and leaves `Id` empty. The **rehydrate** constructor takes the `Id`, assigns as-is and doesn't validate. Only the data-layer mappers call it.
- Editing goes through one `Update(...)` method per model, which takes every editable field (one command, one endpoint). It validates as an update (`InvalidEntityToUpdate`, plus "Id is required") and only the fields that changed, via `ValidationSet.IfChanged`. It validates everything before assigning anything, so the model never ends up half-updated. Fields that never change (`Account.PersonId`, `Note.AccountId`), `Account.Balance` (it only moves through notes, see below), the password and the active flag (`Activate`/`Deactivate`) are not part of `Update`.
- Constructors stay clean: rules live in `private static Validate…(ValidationSet set, value)` methods inside the model. Limits are `public const` on the model (e.g. `Account.NameMaxLength`), and Application's FluentValidation rules read them from there. Messages come from `Finance.Domain/Resources/ValidationMessages.resx`.
- All ids are `Guid`, assigned by persistence and never by the domain: EF generates a sequential Guid when the entity is added, and the Dapper repository generates it on insert. The repository returns a rehydrated model that carries the id.
- Application's AutoMapper profiles map commands only to the create constructor (`ConstructUsing(...)` + `ForAllMembers(opt => opt.Ignore())`, so AutoMapper doesn't write through the private setters afterwards). Updates go through the domain service's `UpdateAsync(id, …fields)`, which loads the model, calls `Update` and stores it. The exceptions build the model themselves: `RegisterUserCommandHandler` (it first hashes the password with `IHasherProvider`) and `CreatePersonCommandHandler` (the owner comes from the session).
- Application validators (FluentValidation) are the first check and use the same model constants. The domain validates again and also checks what only it knows: letters only, hash. Every rule goes inside a `RuleSet` (`ID_ONLY`, `ALL_EXCEPT_ID`, `FOR_CREATE`, `FOR_UPDATE`): handlers validate with `IncludeRuleSets`, so a rule outside a RuleSet never runs. `FOR_UPDATE` mirrors `Update` (no password, `PersonId` or `AccountId`). The plaintext password policy (10–20) and `ConfirmPassword` live only in Application.

Domain services call `SaveChangesAsync` themselves. `Service.GetRequiredAsync` loads by id or throws `NotFoundException`; `Service.Required` does the same for any lookup result.

**Authentication and ownership** (ADR-0008): `POST api/Auth/login` returns a JWT (HS256, `sub` = user id); `POST api/User` (register, 201) and login are the only `[AllowAnonymous]` endpoints, everything else is covered by a fallback policy (no roles). `GET api/User/me` returns `UserProfileDto`. Data belongs to a user through `Person.UserId`; an account belongs to the owner of its person and a note to the owner of its account. Handlers take the user id from `ICurrentUserProvider` and pass it as the first argument of every `Person`/`Account`/`Note` service method. Services load through `IUserOwnedRepository<T>` (`GetForUserAsync`/`ListForUserAsync`), so another user's record is a 404, never a 403. User names cannot contain `@`: a login identifier with `@` is an email.

**Business rules (accounts and notes):**
- The balance (`Account.Balance`) is the sum of the account's notes (ADR-0021): a new account starts at 0, no type asks for an opening balance, and the money or debt it already has is a note that the user registers afterwards (the app never creates it). It only changes through its notes: a `Credit` note adds, a `Debit` note subtracts (`Note.SignedAmount`). `NoteService` registers, corrects or deletes the note and calls `Account.RegisterMovement`/`CorrectMovement`/`VoidMovement` in the same unit of work, so note and balance are stored together. On an asset account (`Debit`, `Investment`, `Wallet`) a movement that would leave the balance below `MinBalance` (0) is rejected with a `ValidationSetException` (400); a liability (`Credit`, `Debt`) may go negative (debt). The rule lives in `AccountTypeRules.AllowsNegativeBalance` (ADR-0009: one class with a type tag, not a class per type), and `Update` rejects changing a liability with debt into an asset type.
- Notes have a required `Date` (`DateOnly`); lists come newest first (date, then id).
- There is no opening balance (`InitialBalance` was dropped by the `DropInitialBalance` migration, without turning it into notes). `POST api/Account/{id}/recalculate-balance` (`RecalculateBalanceAsync`) sets `Balance = Σ notes` (summed by the database) and stores it. It is how a balance that drifted (two movements stored at the same time) is repaired; there is no concurrency token. The recalculated balance is applied even if it breaks the asset rule, because the notes are the source of truth.
- Amounts are `decimal` with 2 decimals (`BalanceMaxDecimals`, `AmountMaxDecimals`); the domain rejects more decimals instead of letting the column round them.
- Deleting an account with notes, or a person with accounts, throws `ConflictException` (409); the FKs are `Restrict` as well. Creating an account for a missing person, or a note for a missing account, throws `NotFoundException` (404).
- `Account.FinancialInstitutionId` points to the catalog of financial institutions (ADR-0013): global, read-only, seeded by the EF model in `Configurations/FinancialInstitutionsCatalog` with fixed ids (never change one; a change to the list is a migration). An id that is not in it is a 404. `FinancialInstitution` only has the rehydrate constructor. Clients show the name by looking it up in the catalog.
- Notes are classified with an optional `Category` (owned by a user) and `Concept` (owned by a category) (ADR-0014). A concept needs its category. An inactive one is rejected only as a new choice: a note keeps what it has. With notes they are not deleted (409), only deactivated (`POST {id}/activate|deactivate`). `UserService` stores `Category.InitialNames` with each new user. A client that updates a note must send both ids back, or it clears them.
- A transfer (ADR-0015) is two linked notes, with no table of its own: `NoteService.TransferAsync` stores a debit in the origin and a credit in the destination with the same `TransferId` (the id of the debit) and each other's account in `CounterpartAccountId`. Correcting (value, date, comment) or deleting one note does the same to the other and its balance; the type cannot change. Same currency only. Expense reports must leave out notes with `TransferId`.
- Data that only a credit card has (`CreditCard`: statement and payment days, limit, rates) lives in a 1:1 table whose key is the account id (ADR-0016). It is optional, only for `AccountType.Credit`. A rate (`InterestRate`) is stored as effective annual and the monthly one is derived. Available limit = limit − `Account.OwedBalance`.
- A card purchase (ADR-0017) is a debit note with an `InstalmentPlan` (instalments, monthly rate, advance, filing number), stored in the note. Its instalments and interest are computed by `CardPurchase` from the note and the card, never stored. A debit of a card without plan is one instalment without interest. The note endpoints keep the plan.
- Card statements (ADR-0018) are computed by `CardStatement`, never stored. A payment is any credit of the card and covers the oldest debt first. The interest reaches the balance through one debit per statement (`Note.InterestClosingDate`), which is not a purchase (`CardPurchase.IsPurchase`).
- Loan conditions (ADR-0020) live in a 1:1 table keyed by the account id, only for `AccountType.Debt`, optional. Rates take EA, MV or NMV (`RateType.NominalAnnual`, also for cards) and are stored as EA. The amortization schedule is computed by `AmortizationSchedule` from the conditions, never stored; the method (`AmortizationMethod`, only `FixedInstalment` for now) picks the calculation, the day count basis gives the interest of each period, and the last instalment takes the rounding (`FinalAdjustment`).
- Endpoints: `POST api/Auth/login`, `POST api/User`, `GET api/User/me`, `GET api/FinancialInstitution`, `api/Category` and `api/Concept` (`?categoryId=`; list, POST, PUT, activate, deactivate, DELETE), `POST api/Transfer`, `api/Account/{id}/card` (GET, PUT, DELETE), `api/Account/{id}/purchases` (GET), `api/Purchase` (POST, PUT), `api/Account/{id}/statement` (GET `?date=`), `POST api/Account/{id}/statement/interest`, `api/Account/{id}/loan` (GET, PUT, DELETE), `GET api/Account/{id}/loan/schedule`, `api/Person`, `api/Account` (`?personId=`), `api/Note` (`?accountId=`) with GET list, GET `{id}`, POST (201), PUT `{id}` (the route id wins over the body), DELETE `{id}` (204); plus `GET api/Person/{id}/accounts`, `GET api/Account/{id}/notes` and `POST api/Account/{id}/recalculate-balance`. Validation messages come from `.resx` files: Application uses `Resources/ApplicationValidationMessages` (Domain's `ValidationRuleMessages` is `internal`).

## Conventions

- Tabs for indentation, UTF-8 (`.editorconfig`).
- Commits and pull requests: follow the `commit` skill (`.claude/skills/commit/SKILL.md`). One commit per area (CI, infra, tooling, API, UI, docs); the pull request as a whole, not each commit, must build and pass the tests, and everything reaches `main` through a pull request: the "only pr for main" ruleset blocks direct pushes for everyone.
- Push every commit: a commit created locally is pushed to its remote branch right away, so that if the machine fails the work can go on from another one and nothing is lost. Rewriting history (amend, rebase, reset, revert or dropping commits) is done only on development branches, never on `main`.
- Story review (board "@GMechaSoft's finance-app", project 4): merging does not finish a story. The pull request says `Refs #N`, never `Closes #N`, and after the merge the story goes to "In review". The author tests it by hand on the test instance (`docker compose`, UI on :4201) and only then it goes to "Done" and the issue is closed. If the test fails, the same story is reopened (old text kept in a comment) and goes back to "In progress"; a new issue is only for new scope.
- Language (ADR-0019, which has the Spanish → English vocabulary): code, comments, files, database, routes and JSON are in English. Everything the user reads is in Spanish: web texts, page titles and URLs, `.resx` messages, seeded names ("Otra entidad", "Hogar"). Never put a `nameof` in a message that reaches the user: take the name of the field from `Finance.Domain/Resources/FieldLabels.resx` and the one of an account type from `AccountTypeRules.Label`.
- Docs are written in English, and each one has its Spanish translation in `docs/es/` with the same path and file name (`docs/adr/0013-….md` → `docs/es/adr/0013-….md`, `README_DOCKER.md` → `docs/es/README_DOCKER.md`). Change both in the same commit; the English one is the original. `CLAUDE.md` and `finance-app-api/docs/ARCHITECTURE.md` have no translation.
- **Explicit package references:** a project that uses a package in its code references it itself; it never relies on inheriting it. `finance-app-api/Directory.Build.props` enforces this by defaulting every `PackageReference` to `PrivateAssets="compile;contentfiles;analyzers;build"`: compile assets don't flow to dependent projects, but runtime assets still reach `Finance.Api`'s output. So a `CS0246` on a package type means "add the `PackageReference` here", not "remove the privacy".
- Never use `PrivateAssets="all"` on runtime packages in `src/`: it also cuts runtime and the API crashes with `FileNotFoundException`. `all` is only for design-time tools (EF Design/Tools, container tools) and test projects.
- Exception: packages whose version is above the ASP.NET Core 8 shared framework (`Microsoft.Extensions.Configuration*`, `Microsoft.Extensions.Options` and `Microsoft.Extensions.Logging.Abstractions` in `Finance.Infrastructure`) keep NuGet's default `PrivateAssets="contentfiles;analyzers;build"`, otherwise `Finance.Api` gets `MSB3277`.
- The same rule applies to projects: `DisableTransitiveProjectReferences=true`. A project that uses types from another project declares its own `ProjectReference`. A `CS0234`/`CS0246`/`CS0012` that names a `Finance.*` assembly means "add the `ProjectReference`". Referenced projects' DLLs still get copied to `Finance.Api`'s output.
- ReferenceTrimmer is enabled: `RT0002`/`RT0003` warnings mean an unused project/package reference to remove.
- Pass `CancellationToken` through every async layer and use the `Async` suffix.
- `null` means "no value", everywhere (no `""`, `Guid.Empty`, `0` or other made-up defaults to silence the compiler). Input records (`*Input`, commands, `UserDto`) have every field nullable, so a missing field reaches the validators instead of turning into a valid-looking default (a missing `Currency` used to become USD). Output DTOs use `required` for what is always present and `T?` for what is optional. Models store optional text as `null` and blank input becomes `null` (`TextExtensions.TrimToNull`). After `ValidateAndThrow`, read validated values with `Validated.Required(x)` instead of `!`. Entities use `required` for NOT NULL strings. Settings classes (`Infrastructure/Sdk/Settings`) leave unconfigured keys `null`; the code that needs a setting reads it with `RequiredSetting.Get` (or `AppSettings.GetMainConnection`/`GetAuthOptions`), which throws `ConfigurationException` naming the key at startup.
- XML docs: every public type and member in `src/` has a `/// <summary>` (in English, one line when it fits), or `/// <inheritdoc />` when it implements or overrides a documented member. `Directory.Build.props` turns `CS1591` into an error for every project except the `*.XUnit` ones, which suppress it (they still generate the XML file because ReferenceTrimmer needs it). Say what the member means or guarantees, not a restatement of its name. Never leave an empty `<summary>` or empty `<param>`/`<returns>` tags.
- Test naming: `MethodName_WhenCondition_ShouldExpectedResult`, Arrange/Act/Assert. Test projects need `Usings.cs` with `global using Xunit;`.
