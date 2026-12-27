# Docker

*[Versión en español](docs/es/README_DOCKER.md)*

One compose file at the repository root brings up the whole application: **PostgreSQL 17**, the **API**, the **UI** and **pgAdmin** to inspect the database. SQL Server 2022 is an alternative database (see [Switch to SQL Server](#switch-to-sql-server)). Decisions: [ADR-0003](docs/adr/0003-docker-local-environment.md), [ADR-0007](docs/adr/0007-postgresql-provider.md) and [ADR-0011](docs/adr/0011-single-compose.md).

## Requirements

Docker Engine with Compose 2.24 or later. On the Windows machine Docker Engine runs inside WSL (Ubuntu), not Docker Desktop: run the commands from WSL. Every command runs from the repository root.

## Usage

```bash
docker compose up -d --build        # builds both images and starts finance.database, finance.api, finance.ui and finance.pgadmin
docker compose logs -f finance.api  # API logs
docker compose ps                   # status
docker compose down                 # stops everything (add -v to delete the data)
```

| Container | Image | URL | Notes |
|-----------|-------|-----|-------|
| `finance.ui` | `finance-ui` (`finance-app-ui/Dockerfile`) | <http://localhost:4200> | nginx (unprivileged, port 8080 inside) serves the Angular production build and proxies `/api/` to `finance.api:8080`, so the browser uses a single origin |
| `finance.api` | `finance-api` (`finance-app-api/src/Finance.Api/Dockerfile`, context `finance-app-api/`) | <http://localhost:8080>, Swagger at `/swagger` | Swagger only in Development (`API_ENVIRONMENT`). Applies the PostgreSQL migrations on startup |
| `finance.database` | `postgres:17` | `localhost:5432`, database `Finance`, user `postgres` | Data in volume `pgdata`. Console: `docker compose exec finance.database psql -U postgres -d Finance` |
| `finance.pgadmin` | `dpage/pgadmin4:9` | <http://localhost:5050> (only from this machine) | Desktop mode: no pgAdmin login. Server "Finance (compose)" is registered from `docker/pgadmin/servers.json` and connects without asking for the password (pgpass written from `POSTGRES_*` on every start). Its own settings live in volume `pgadmin-data`. Not started with `docker-compose.mssql.yml` |

Sign in with `POST /api/Auth/login` (or `POST /api/User` to register first) and paste the token in Swagger's "Authorize" button (ADR-0008).

To develop the UI with live reload, start only the back end (`docker compose up -d finance.api`) and run `npm start` in `finance-app-ui/`: its `proxy.conf.json` sends `/api` to `localhost:8080`. WSL forwards the ports to Windows.

To build one image alone:

```bash
docker build -f finance-app-api/src/Finance.Api/Dockerfile -t finance-api finance-app-api
docker build -t finance-ui finance-app-ui
```

## Configuration

The API reads its configuration from environment variables with the shape of `AppSettings`; they are in `docker-compose.yml`. The values you would change come from compose variables:

| Compose variable | Use | Default (development only) |
|------------------|-----|----------------------------|
| `POSTGRES_USER` / `POSTGRES_PASSWORD` | PostgreSQL user and password, also in the connection string | `postgres` / `postgres` |
| `MSSQL_SA_PASSWORD` | `sa` password, only with `docker-compose.mssql.yml` | `Finance#Dev2026` |
| `AUTH_SIGNING_KEY` | JWT signing key (`AuthOptions__SigningKey`); at least 32 bytes or the API does not start | local key |
| `AUTH_REMEMBERED_SESSION` | How long "Mantener sesión iniciada" lasts from the sign in ([ADR-0024](docs/adr/0024-kept-sessions.md)) | `7.00:00:00` |
| `AUTH_SECURE_COOKIE` | `true` when the web app is served over HTTPS; over plain HTTP the browser would not keep the cookie | `false` |
| `API_ENVIRONMENT` | `ASPNETCORE_ENVIRONMENT` of the API (`Development` turns Swagger on) | `Development` |
| `UI_ORIGIN` | CORS origin; only needed when the UI does not go through the nginx proxy (e.g. `npm start`) | `http://localhost:4200` |
| `UI_PORT` / `API_PORT` / `DB_PORT` / `PGADMIN_PORT` | Published host ports (pgAdmin on `127.0.0.1` only) | `4200` / `8080` / `5432` / `5050` |

To change them, create a `.env` next to `docker-compose.yml` (it is in `.gitignore`):

```env
POSTGRES_PASSWORD=Another#Password1
AUTH_SIGNING_KEY=a-long-key-of-at-least-32-bytes
```

`DbConnections__main__DbType` in the `finance.api` service picks the engine: `PostgreSql`, `MSSQL`, `Dapper` (SQL Server with the Dapper user repository) or `InMemory`.

## Real data next to the test data

Two instances can run at once, each with its own containers, database and volume:

| | Test | Real |
|---|---|---|
| Command | `docker compose …` | `docker compose --env-file .env.real …` |
| Containers | `finance.*` | `finance-real.*` |
| Volume | `finance-app_pgdata` | `finance-real-pgdata`, external: not even `down -v` deletes it |
| Images | `finance-api`, `finance-ui` | `finance-api:real`, `finance-ui:real`, so a test build does not change them |
| Published ports | UI, API, PostgreSQL, pgAdmin | Only the UI, on the local network too |

`docker-compose.real.yml` is applied on top of `docker-compose.yml`. First time:

```bash
docker volume create finance-real-pgdata
cat > .env.real <<EOF
COMPOSE_PROJECT_NAME=finance-real
COMPOSE_FILE=docker-compose.yml:docker-compose.real.yml
UI_PORT=4200
POSTGRES_PASSWORD=$(openssl rand -hex 24)
AUTH_SIGNING_KEY=$(openssl rand -hex 48)
EOF
docker compose --env-file .env.real up -d --build
```

The test UI needs another port, in `.env`: `UI_PORT=4201` (open to the local network; `127.0.0.1:4201` keeps it on this computer). The test instance uses the public development secrets, so keep it to a network you trust. PostgreSQL only reads `POSTGRES_PASSWORD` when the volume is empty, so do not change it afterwards.

A sign in on the real instance lasts 1 hour. To change it, add `AUTH_EXPIRE_TIMESPAN` (`d.hh:mm:ss`, e.g. `7.00:00:00` for a week) to `.env.real` and recreate the API. The web app forgets the session anyway when the tab is closed, and a token cannot be revoked: changing `AUTH_SIGNING_KEY` invalidates all of them.

```bash
scripts/real-db.sh backup            # backups/finance-real-<date>.dump (ignored by git)
scripts/real-db.sh restore <file>    # asks first, and backs up the current data before replacing it
scripts/real-db.sh backup && docker compose --env-file .env.real up -d --build   # update to the code of this folder
```

## Resetting the database

The migration `AutenticacionPropiedadYFechaDeNota` (2026-12-03) links every person to a user. A database created before it cannot be migrated, and users with the old SHA-256 password cannot sign in. Recreate it and register again:

```bash
docker compose down -v && docker compose up -d --build
```

## Switch to SQL Server

`docker-compose.mssql.yml` replaces the database with SQL Server 2022 and changes the API's `DbType` and connection string. It is applied on top of `docker-compose.yml`:

```bash
docker compose -f docker-compose.yml -f docker-compose.mssql.yml up -d --build
docker compose -f docker-compose.yml -f docker-compose.mssql.yml down
```

To avoid repeating the `-f`, set `COMPOSE_FILE` in the `.env`; then `docker compose up` uses SQL Server:

```env
COMPOSE_FILE=docker-compose.yml:docker-compose.mssql.yml
```

- SQL Server listens on `localhost,1433`, user `sa`. Its data goes to the `mssqldata` volume, separate from `pgdata`.
- `docker-compose.mssql.yml` uses `!override` (Compose 2.24 or later) so no PostgreSQL variables, volumes or ports remain in the container.
- **SQL Server has no migrations yet**, so the `Finance` database is created empty and the endpoints that use it fail. Before using it, create the first migration in `finance-app-api/src/Finance.Data.EfCore.MSSQL` (see [Migrations](#migrations)).

For the in-memory database, set `DbConnections__main__DbType` to `InMemory` in `docker-compose.yml`. `finance.database` still starts, but the API does not use it.

## Migrations

Each provider has its own migrations, in its own project, because column types differ. When the model changes, add a migration for **every** provider in use. Run from `finance-app-api/`:

```bash
# PostgreSQL. Generating needs no database. For "database update" the connection string comes from
# FINANCE_POSTGRESQL_MIGRATIONS or, if it is not set, from the compose database (localhost:5432).
dotnet ef migrations add <Name> --project src/Finance.Data.EfCore.PostgreSql --startup-project src/Finance.Data.EfCore.PostgreSql --output-dir Migrations
```

`PostgreSqlModelTests.Model_WhenComparedWithMigrations_ShouldHaveNoPendingChanges` fails if the model changed and the PostgreSQL migration is missing.

## Known limitations

- SQL Server and Dapper have no migrations yet (see above).
- No HTTPS inside the containers: nginx and the API listen on HTTP. Put a TLS-terminating proxy in front for anything beyond local use.
- The development defaults (passwords, signing key) are public in this file: set real ones in `.env` anywhere else.
