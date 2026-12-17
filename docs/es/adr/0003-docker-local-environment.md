# ADR-0003: Entorno local con Docker Compose

> Traducción de la versión original en [inglés](../../adr/0003-docker-local-environment.md).

**Estado:** Aceptado
**Fecha:** 2026-11-29
**Reemplaza:** los ADR 0001–0005 de la rama `refactor/refactor-old` (compatibilidad de Docker con Visual Studio 2026)
**Modificado por:** [ADR-0007](0007-postgresql-provider.md). PostgreSQL 17 es ahora la base por defecto; SQL Server pasó a `docker-compose.mssql.yml`. [ADR-0011](0011-single-compose.md): los archivos de compose pasaron a la raíz del repositorio, la web tiene su propio contenedor y se eliminó el proyecto de contenedores de Visual Studio

## 1. Contexto

La rama vieja `refactor/refactor-old` arregló Docker en cinco ADR que se solapaban: imágenes .NET 8, nombres de servicio sin el prefijo `Gbso`, compatibilidad con Visual Studio 2026 y alineación de versiones. La rama actual reescribió su historial y movió la API a `finance-app-api/src/…`, pero conservó una configuración de Docker más vieja que ya no funcionaba:

- `src/Finance.Api/Dockerfile` usaba las imágenes `aspnet:6.0`/`sdk:6.0` para una app `net8.0`. Tampoco copiaba `Finance.Data`, los proveedores EF, Dapper ni los archivos de build (`Directory.Build.props`, `Directory.Packages.props`, `nuget.config`) que necesita la restauración.
- Los archivos de compose conservaban los nombres viejos (`finance.wal`, `Finance.Wal/Dockerfile`, `gbso.finance.*`). Además levantaban PostgreSQL, pero el proveedor PostgreSql lanza una excepción al arrancar.
- `Finance.Api.csproj` apuntaba a `..\docker-compose.dcproj`, que se resuelve en `src/` y no en `finance-app-api/`.
- Los contenedores no recibían la configuración con la forma que espera `AppSettings`, así que la API no podía arrancar.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Contexto de build | `finance-app-api/`, tanto para `docker compose` como para Visual Studio (`DockerfileContext=..\..`), para que la imagen vea la configuración central de paquetes y de build |
| Dockerfile | Imágenes .NET 8. Copia primero los `.csproj` y la configuración de build, para que la restauración quede en caché. Después copia `src/` y `assets/`. Se ejecuta con el usuario `app`, sin root, en el puerto 8080 |
| Base de datos | `mcr.microsoft.com/mssql/server:2022-latest`, el proveedor que soporta la app (`DbType=MSSQL`). Tiene healthcheck, y la API arranca solo cuando está sana |
| Configuración | Variables de entorno con la forma de `AppSettings` (`MainDbConnectionName`, `DbConnections__main__*`, `AuthOptions__*`, `AllowCors__0__*`). Los secretos vienen de `${MSSQL_SA_PASSWORD}`, `${AUTH_SIGNING_KEY}` y `${UI_ORIGIN}`, con valores por defecto pensados solo para desarrollo |
| Override | Solo configuración de desarrollo: nombres fijos de contenedor, puertos `8080` (API, Swagger) y `1433` (SQL Server). Sin certificados HTTPS, para que `docker compose up` funcione sin Visual Studio |
| Nombres | Servicios `finance.api` y `finance.database` en compose, `.dcproj` y `launchSettings.json` |
| Host | El equipo ejecuta Docker Engine dentro de WSL (Ubuntu), no Docker Desktop. Los comandos se ejecutan desde WSL en `/mnt/c/...` |

## 3. Consecuencias

- `docker compose up --build` levanta la API y SQL Server. Ver `finance-app-api/README_DOCKER.md`.
- **La base de datos arranca vacía: todavía no hay migraciones de EF.** `WebApiPosBuild` ejecuta `Migrate()`, que no tiene nada que aplicar, así que los endpoints que usan la base fallan hasta que exista la primera migración.
- Los secretos por defecto de `docker-compose.yml` son solo para desarrollo. Cualquier otro entorno debe definirlos en `.env` o en su entorno.
- Cinco ADR que se solapaban se sustituyen por uno que describe la configuración como es ahora.
