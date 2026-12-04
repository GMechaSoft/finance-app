# Finance App

A personal finance application. A user signs up, registers the people whose finances they track, opens accounts for them (debit, credit, debt or investment, in USD or COP) and records movements (debits and credits) against each account.

The repository holds the whole product:

| Part | Path | Technology |
|------|------|------------|
| Back end (REST API) | [`finance-app-api/`](finance-app-api/README.md) | ASP.NET Core 8, EF Core, MediatR |
| Front end (SPA) | [`finance-app-ui/`](finance-app-ui/README.md) | Angular 22 |
| Documentation | [`docs/`](docs/) | ADRs, user stories, refactor log, diagrams |

## Project status

The project is under active development. What works today:

- **User registration ([HU-0001](docs/stories/HU-0001.md))**, end to end: the Angular form validates the input, `POST /api/User` validates it again, hashes the password and stores the user.
- **Domain and application layers for accounts and movements**: the `CuentaContable` and `NotaContable` models, their domain services, repositories and registration commands exist and are tested. Their controllers are not exposed yet.
- **Persistence on four providers**: PostgreSQL (default, with migrations), SQL Server, SQL Server with Dapper, and in-memory.

Known limitations:

- `UsuarioDto` returns the password hash (`Contrasenia`) in the registration response.
- Passwords are hashed with unsalted SHA-256; a password KDF (PBKDF2, Argon2) is the target.
- A duplicate user name or email answers `500` instead of `409`.
- The UI password rule (8+ characters) is looser than the API's (10–20), so the API can reject a form the UI accepted.
- Only PostgreSQL has migrations; SQL Server and Dapper start with an empty database.

Pending work is tracked in [`docs/BITACORA.md`](docs/BITACORA.md).

## System overview

In development, the Angular dev server proxies every `/api` call to the API, so the browser sees a single origin.

```mermaid
flowchart LR
	user([User]) --> browser["Browser<br/>Angular SPA"]
	browser -- "HTTP :4200" --> ng["Angular dev server<br/>(ng serve)"]
	ng -- "proxy /api → :8080" --> api["Finance API<br/>ASP.NET Core 8"]
	api -- "EF Core / Dapper" --> db[("PostgreSQL 17<br/>or SQL Server 2022")]

	subgraph docker ["Docker Compose (finance-app-api/)"]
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
	participant H as RegistrarUsuario<br/>CommandHandler
	participant S as UsuarioService<br/>(domain)
	participant R as UsuarioRepository<br/>(EF Core / Dapper)
	participant DB as Database

	U->>UI: fill in the form
	UI->>UI: reactive form validators
	UI->>C: POST /api/User
	C->>M: Send(RegistrarUsuarioCommand)
	M->>H: Handle(command, ct)
	H->>H: FluentValidation (rule set PARA_CREAR)
	H->>H: hash password (IHasherProvider)
	H->>H: new Usuario(...) validates invariants
	H->>S: RegistrarUsuarioAsync(usuario, ct)
	S->>R: ExisteNombreUsuarioAsync / ExisteEmailAsync
	S->>R: SaveAsync(usuario, ct)
	R-->>S: rehydrated Usuario with Id
	S->>R: SaveChangesAsync(ct)
	R->>DB: INSERT (sequential Guid)
	S-->>H: Usuario
	H-->>C: UsuarioDto (AutoMapper)
	C-->>UI: 200 OK
```

A validation failure at any step throws. `ExceptionMiddleware` turns it into `400 Bad Request` with the messages, so controllers and handlers have no try/catch.

### Domain model

The ubiquitous language is Spanish (`Usuario`, `Persona`, `CuentaContable`, `NotaContable`). The full diagram lives in [`docs/diagrams/domain/DomainModel.mmd`](docs/diagrams/domain/DomainModel.mmd).

```mermaid
classDiagram
	class Usuario {
		Guid Id
		string Nombre
		string NombreUsuario
		string Email
		string Contrasenia «hash»
		bool EsActivo
		Actualizar(nombre, nombreUsuario, email)
		Activar()
		Desactivar()
	}
	class Persona {
		Guid Id
		string Nombre
		string PrimerApellido
		Actualizar(...)
	}
	class CuentaContable {
		Guid Id
		string Nombre
		TipoCuenta Tipo
		decimal Saldo
		Moneda Moneda
		DateOnly FechaCorte
		Actualizar(...)
	}
	class NotaContable {
		Guid Id
		float Valor
		TipoNota Tipo
		string? Comentario
		Actualizar(valor, tipo, comentario)
	}
	class TipoCuenta {
		<<enumeration>>
		Debito
		Credito
		Deuda
		Inversion
	}
	class Moneda {
		<<enumeration>>
		USD
		COP
	}
	class TipoNota {
		<<enumeration>>
		Debito
		Credito
	}
	Persona "1" --> "0..*" CuentaContable : owns
	CuentaContable "1" --> "0..*" NotaContable : contains
	CuentaContable ..> TipoCuenta
	CuentaContable ..> Moneda
	NotaContable ..> TipoNota
```

### Front end

The UI is an Angular 22 single-page application built with the current Angular idioms: standalone components, `inject()` instead of constructor injection, `OnPush` change detection, typed reactive forms and `HttpClient` with the Fetch backend. Features live under `src/app/features/` and HTTP access is isolated in services under `src/app/services/`, so components never call the API directly.

## Practices and patterns

### Domain-Driven Design

- **Rich domain models.** Each model protects its invariants. It has exactly two constructors: a *create* constructor that normalizes and validates the input, and a *rehydrate* constructor used only by persistence mappers. Edits go through a single `Actualizar(...)` method that validates every changed field before assigning any, so a model never ends up half-updated.
- **Domain services** (`[Service] sealed class … : Service`) orchestrate operations that span a model and its repository, such as checking that a user name is unique.
- **Ports and adapters.** The domain declares `IRepository<T>`, `IUsuarioRepository`, `IHasherProvider`, `IDateTimeProvider`, `ILoggerService`. Data and Infrastructure implement them.
- **Persistence ignorance.** Domain models and persistence entities are separate types. Stateless mappers convert between them, so EF Core and Dapper share the same entities and the domain has no ORM attributes.
- **Ubiquitous language** in Spanish for domain identifiers. The generic technical code is in English.

### CQRS with MediatR

Every write is an explicit command (`RegistrarUsuarioCommand`, `RegistrarCuentaContableCommand`, `RegistrarNotaContableCommand`) handled by a single `IRequestHandler`. Controllers only dispatch commands, so the HTTP layer stays thin and each use case is one small, testable class. The read side (queries) has not been built yet; it will follow the same pattern as `…Query` + handler.

### Vertical slices

Application code is grouped by feature (`Features/Usuarios`, `Features/CuentasContables`, `Features/Notas`), not by technical type. Everything a use case needs (command, handler, validation rules, DTO, mapping profile) sits in one folder.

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
2. **FluentValidation** rule sets (`PARA_CREAR`, `PARA_MODIFICAR`, `SOLO_ID`…) reject bad commands before any domain code runs.
3. **Domain models** validate again and check what only they know (letters-only names, a valid password hash).

### SOLID and code quality

- **Single responsibility:** one handler per use case, one repository per model, one mapper per entity.
- **Open/closed:** a new database is a new provider project with its own `Add…` extension, not a change to the domain.
- **Dependency inversion:** Application and Domain depend on interfaces; concrete classes are chosen in the composition root.
- **Explicit dependencies:** compile-time package and project references don't flow transitively (`Directory.Build.props`). Each project declares what it uses, and [ReferenceTrimmer](https://github.com/dfederm/ReferenceTrimmer) flags unused references.
- **Central Package Management:** every NuGet version lives in [`Directory.Packages.props`](finance-app-api/Directory.Packages.props).
- **Async all the way:** every async method takes a `CancellationToken` and passes it down.

### Testing

157 xUnit tests across four projects: domain invariants (98), EF Core mapping, model and migrations (33), application handlers (15), and architecture rules (11). Tests follow `MethodName_WhenCondition_ShouldExpectedResult` with Arrange/Act/Assert. The Angular project uses Vitest.

### Security

- Passwords are hashed in the application layer before the domain model is built; the domain only accepts a valid hash.
- JWT bearer authentication and per-origin CORS policies are configured from settings.
- Secrets come from environment variables or a `.env` file that isn't committed; the defaults are for local development only.
- Dependencies are patched when advisories appear ([ADR-0006](docs/adr/0006-automapper-upgrade-cve-2026-32933.md)).

### Documented decisions

Architecture decisions are recorded as ADRs in [`docs/adr/`](docs/adr/), user stories in [`docs/stories/`](docs/stories/) and the refactor history in [`docs/BITACORA.md`](docs/BITACORA.md).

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
│   └── src/app/{features,services}
├── docker-compose.yml          UI + API + PostgreSQL
├── docker-compose.mssql.yml    Override: SQL Server instead of PostgreSQL
├── README_DOCKER.md
└── docs/
    ├── adr/                    Architecture decision records
    ├── stories/                User stories (HU-*)
    ├── diagrams/               Mermaid diagrams
    └── BITACORA.md             Refactor log and pending work
```
