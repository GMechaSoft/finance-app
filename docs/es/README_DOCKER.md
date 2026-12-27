# Docker

> Traducción de la versión original en [inglés](../../README_DOCKER.md).

Un solo archivo de compose en la raíz del repositorio levanta toda la aplicación: **PostgreSQL 17**, la **API**, la **web** y **pgAdmin** para mirar la base. SQL Server 2022 es una base alternativa (ver [Cambiar a SQL Server](#cambiar-a-sql-server)). Decisiones: [ADR-0003](adr/0003-docker-local-environment.md), [ADR-0007](adr/0007-postgresql-provider.md) y [ADR-0011](adr/0011-single-compose.md).

## Requisitos

Docker Engine con Compose 2.24 o posterior. En la máquina con Windows, Docker Engine se ejecuta dentro de WSL (Ubuntu), no Docker Desktop: ejecuta los comandos desde WSL. Todos los comandos se ejecutan desde la raíz del repositorio.

## Uso

```bash
docker compose up -d --build        # construye las dos imágenes y arranca finance.database, finance.api, finance.ui y finance.pgadmin
docker compose logs -f finance.api  # registros de la API
docker compose ps                   # estado
docker compose down                 # detiene todo (añade -v para borrar los datos)
```

| Contenedor | Imagen | URL | Notas |
|-----------|-------|-----|-------|
| `finance.ui` | `finance-ui` (`finance-app-ui/Dockerfile`) | <http://localhost:4200> | nginx (sin privilegios, puerto 8080 por dentro) sirve el build de producción de Angular y redirige `/api/` a `finance.api:8080`, así que el navegador usa un solo origen |
| `finance.api` | `finance-api` (`finance-app-api/src/Finance.Api/Dockerfile`, contexto `finance-app-api/`) | <http://localhost:8080>, Swagger en `/swagger` | Swagger solo en Development (`API_ENVIRONMENT`). Aplica las migraciones de PostgreSQL al arrancar |
| `finance.database` | `postgres:17` | `localhost:5432`, base `Finance`, usuario `postgres` | Datos en el volumen `pgdata`. Consola: `docker compose exec finance.database psql -U postgres -d Finance` |
| `finance.pgadmin` | `dpage/pgadmin4:9` | <http://localhost:5050> (solo desde esta máquina) | Modo escritorio: sin inicio de sesión en pgAdmin. El servidor "Finance (compose)" se registra desde `docker/pgadmin/servers.json` y se conecta sin pedir la contraseña (pgpass escrito con `POSTGRES_*` en cada arranque). Sus propios ajustes están en el volumen `pgadmin-data`. No arranca con `docker-compose.mssql.yml` |

Inicia sesión con `POST /api/Auth/login` (o `POST /api/User` para registrarte primero) y pega el token en el botón "Authorize" de Swagger (ADR-0008).

Para desarrollar la web con recarga automática, arranca solo el backend (`docker compose up -d finance.api`) y ejecuta `npm start` en `finance-app-ui/`: su `proxy.conf.json` envía `/api` a `localhost:8080`. WSL reenvía los puertos a Windows.

Para construir una sola imagen:

```bash
docker build -f finance-app-api/src/Finance.Api/Dockerfile -t finance-api finance-app-api
docker build -t finance-ui finance-app-ui
```

## Configuración

La API lee su configuración de variables de entorno con la forma de `AppSettings`; están en `docker-compose.yml`. Los valores que cambiarías vienen de variables de compose:

| Variable de compose | Uso | Por defecto (solo desarrollo) |
|------------------|-----|----------------------------|
| `POSTGRES_USER` / `POSTGRES_PASSWORD` | Usuario y contraseña de PostgreSQL, también en la cadena de conexión | `postgres` / `postgres` |
| `MSSQL_SA_PASSWORD` | Contraseña de `sa`, solo con `docker-compose.mssql.yml` | `Finance#Dev2026` |
| `AUTH_SIGNING_KEY` | Clave de firma del JWT (`AuthOptions__SigningKey`); al menos 32 bytes o la API no arranca | clave local |
| `AUTH_REMEMBERED_SESSION` | Cuánto dura «Mantener sesión iniciada» desde el inicio de sesión ([ADR-0024](adr/0024-kept-sessions.md)) | `7.00:00:00` |
| `AUTH_SECURE_COOKIE` | `true` cuando la web se sirve por HTTPS; por HTTP el navegador no guardaría la cookie | `false` |
| `API_ENVIRONMENT` | `ASPNETCORE_ENVIRONMENT` de la API (`Development` activa Swagger) | `Development` |
| `UI_ORIGIN` | Origen de CORS; solo hace falta cuando la web no pasa por el proxy de nginx (por ejemplo, `npm start`) | `http://localhost:4200` |
| `UI_PORT` / `API_PORT` / `DB_PORT` / `PGADMIN_PORT` | Puertos publicados en el host (pgAdmin solo en `127.0.0.1`) | `4200` / `8080` / `5432` / `5050` |

Para cambiarlos, crea un `.env` junto a `docker-compose.yml` (está en `.gitignore`):

```env
POSTGRES_PASSWORD=Another#Password1
AUTH_SIGNING_KEY=a-long-key-of-at-least-32-bytes
```

`DbConnections__main__DbType` en el servicio `finance.api` elige el motor: `PostgreSql`, `MSSQL`, `Dapper` (SQL Server con el repositorio de usuarios de Dapper) o `InMemory`.

## Datos reales junto a los de prueba

Pueden funcionar dos instancias a la vez, cada una con sus contenedores, su base y su volumen:

| | Pruebas | Real |
|---|---|---|
| Comando | `docker compose …` | `docker compose --env-file .env.real …` |
| Contenedores | `finance.*` | `finance-real.*` |
| Volumen | `finance-app_pgdata` | `finance-real-pgdata`, externo: ni `down -v` lo borra |
| Imágenes | `finance-api`, `finance-ui` | `finance-api:real`, `finance-ui:real`, así que construir la de pruebas no las cambia |
| Puertos publicados | Web, API, PostgreSQL, pgAdmin | Solo la web, también en la red local |

`docker-compose.real.yml` se aplica sobre `docker-compose.yml`. La primera vez:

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

La web de pruebas necesita otro puerto, en `.env`: `UI_PORT=4201` (abierto a la red local; `127.0.0.1:4201` la deja solo en este equipo). La instancia de pruebas usa los secretos públicos de desarrollo, así que úsala solo en una red de confianza. PostgreSQL solo lee `POSTGRES_PASSWORD` cuando el volumen está vacío, así que no la cambies después.

Un inicio de sesión en la instancia real dura 1 hora. Para cambiarlo, añade `AUTH_EXPIRE_TIMESPAN` (`d.hh:mm:ss`, p. ej. `7.00:00:00` para una semana) a `.env.real` y recrea la API. De todos modos la web olvida la sesión al cerrar la pestaña, y un token no se puede revocar: cambiar `AUTH_SIGNING_KEY` los invalida todos.

```bash
scripts/real-db.sh backup            # backups/finance-real-<fecha>.dump (git lo ignora)
scripts/real-db.sh restore <file>    # pregunta antes, y guarda una copia de los datos actuales antes de sustituirlos
scripts/real-db.sh backup && docker compose --env-file .env.real up -d --build   # actualizar al código de esta carpeta
```

## Reiniciar la base de datos

La migración `AutenticacionPropiedadYFechaDeNota` (2026-12-03) liga cada persona a un usuario. Una base creada antes no se puede migrar, y los usuarios con la contraseña SHA-256 vieja no pueden iniciar sesión. Recréala y regístrate de nuevo:

```bash
docker compose down -v && docker compose up -d --build
```

## Cambiar a SQL Server

`docker-compose.mssql.yml` sustituye la base por SQL Server 2022 y cambia el `DbType` y la cadena de conexión de la API. Se aplica sobre `docker-compose.yml`:

```bash
docker compose -f docker-compose.yml -f docker-compose.mssql.yml up -d --build
docker compose -f docker-compose.yml -f docker-compose.mssql.yml down
```

Para no repetir los `-f`, define `COMPOSE_FILE` en el `.env`; entonces `docker compose up` usa SQL Server:

```env
COMPOSE_FILE=docker-compose.yml:docker-compose.mssql.yml
```

- SQL Server escucha en `localhost,1433`, usuario `sa`. Sus datos van al volumen `mssqldata`, separado de `pgdata`.
- `docker-compose.mssql.yml` usa `!override` (Compose 2.24 o posterior) para que no quede en el contenedor ninguna variable, volumen ni puerto de PostgreSQL.
- **SQL Server todavía no tiene migraciones**, así que la base `Finance` se crea vacía y los endpoints que la usan fallan. Antes de usarlo, crea la primera migración en `finance-app-api/src/Finance.Data.EfCore.MSSQL` (ver [Migraciones](#migraciones)).

Para la base en memoria, pon `DbConnections__main__DbType` en `InMemory` en `docker-compose.yml`. `finance.database` arranca igualmente, pero la API no la usa.

## Migraciones

Cada proveedor tiene sus propias migraciones, en su propio proyecto, porque los tipos de columna cambian. Cuando cambia el modelo, añade una migración para **cada** proveedor en uso. Ejecuta desde `finance-app-api/`:

```bash
# PostgreSQL. Generarla no necesita base de datos. En "database update" la cadena de conexión viene de
# FINANCE_POSTGRESQL_MIGRATIONS o, si no está definida, de la base de compose (localhost:5432).
dotnet ef migrations add <Name> --project src/Finance.Data.EfCore.PostgreSql --startup-project src/Finance.Data.EfCore.PostgreSql --output-dir Migrations
```

`PostgreSqlModelTests.Model_WhenComparedWithMigrations_ShouldHaveNoPendingChanges` falla si el modelo cambió y falta la migración de PostgreSQL.

## Limitaciones conocidas

- SQL Server y Dapper todavía no tienen migraciones (ver arriba).
- Sin HTTPS dentro de los contenedores: nginx y la API escuchan en HTTP. Para algo más que uso local, pon delante un proxy que termine TLS.
- Los valores por defecto de desarrollo (contraseñas, clave de firma) son públicos en este archivo: define unos de verdad en `.env` en cualquier otro lugar.
