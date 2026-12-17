# Finance API

> Traducción de la versión original en [inglés](../../../finance-app-api/README.md).

API en ASP.NET Core 8 de la app Finance. La web Angular está en `../finance-app-ui` y los ADR, las historias de usuario y la bitácora en `../docs`.

El código que antes venía del paquete `Clean.Sdk` vive ahora dentro de los proyectos `Finance.*` (cada uno guarda su parte reutilizable en una carpeta `Sdk/`), así que no hace falta un feed local de NuGet.

## Requisitos

- .NET SDK 9.0.200 o posterior (debe leer `.slnx`; los proyectos apuntan a `net8.0`).
- Docker Engine, solo para ejecutar la API con una base real (ver [README_DOCKER.md](../README_DOCKER.md)).
- `dotnet-ef`, solo para añadir migraciones (`dotnet tool install --global dotnet-ef`).

## Proyectos

| Proyecto | Función |
|---------|------|
| `src/Finance.Api` | Host web y controladores. Referencia solo Application e Infrastructure. |
| `src/Finance.Application` | Slices verticales de MediatR (`Features/<Feature>/`): comandos, handlers, DTO, reglas de FluentValidation, perfiles de AutoMapper. |
| `src/Finance.Domain` | Modelos con sus propios invariantes, servicios de dominio, puertos. Sin dependencias. |
| `src/Finance.Data` | Entidades de persistencia y mappers entidad ↔ modelo. |
| `src/Finance.Data.EfCore` | Contexto, configuraciones y repositorios de EF Core. |
| `src/Finance.Data.EfCore.{PostgreSql,MSSQL,InMemory}` | Proveedores de EF Core (PostgreSQL contiene las migraciones). |
| `src/Finance.Data.Dapper.MSSQL` | Repositorio Dapper de usuarios en SQL Server. |
| `src/Finance.Infrastructure` | Raíz de composición: configuración, DI, JWT, CORS, middleware, proveedores. |
| `tests/Finance.{Domain,Data.EfCore,Application,Api}.XUnit` | Pruebas unitarias; `Finance.Api.XUnit` vigila los límites entre capas. |

## Convenciones

- Indentación con tabuladores, codificación UTF-8 (`.editorconfig`).
- Las versiones de los paquetes están en `Directory.Packages.props` (Central Package Management), no en los `.csproj`.
- Cada proyecto declara los paquetes y proyectos que usa: los recursos de compilación y las referencias de proyecto no se heredan (`Directory.Build.props`).

## Compilar y probar

```bash
dotnet build finance-app-api.slnx
dotnet test  finance-app-api.slnx
dotnet test  finance-app-api.slnx --filter "FullyQualifiedName~ClassName.MethodName"
```

## Ejecutar en local

`AppSettings` lee su configuración de variables de entorno (los archivos JSON de `assets/api-assets` no se cargan). Sin ellas el arranque falla con `Setting 'MainDbConnectionName' is required.`. Lo más rápido es el proveedor en memoria:

```bash
export MainDbConnectionName=main
export DbConnections__main__DbType=InMemory          # PostgreSql | MSSQL | Dapper | InMemory
export DbConnections__main__ConnectionString=Finance # nombre de la base con InMemory, cadena de conexión en los demás
export AuthOptions__Issuer=finance-api
export AuthOptions__Audience=finance-ui
export AuthOptions__SigningKey=local-development-signing-key-at-least-32-bytes
export AuthOptions__ExpireTimeSpan=01:00:00
export AllowCors__0__Name=finance-ui
export AllowCors__0__Origin=http://localhost:4200
export AllowCors__0__Methods__0='*'

dotnet run --project src/Finance.Api
```

La API escucha en `http://localhost:5210` y `https://localhost:7146`; Swagger está en `/swagger` (solo en Development).

Al arrancar, la API aplica las migraciones EF de la conexión principal (PostgreSQL, MSSQL y Dapper; con InMemory crea la base con los catálogos sembrados).

## Ejecutar con Docker

El archivo de compose está en la raíz del repositorio y levanta la web, la API y PostgreSQL:

```bash
cd ..                          # raíz del repositorio
docker compose up -d --build   # web en :4200, API en :8080, PostgreSQL 17 en :5432
```

SQL Server, las variables de entorno y otros detalles están en [README_DOCKER.md](../README_DOCKER.md).

## Migraciones de EF Core

Hay un conjunto de migraciones por proveedor, en el proyecto del proveedor. Por ahora solo PostgreSQL tiene uno; crea la primera migración de MSSQL antes de usar `MSSQL` o `Dapper`, o la base quedará vacía. Cuando cambie el modelo, añade una migración para cada proveedor en uso.

```bash
# PostgreSQL
dotnet ef migrations add <Name> --project src/Finance.Data.EfCore.PostgreSql --startup-project src/Finance.Data.EfCore.PostgreSql --output-dir Migrations

# SQL Server
dotnet ef migrations add <Name> --project src/Finance.Data.EfCore.MSSQL --startup-project src/Finance.Api
```

## Para leer más

- `../docs/es/adr/`: decisiones de arquitectura.
- `../docs/es/WORK_LOG.md`: bitácora, decisiones y pendientes.
- `docs/ARCHITECTURE.md` es anterior a la refactorización y todavía menciona `Clean.Sdk`; la descripción al día es `../CLAUDE.md`.
