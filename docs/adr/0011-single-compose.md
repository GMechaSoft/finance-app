# ADR-0011: One Compose File for the Whole Application

**Status:** Accepted
**Date:** 2026-12-03
**Amends:** [ADR-0003](0003-docker-local-environment.md)

## 1. Context

The compose files lived in `finance-app-api/` and only ran the API and the database; the UI had to run with `npm start`. They were also tied to Visual Studio: `docker-compose.dcproj` (in the solution), a `docker-compose.override.yml` that Visual Studio applies, a root `launchSettings.json` with a "Docker Compose" profile, a "Docker" launch profile, `DockerComposeProjectPath`/`DockerfileContext` in `Finance.Api.csproj`, the `Microsoft.VisualStudio.Azure.Containers.Tools.Targets` package and a `.dcproj` workaround in `Directory.Build.props`. The project is now worked on with VS Code and other editors.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Location | `docker-compose.yml` and `docker-compose.mssql.yml` at the repository root. Build contexts: `finance-app-api/` (API, unchanged) and `finance-app-ui/` (UI) |
| Files | One base file with the development settings merged in (the override is gone), plus `docker-compose.mssql.yml` to switch the database. No file per environment yet |
| UI container | Multi-stage `finance-app-ui/Dockerfile`: `node:24-alpine` runs `npm ci` and the production `ng build`; `nginxinc/nginx-unprivileged:stable-alpine` (non-root, port 8080) serves it |
| API access from the UI | nginx proxies `/api/` to `finance.api:8080`, the same path `proxy.conf.json` uses in development, so the UI code keeps relative URLs and needs no CORS. The upstream is resolved per request through Docker's DNS, so nginx starts even before the API |
| Ports | UI `4200`, API `8080` (Swagger), PostgreSQL `5432`, all overridable (`UI_PORT`, `API_PORT`, `DB_PORT`) |
| Visual Studio | The container project and its hooks are removed (files and settings listed in the context). `Properties/launchSettings.json` keeps the plain `Finance.Api` profile |

## 3. Consequences

- `docker compose up -d --build` at the root runs the whole application. See `README_DOCKER.md`.
- Visual Studio no longer offers "Docker Compose" debugging; any editor uses the same CLI commands. Debugging the API runs it on the host (`dotnet run`) against the database container.
- The project name is fixed (`name: finance-app`): the volume of a database created from `finance-app-api/` (`finance-app-api_pgdata`) is not reused. It had to be recreated anyway for the 2026-12-03 migration.
- HTTPS is still out of scope inside the containers.
