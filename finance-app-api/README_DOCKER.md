# Docker

Levanta la API y la base de datos con Docker Compose. Por defecto la base es **PostgreSQL 17**. SQL Server 2022 queda como alternativa (ver [Cambiar a SQL Server](#cambiar-a-sql-server)). Las decisiones están en [ADR-0003](../docs/adr/0003-docker-local-environment.md) y [ADR-0007](../docs/adr/0007-postgresql-provider.md).

## Requisitos

En este equipo se usa **Docker Engine dentro de WSL (Ubuntu)**, no Docker Desktop. Todos los comandos se ejecutan desde WSL:

```bash
cd /mnt/c/workspace/personal-projects/finance-app-with-sdk/finance-app/finance-app-api
```

## Uso

```bash
docker compose up -d --build        # construye la imagen y levanta finance.database (PostgreSQL) + finance.api
docker compose logs -f finance.api  # logs de la API
docker compose down                 # para todo (añade -v para borrar los datos)
```

- API: <http://localhost:8080>. Swagger: <http://localhost:8080/swagger> (solo en Development, que activa `docker-compose.override.yml`).
- PostgreSQL: `localhost:5432`, base `Finance`, usuario `postgres`. Para abrir una consola: `docker compose exec finance.database psql -U postgres -d Finance`.
- WSL reenvía los puertos a Windows, así que la UI (`npm start`, origen `http://localhost:4200`) llega a la API en `localhost:8080`.
- Al arrancar, la API aplica las migraciones de `src/Finance.Data.EfCore.PostgreSql/Migrations`, así que el esquema se crea solo.

Para construir solo la imagen: `docker build -f src/Finance.Api/Dockerfile -t financeapi .` (el contexto es `finance-app-api/`).

## Configuración

La API lee la configuración de variables de entorno con la forma de `AppSettings`. Están en `docker-compose.yml`:

| Variable de compose | Uso | Valor por defecto (solo desarrollo) |
|---------------------|-----|-------------------------------------|
| `POSTGRES_USER` / `POSTGRES_PASSWORD` | Usuario y contraseña de PostgreSQL y de la cadena de conexión | `postgres` / `postgres` |
| `MSSQL_SA_PASSWORD` | Contraseña de `sa`, solo con `docker-compose.mssql.yml` | `Finance#Dev2026` |
| `AUTH_SIGNING_KEY` | Clave de firma JWT (`AuthOptions__SigningKey`) | clave local |
| `UI_ORIGIN` | Origen permitido por CORS | `http://localhost:4200` |

Para cambiarlas, crea un `.env` junto a `docker-compose.yml` (no lo subas al repositorio):

```env
POSTGRES_PASSWORD=OtraClave#Segura1
AUTH_SIGNING_KEY=una-clave-larga-de-al-menos-32-bytes
```

El motor lo elige `DbConnections__main__DbType` en el servicio `finance.api`: `PostgreSql`, `MSSQL`, `Dapper` (SQL Server con el repositorio de usuarios en Dapper) o `InMemory`.

## Cambiar a SQL Server

`docker-compose.mssql.yml` reemplaza la base por SQL Server 2022 y cambia `DbType` y la cadena de conexión de la API. Se aplica encima de los otros dos archivos. Al pasar `-f`, Compose ya no carga `docker-compose.override.yml` solo, así que hay que nombrarlo:

```bash
docker compose -f docker-compose.yml -f docker-compose.override.yml -f docker-compose.mssql.yml up -d --build
docker compose -f docker-compose.yml -f docker-compose.override.yml -f docker-compose.mssql.yml down
```

Para no repetir los `-f`, define `COMPOSE_FILE` en el `.env`. Con eso, `docker compose up` usa SQL Server:

```env
COMPOSE_FILE=docker-compose.yml:docker-compose.override.yml:docker-compose.mssql.yml
```

- SQL Server queda en `localhost,1433`, usuario `sa`. Sus datos van al volumen `mssqldata`, separado de `pgdata`.
- `docker-compose.mssql.yml` usa `!override` (Compose 2.24 o posterior) para que no queden variables ni volúmenes de PostgreSQL en el contenedor.
- **SQL Server todavía no tiene migraciones**, así que la base `Finance` se crea vacía y los endpoints que la usan fallan. Antes de usarlo, crea la primera migración en `src/Finance.Data.EfCore.MSSQL` (ver [Migraciones](#migraciones)).

Para usar la base en memoria, cambia `DbConnections__main__DbType` a `InMemory` en `docker-compose.yml`. La base `finance.database` sigue arrancando, pero la API no la usa.

## Migraciones

Cada proveedor tiene sus propias migraciones, en su propio proyecto, porque los tipos de columna cambian (`date`, `uuid`, `character(64)`… en PostgreSQL). Cuando cambies el modelo, crea la migración en **cada** proveedor que uses. Se ejecutan desde `finance-app-api/`:

```bash
# PostgreSQL. Generar no necesita una base. Para "database update", la cadena sale de
# FINANCE_POSTGRESQL_MIGRATIONS o, si no existe, de la base de docker-compose (localhost:5432).
dotnet ef migrations add <Nombre> --project src/Finance.Data.EfCore.PostgreSql --startup-project src/Finance.Data.EfCore.PostgreSql --output-dir Migrations
```

`PostgreSqlModelTests.Model_WhenComparedWithMigrations_ShouldHaveNoPendingChanges` falla si el modelo cambió y falta la migración de PostgreSQL.

## Limitaciones conocidas

- SQL Server y Dapper aún no tienen migraciones (ver arriba).
- No se configura HTTPS dentro del contenedor: la API escucha en HTTP 8080.
