# ADR-0007: PostgreSQL Provider

**Status:** Accepted
**Date:** 2026-11-29
**Amends:** [ADR-0003](0003-docker-local-environment.md) (database used by Docker Compose)

## 1. Context

`DbType.PostgreSql` existed in the settings, but `EfCoreExtension.AddEntityFrameworkContext` had only a commented-out `case`, so the API threw a `ConfigurationException` at startup. Each provider already has its own layer (`Finance.Data.EfCore.MSSQL`, `Finance.Data.EfCore.InMemory`, `Finance.Data.Dapper.MSSQL`), and the whole model lives in `MainEfContext<TContext>`. The entity configurations use no SQL Server-specific SQL. Two points in the model did depend on the engine:

- `Account.CutoffDate` was a `DateTime`. Npgsql 6+ maps `DateTime` to `timestamptz` and refuses to write values whose `Kind` is not `Utc`. A date that arrives through JSON (`"2026-11-30"`) has `Kind=Unspecified`, so creating an account would fail.
- `User.UserName` and `User.Email` are unique. SQL Server's default collation is case-insensitive, but PostgreSQL compares case-sensitively. On PostgreSQL, `Ana@x.com` and `ana@x.com` would be accepted as two different users.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Layer | New project `Finance.Data.EfCore.PostgreSql`, which references only `Finance.Data.EfCore`, like the SQL Server layer. It holds `PostgreSqlDbContext` (empty: the model comes from the base context), `PostgreSqlDbContextFactory` (design time) and `AddEntityFrameworkPostgreSqlContext`. `EfCoreExtension` registers it for `DbType.PostgreSql`. `ArchitectureTests` allows it |
| Package | `Npgsql.EntityFrameworkCore.PostgreSQL` 9.0.4, which matches EF Core 9.0.x and runs on `net8.0` (since 2026-12-28: 10.0.x with EF Core 10 on `net10.0`) |
| Cut-off date | `CutoffDate` becomes `DateOnly` in the domain, entity, DTO and validation rules. It is only a date. EF Core 8+ maps `DateOnly` to `date` on both SQL Server and PostgreSQL, so the domain stays free of provider rules |
| User name and email | The domain normalizes both: `User.NormalizeIdentifier` trims and lowercases them in the create constructor and in `Update`. Uniqueness no longer depends on each engine's collation. The person's name keeps its case |
| Migrations | Each provider keeps its own migrations in its own project, because column types differ. PostgreSQL starts with `InitialCreate`. The design-time factory reads the connection string from `FINANCE_POSTGRESQL_MIGRATIONS`, with the docker-compose database as the default. `PostgreSqlModelTests` fails if the model has changes without a migration |
| Table names | Same names as in SQL Server (`"Users"`, `"Accounts"`…). There is no snake_case convention, so SQL written by hand needs the quotes |
| Docker | PostgreSQL 17 is the default database in `docker-compose.yml` (`DbType=PostgreSql`, port 5432, volume `pgdata`). SQL Server moves to `docker-compose.mssql.yml`, which is applied on top of the other files. See `finance-app-api/README_DOCKER.md` |

## 3. Consequences

- `docker compose up --build` brings up the API on PostgreSQL. At startup it applies `InitialCreate`, and the schema is created with no manual steps.
- A change to the model needs one migration per provider in use. For PostgreSQL, the test reminds you.
- SQL Server and Dapper still have no migrations. Their database starts empty.
- User names and emails that were already stored with uppercase letters are not converted. There was no persisted data, because no migrations existed before.
- Searches by user name or email must normalize their input with `User.NormalizeIdentifier`. `UserService` already passes values that come from the model.
- Dapper is still SQL Server only. Supporting Dapper on PostgreSQL would need its own `Finance.Data.Dapper.PostgreSql` layer.
