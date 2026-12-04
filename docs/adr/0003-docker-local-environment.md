# ADR-0003: Docker Compose Local Environment

**Status:** Accepted
**Date:** 2026-11-29
**Supersedes:** ADRs 0001–0005 of branch `refactor/refactor-old` (Docker compatibility with Visual Studio 2026)
**Amended by:** [ADR-0007](0007-postgresql-provider.md). PostgreSQL 17 is now the default database; SQL Server moved to `docker-compose.mssql.yml`. [ADR-0011](0011-single-compose.md): the compose files moved to the repository root, the UI got its own container and the Visual Studio container project was removed

## 1. Context

The old branch `refactor/refactor-old` fixed the Docker setup over five overlapping ADRs: .NET 8 images, service names without the `Gbso` prefix, Visual Studio 2026 compatibility, and version alignment. The current branch rewrote its history and moved the API to `finance-app-api/src/…`, but it kept an older Docker setup that no longer worked:

- `src/Finance.Api/Dockerfile` used the `aspnet:6.0`/`sdk:6.0` images for a `net8.0` app. It also didn't copy `Finance.Data`, the EF providers, Dapper, or the build files (`Directory.Build.props`, `Directory.Packages.props`, `nuget.config`) that restore needs.
- The compose files kept the old names (`finance.wal`, `Finance.Wal/Dockerfile`, `gbso.finance.*`). They also ran PostgreSQL, but the PostgreSql provider throws at startup.
- `Finance.Api.csproj` pointed at `..\docker-compose.dcproj`, which resolves to `src/` instead of `finance-app-api/`.
- The containers got no settings in the shape `AppSettings` expects, so the API couldn't start.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Build context | `finance-app-api/`, for both `docker compose` and Visual Studio (`DockerfileContext=..\..`), so the image sees the central package and build configuration |
| Dockerfile | .NET 8 images. Copies the `.csproj` files and build config first, so the restore stays cached. Then copies `src/` and `assets/`. Runs as the non-root `app` user on port 8080 |
| Database | `mcr.microsoft.com/mssql/server:2022-latest`, the provider the app supports (`DbType=MSSQL`). It has a healthcheck, and the API starts only once it's healthy |
| Configuration | Environment variables in the shape of `AppSettings` (`MainDbConnectionName`, `DbConnections__main__*`, `AuthOptions__*`, `AllowCors__0__*`). Secrets come from `${MSSQL_SA_PASSWORD}`, `${AUTH_SIGNING_KEY}` and `${UI_ORIGIN}`, with defaults meant only for development |
| Override | Development settings only: fixed container names, ports `8080` (API, Swagger) and `1433` (SQL Server). No HTTPS certificates, so `docker compose up` works without Visual Studio |
| Names | Services `finance.api` and `finance.database` in compose, `.dcproj` and `launchSettings.json` |
| Host | The team runs Docker Engine inside WSL (Ubuntu), not Docker Desktop. Commands run from WSL on `/mnt/c/...` |

## 3. Consequences

- `docker compose up --build` brings up the API and SQL Server. See `finance-app-api/README_DOCKER.md`.
- **The database starts empty: there are no EF migrations yet.** `WebApiPosBuild` runs `Migrate()`, which has nothing to apply, so endpoints that touch the database fail until the first migration exists.
- The default secrets in `docker-compose.yml` are for development only. Any other environment must set them in `.env` or in its environment.
- Five overlapping ADRs are replaced by one that describes the setup as it is now.
