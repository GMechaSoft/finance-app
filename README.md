# Finance App

*[Versión en español](docs/es/README.md)*

A personal finance application. A user signs up, registers the people whose finances they track, opens accounts for them (savings, credit card, debt, investment or wallet, in USD or COP) and records movements (debits and credits) against each account.

The repository holds the whole product:

| Part | Path | Technology |
|------|------|------------|
| Back end (REST API) | [`finance-app-api/`](finance-app-api/README.md) | ASP.NET Core 8, EF Core, MediatR |
| Front end (SPA) | [`finance-app-ui/`](finance-app-ui/README.md) | Angular 22 |
| Shared client packages | `finance-app-clients/` | TypeScript (`core`, `api-client`); the future local mobile app ([#40](https://github.com/GMechaSoft/finance-app/issues/40)) |
| Documentation | [`docs/`](docs/) | ADRs, user stories, work log, diagrams, in English and in [Spanish](docs/es/) |

## Project status

The project is under active development. What works today, in the API and on the web:

- **Registration and sign in** ([HU-0001](docs/stories/HU-0001.md), [HU-0002](docs/stories/HU-0002.md)): JWT, and each user only sees their own data.
- **People, accounts and movements** ([HU-0002](docs/stories/HU-0002.md), [HU-0010](docs/stories/HU-0010.md)): the balance follows the movements and can be recalculated. Accounts take their bank or wallet from a catalog ([HU-0011](docs/stories/HU-0011.md)).
- **Categories, concepts and transfers** between own accounts ([HU-0003](docs/stories/HU-0003.md), [HU-0004](docs/stories/HU-0004.md)).
- **Credit cards** ([HU-0005](docs/stories/HU-0005.md), [HU-0006](docs/stories/HU-0006.md), [HU-0007](docs/stories/HU-0007.md)): limit and rates, purchases in instalments, cash advances, statements and their payment.

On a phone, the web is used from the browser; there is no dedicated mobile app ([ADR-0012](docs/adr/0012-mobile-clients-react-native-expo.md), section 4).

Known limitations:

- Only PostgreSQL has migrations; SQL Server and Dapper start with an empty database.
- A session cannot be renewed or revoked: the token is valid until it expires.

Pending work is tracked in [`docs/WORK_LOG.md`](docs/WORK_LOG.md).

## System overview

In development, the Angular dev server proxies every `/api` call to the API, so the browser sees a single origin.

```mermaid
flowchart LR
	user([User]) --> browser["Browser<br/>Angular SPA"]
	browser -- "HTTP :4200" --> ng["Angular dev server<br/>(ng serve)"]
	ng -- "proxy /api → :8080" --> api["Finance API<br/>ASP.NET Core 8"]
	api -- "EF Core / Dapper" --> db[("PostgreSQL 17<br/>or SQL Server 2022")]

	subgraph docker ["Docker Compose"]
		api
		db
	end
```

## Architecture

### Back end: Clean Architecture

The API follows Clean Architecture (hexagonal, ports and adapters). The domain sits at the center and depends on nothing. The outer layers depend inward, and persistence plugs into ports the domain defines.

```mermaid
flowchart TB
	api["<b>Finance.Api</b><br/>Controllers, host"]
	infra["<b>Finance.Infrastructure</b><br/>Composition root: DI, settings, JWT, CORS,<br/>middleware, provider implementations"]
	app["<b>Finance.Application</b><br/>Use cases: commands, handlers,<br/>validators, DTOs, mapping"]
	domain["<b>Finance.Domain</b><br/>Models, domain services,<br/>ports (repository and provider interfaces)"]
	data["<b>Finance.Data</b><br/>Persistence entities, mappers"]
	ef["<b>Finance.Data.EfCore</b><br/>DbContext, configurations, repositories"]
	providers["<b>Finance.Data.EfCore.PostgreSql / MSSQL / InMemory</b><br/>EF Core providers"]
	dapper["<b>Finance.Data.Dapper.MSSQL</b><br/>Dapper repository"]

	api --> app
	api --> infra
	infra --> app
	infra --> ef
	infra --> providers
	infra --> dapper
	app --> domain
	data --> domain
	ef --> data
	ef --> domain
	providers --> ef
	dapper --> data
	dapper --> domain
```

| Layer | Responsibility | Must not |
|-------|----------------|----------|
| `Finance.Domain` | Business rules: models that protect their own invariants, domain services, repository and provider ports. | Reference any other project. |
| `Finance.Application` | One vertical slice per use case: command, handler, validation rules, DTO, mapping profile. | Touch repositories; it goes through domain services. |
| `Finance.Data*` | Adapters for the repository ports: entities, mappers, EF Core and Dapper repositories, migrations. | Leak entities outside persistence. |
| `Finance.Infrastructure` | Composition root and technical adapters (logger, clock, hasher, exception middleware). | Hold business rules. |
| `Finance.Api` | HTTP: controllers send commands through MediatR. | Reference Domain or Data. |

These boundaries are not a convention on paper: [`ArchitectureTests`](finance-app-api/tests/Finance.Api.XUnit/ArchitectureTests.cs) (NetArchTest) checks the IL of every assembly and the test run fails if a layer reaches where it shouldn't.

Each project splits its code in two: an `Sdk/` folder with generic building blocks (base exceptions, `ValidationSet`, `EfRepository<,,>`, DI extensions…) that know nothing about finance, and the finance-specific code next to it.

### Request flow

Registering a user goes through every layer:

```mermaid
sequenceDiagram
	autonumber
	actor U as User
	participant UI as Angular<br/>Register component
	participant C as UserController
	participant M as MediatR
	participant H as RegisterUser<br/>CommandHandler
	participant S as UserService<br/>(domain)
	participant R as UserRepository<br/>(EF Core / Dapper)
	participant DB as Database

	U->>UI: fill in the form
	UI->>UI: reactive form validators
	UI->>C: POST /api/User
	C->>M: Send(RegisterUserCommand)
	M->>H: Handle(command, ct)
	H->>H: FluentValidation (rule set FOR_CREATE)
	H->>H: hash password (IHasherProvider)
	H->>H: new User(...) validates invariants
	H->>S: RegisterUserAsync(user, ct)
	S->>R: UserNameExistsAsync / EmailExistsAsync
	S->>R: SaveAsync(user, ct)
	R-->>S: rehydrated User with Id
	S->>R: SaveChangesAsync(ct)
	R->>DB: INSERT (sequential Guid)
	S-->>H: User
	H-->>C: UserProfileDto (AutoMapper)
	C-->>UI: 201 Created
```

A validation failure at any step throws. `ExceptionMiddleware` turns it into `400 Bad Request` with the messages, so controllers and handlers have no try/catch.

### Domain model

The code is in English and the texts for the user in Spanish ([ADR-0019](docs/adr/0019-english-code-spanish-texts.md)). The diagram shows the core; the full one lives in [`docs/diagrams/domain/DomainModel.mmd`](docs/diagrams/domain/DomainModel.mmd).

```mermaid
classDiagram
	class User {
		Guid Id
		string Name
		string UserName
		string Email
		string Password «hash»
		bool IsActive
		Update(name, userName, email)
		Activate()
		Deactivate()
	}
	class Person {
		Guid Id
		string Name
		string FirstSurname
		Update(...)
	}
	class Account {
		Guid Id
		string Name
		AccountType Type
		decimal Balance
		Currency Currency
		DateOnly CutoffDate
		Update(...)
	}
	class Note {
		Guid Id
		decimal Amount
		NoteType Type
		DateOnly Date
		string? Comment
		Update(...)
	}
	class AccountType {
		<<enumeration>>
		Debit
		Credit
		Debt
		Investment
		Wallet
	}
	class Currency {
		<<enumeration>>
		USD
		COP
	}
	class NoteType {
		<<enumeration>>
		Debit
		Credit
	}
	User "1" --> "0..*" Person : manages
	Person "1" --> "0..*" Account : owns
	Account "1" --> "0..*" Note : contains
	Account ..> AccountType
	Account ..> Currency
	Note ..> NoteType
```

### Front end

The UI is an Angular 22 single-page application built with the current Angular idioms: standalone components, `inject()` instead of constructor injection, `OnPush` change detection, typed reactive forms and `HttpClient` with the Fetch backend. Features live under `src/app/features/` and HTTP access is isolated in services under `src/app/services/`, so components never call the API directly.

## Practices and patterns

### Domain-Driven Design

- **Rich domain models.** Each model protects its invariants. It has exactly two constructors: a *create* constructor that normalizes and validates the input, and a *rehydrate* constructor used only by persistence mappers. Edits go through a single `Update(...)` method that validates every changed field before assigning any, so a model never ends up half-updated.
- **Domain services** (`[Service] sealed class … : Service`) orchestrate operations that span a model and its repository, such as checking that a user name is unique.
- **Ports and adapters.** The domain declares `IRepository<T>`, `IUserRepository`, `IHasherProvider`, `IDateTimeProvider`, `ILoggerService`. Data and Infrastructure implement them.
- **Persistence ignorance.** Domain models and persistence entities are separate types. Stateless mappers convert between them, so EF Core and Dapper share the same entities and the domain has no ORM attributes.
- **Ubiquitous language**: the same words in the models, the API contract, the database and the clients. [ADR-0019](docs/adr/0019-english-code-spanish-texts.md) relates them to the Spanish ones of the screens.

### CQRS with MediatR

Every use case is an explicit command (`RegisterUserCommand`, `CreateAccountCommand`) or query (`…Query`) handled by a single `IRequestHandler`. Controllers only dispatch them, so the HTTP layer stays thin and each use case is one small, testable class.

### Vertical slices

Application code is grouped by feature (`Features/Users`, `Features/Accounts`, `Features/Notes`), not by technical type. Everything a use case needs (command, handler, validation rules, DTO, mapping profile) sits in one folder.

### Dependency injection by convention

`Program.cs` makes two calls. The composition root in `Finance.Infrastructure` wires everything else:

- classes marked `[Service]` in Domain are registered as themselves and as `I{ClassName}` when that interface exists;
- classes marked `[Repository]` in Data.EfCore must implement `I{ClassName}`, otherwise startup fails fast;
- settings classes marked `[AppSettingProvider]` are bound from configuration;
- AutoMapper profiles and MediatR handlers are discovered from the Application assembly;
- `Lazy<T>` resolves from the container, to defer expensive dependencies;
- the persistence provider is chosen at runtime from `DbConnections:{name}:DbType`.

See [ADR-0004](docs/adr/0004-service-and-repository-registration.md) and [ADR-0005](docs/adr/0005-infrastructure-port-implementations.md).

### Defense-in-depth validation

The same rule is checked at three levels, and the limits come from a single source (the `public const` fields on each model):

1. **Angular** reactive form validators give immediate feedback.
2. **FluentValidation** rule sets (`FOR_CREATE`, `FOR_UPDATE`, `ID_ONLY`…) reject bad commands before any domain code runs.
3. **Domain models** validate again and check what only they know (letters-only names, a valid password hash).

### SOLID and code quality

- **Single responsibility:** one handler per use case, one repository per model, one mapper per entity.
- **Open/closed:** a new database is a new provider project with its own `Add…` extension, not a change to the domain.
- **Dependency inversion:** Application and Domain depend on interfaces; concrete classes are chosen in the composition root.
- **Explicit dependencies:** compile-time package and project references don't flow transitively (`Directory.Build.props`). Each project declares what it uses, and [ReferenceTrimmer](https://github.com/dfederm/ReferenceTrimmer) flags unused references.
- **Central Package Management:** every NuGet version lives in [`Directory.Packages.props`](finance-app-api/Directory.Packages.props).
- **Async all the way:** every async method takes a `CancellationToken` and passes it down.

### Testing

409 xUnit tests across four projects: domain (214), EF Core mapping, model, migrations and services over the repositories (104), application handlers and rules (39), and architecture and infrastructure (52). Tests follow `MethodName_WhenCondition_ShouldExpectedResult` with Arrange/Act/Assert. The Angular project uses Vitest.

### Security

- Passwords are hashed (PBKDF2 with salt) in the application layer before the domain model is built; the domain only accepts a valid hash.
- Every endpoint needs a JWT except registration and sign in, and another user's record answers 404. CORS only allows the configured origins ([ADR-0008](docs/adr/0008-jwt-authentication.md)).
- Secrets come from environment variables or a `.env` file that isn't committed; the defaults are for local development only.
- Dependencies are patched when advisories appear ([ADR-0006](docs/adr/0006-automapper-upgrade-cve-2026-32933.md)).

### Documented decisions

Architecture decisions are recorded as ADRs in [`docs/adr/`](docs/adr/), user stories in [`docs/stories/`](docs/stories/) and the history of the work in [`docs/WORK_LOG.md`](docs/WORK_LOG.md). Each document has a Spanish translation in [`docs/es/`](docs/es/) with the same path and name; the English one is the original.

## Technology stack

| Area | Technology |
|------|------------|
| API | .NET 8 (`net8.0`), ASP.NET Core, Swashbuckle (Swagger) |
| Application | MediatR 14, FluentValidation 12, AutoMapper 16 |
| Persistence | EF Core 9 (Npgsql, SQL Server, InMemory providers), Dapper 2, Microsoft.Data.SqlClient |
| Databases | PostgreSQL 17 (default), SQL Server 2022 |
| Security | JWT bearer authentication, CORS |
| Back-end tests | xUnit, NetArchTest, coverlet |
| Front end | Angular 22, TypeScript 6, RxJS 7.8 |
| Front-end tests | Vitest, jsdom |
| Tooling | .NET SDK 9.0.200+ (`.slnx` solution), Docker Compose, Central Package Management, ReferenceTrimmer, Prettier |

## Getting started

Everything runs with Docker Engine and one compose file, from the repository root:

```bash
docker compose up -d --build
```

| Container | URL | What it is |
|-----------|-----|------------|
| `finance.ui` | <http://localhost:4200> | Angular build served by nginx, which proxies `/api` to the API |
| `finance.api` | <http://localhost:8080> (Swagger at `/swagger`) | ASP.NET Core API; applies the migrations on startup |
| `finance.database` | `localhost:5432` | PostgreSQL 17 |

To work on the code without containers you need the .NET SDK 9.0.200 or later and Node.js with npm: `npm start` in `finance-app-ui/` proxies `/api` to `localhost:8080`, so it works against the API container (`docker compose up -d finance.api`). To run the API without Docker, build, test or add migrations, see [`finance-app-api/README.md`](finance-app-api/README.md). Docker details (SQL Server, environment variables, resetting the database) are in [`README_DOCKER.md`](README_DOCKER.md).

## Repository layout

```text
finance-app/
├── finance-app-api/            ASP.NET Core API
│   ├── src/                    Finance.{Api,Application,Domain,Data,Data.EfCore*,Data.Dapper.MSSQL,Infrastructure}
│   ├── tests/                  Finance.{Domain,Data.EfCore,Application,Api}.XUnit
│   ├── src/Finance.Api/Dockerfile
│   └── finance-app-api.slnx
├── finance-app-ui/             Angular SPA
│   ├── Dockerfile, nginx.conf  Production build served by nginx
│   └── src/app/{core,features,services}
├── finance-app-clients/        Shared TypeScript packages (core, api-client)
├── docker-compose.yml          UI + API + PostgreSQL + pgAdmin
├── docker-compose.mssql.yml    Override: SQL Server instead of PostgreSQL
├── README_DOCKER.md
└── docs/
    ├── adr/                    Architecture decision records
    ├── stories/                User stories (HU-*)
    ├── diagrams/               Mermaid diagrams
    ├── es/                     Spanish translations
    ├── BASIC_TESTS.md          Manual tests
    └── WORK_LOG.md             Work log: decisions and pending work
```
