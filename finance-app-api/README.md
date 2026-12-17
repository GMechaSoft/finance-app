# Finance API

*[Versión en español](../docs/es/finance-app-api/README.md)*

ASP.NET Core 8 API for the Finance app. The Angular UI lives in `../finance-app-ui` and the ADRs, user stories and work log in `../docs`.

The code that used to come from the `Clean.Sdk` package now lives inside the `Finance.*` projects (each one keeps its reusable part in an `Sdk/` folder), so no local NuGet feed is needed.

## Requirements

- .NET SDK 9.0.200 or later (it must read `.slnx`; the projects target `net8.0`).
- Docker Engine, only to run the API with a real database (see [README_DOCKER.md](../README_DOCKER.md)).
- `dotnet-ef`, only to add migrations (`dotnet tool install --global dotnet-ef`).

## Projects

| Project | Role |
|---------|------|
| `src/Finance.Api` | Web host and controllers. References only Application and Infrastructure. |
| `src/Finance.Application` | MediatR vertical slices (`Features/<Feature>/`): commands, handlers, DTOs, FluentValidation rules, AutoMapper profiles. |
| `src/Finance.Domain` | Models with their own invariants, domain services, ports. No dependencies. |
| `src/Finance.Data` | Persistence entities and entity ↔ model mappers. |
| `src/Finance.Data.EfCore` | EF Core context, configurations and repositories. |
| `src/Finance.Data.EfCore.{PostgreSql,MSSQL,InMemory}` | EF Core providers (PostgreSQL holds the migrations). |
| `src/Finance.Data.Dapper.MSSQL` | Dapper repository for users on SQL Server. |
| `src/Finance.Infrastructure` | Composition root: settings, DI, JWT, CORS, middleware, providers. |
| `tests/Finance.{Domain,Data.EfCore,Application,Api}.XUnit` | Unit tests; `Finance.Api.XUnit` enforces the layer boundaries. |

## Conventions

- Tab indentation, UTF-8 encoding (`.editorconfig`).
- Package versions live in `Directory.Packages.props` (Central Package Management), not in the `.csproj` files.
- Every project declares the packages and projects it uses: compile assets and project references don't flow transitively (`Directory.Build.props`).

## Build and test

```bash
dotnet build finance-app-api.slnx
dotnet test  finance-app-api.slnx
dotnet test  finance-app-api.slnx --filter "FullyQualifiedName~ClassName.MethodName"
```

## Run locally

`AppSettings` reads its configuration from environment variables (the JSON files under `assets/api-assets` are not loaded). Without them startup fails with `Setting 'MainDbConnectionName' is required.`. The quickest way is the in-memory provider:

```bash
export MainDbConnectionName=main
export DbConnections__main__DbType=InMemory          # PostgreSql | MSSQL | Dapper | InMemory
export DbConnections__main__ConnectionString=Finance # database name for InMemory, connection string otherwise
export AuthOptions__Issuer=finance-api
export AuthOptions__Audience=finance-ui
export AuthOptions__SigningKey=local-development-signing-key-at-least-32-bytes
export AuthOptions__ExpireTimeSpan=01:00:00
export AllowCors__0__Name=finance-ui
export AllowCors__0__Origin=http://localhost:4200
export AllowCors__0__Methods__0='*'

dotnet run --project src/Finance.Api
```

The API listens on `http://localhost:5210` and `https://localhost:7146`; Swagger is at `/swagger` (Development only).

On startup the API applies the EF migrations of the main connection (PostgreSQL, MSSQL and Dapper; for InMemory it creates the database with the seeded catalogs).

## Run with Docker

The compose file is at the repository root and brings up the UI, the API and PostgreSQL:

```bash
cd ..                          # repository root
docker compose up -d --build   # UI on :4200, API on :8080, PostgreSQL 17 on :5432
```

SQL Server, environment variables and other details are in [README_DOCKER.md](../README_DOCKER.md).

## EF Core migrations

There is one migration set per provider, in the provider's project. Only PostgreSQL has one so far; create the first MSSQL migration before using `MSSQL` or `Dapper`, otherwise the database stays empty. When the model changes, add a migration for every provider in use.

```bash
# PostgreSQL
dotnet ef migrations add <Name> --project src/Finance.Data.EfCore.PostgreSql --startup-project src/Finance.Data.EfCore.PostgreSql --output-dir Migrations

# SQL Server
dotnet ef migrations add <Name> --project src/Finance.Data.EfCore.MSSQL --startup-project src/Finance.Api
```

## Further reading

- `../docs/adr/`: architecture decisions.
- `../docs/WORK_LOG.md`: work log, decisions and pending work.
- `docs/ARCHITECTURE.md` predates the refactor and still mentions `Clean.Sdk`; `../CLAUDE.md` is the up-to-date description.
