# ADR-0007: Proveedor PostgreSQL

> Traducción de la versión original en [inglés](../../adr/0007-postgresql-provider.md).

**Estado:** Aceptado
**Fecha:** 2026-11-29
**Modifica:** [ADR-0003](0003-docker-local-environment.md) (base de datos que usa Docker Compose)

## 1. Contexto

`DbType.PostgreSql` existía en la configuración, pero `EfCoreExtension.AddEntityFrameworkContext` solo tenía un `case` comentado, así que la API lanzaba una `ConfigurationException` al arrancar. Cada proveedor ya tiene su propia capa (`Finance.Data.EfCore.MSSQL`, `Finance.Data.EfCore.InMemory`, `Finance.Data.Dapper.MSSQL`), y todo el modelo está en `MainEfContext<TContext>`. Las configuraciones de las entidades no usan SQL específico de SQL Server. Dos puntos del modelo sí dependían del motor:

- `Account.CutoffDate` era un `DateTime`. Npgsql 6+ mapea `DateTime` a `timestamptz` y se niega a escribir valores cuyo `Kind` no sea `Utc`. Una fecha que llega por JSON (`"2026-11-30"`) tiene `Kind=Unspecified`, así que crear una cuenta fallaría.
- `User.UserName` y `User.Email` son únicos. La intercalación por defecto de SQL Server no distingue mayúsculas, pero PostgreSQL sí las distingue. En PostgreSQL, `Ana@x.com` y `ana@x.com` se aceptarían como dos usuarios distintos.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Capa | Proyecto nuevo `Finance.Data.EfCore.PostgreSql`, que referencia solo `Finance.Data.EfCore`, como la capa de SQL Server. Contiene `PostgreSqlDbContext` (vacío: el modelo viene del contexto base), `PostgreSqlDbContextFactory` (tiempo de diseño) y `AddEntityFrameworkPostgreSqlContext`. `EfCoreExtension` lo registra para `DbType.PostgreSql`. `ArchitectureTests` lo permite |
| Paquete | `Npgsql.EntityFrameworkCore.PostgreSQL` 9.0.4, que corresponde a EF Core 9.0.x y funciona en `net8.0` (desde el 2026-12-28: 10.0.x con EF Core 10 en `net10.0`) |
| Fecha de corte | `CutoffDate` pasa a `DateOnly` en el dominio, la entidad, el DTO y las reglas de validación. Es solo una fecha. EF Core 8+ mapea `DateOnly` a `date` en SQL Server y en PostgreSQL, así que el dominio queda libre de reglas del proveedor |
| Nombre de usuario y email | El dominio normaliza los dos: `User.NormalizeIdentifier` recorta espacios y pasa a minúsculas en el constructor de creación y en `Update`. La unicidad ya no depende de la intercalación de cada motor. El nombre de la persona conserva sus mayúsculas |
| Migraciones | Cada proveedor guarda sus migraciones en su propio proyecto, porque los tipos de columna cambian. PostgreSQL empieza con `InitialCreate`. La factoría de tiempo de diseño lee la cadena de conexión de `FINANCE_POSTGRESQL_MIGRATIONS`, con la base de docker-compose por defecto. `PostgreSqlModelTests` falla si el modelo tiene cambios sin migración |
| Nombres de tablas | Los mismos que en SQL Server (`"Users"`, `"Accounts"`…). No hay convención snake_case, así que el SQL escrito a mano necesita las comillas |
| Docker | PostgreSQL 17 es la base por defecto en `docker-compose.yml` (`DbType=PostgreSql`, puerto 5432, volumen `pgdata`). SQL Server pasa a `docker-compose.mssql.yml`, que se aplica sobre los otros archivos. Ver `finance-app-api/README_DOCKER.md` |

## 3. Consecuencias

- `docker compose up --build` levanta la API sobre PostgreSQL. Al arrancar aplica `InitialCreate` y el esquema se crea sin pasos manuales.
- Un cambio del modelo necesita una migración por cada proveedor en uso. En PostgreSQL, la prueba lo recuerda.
- SQL Server y Dapper siguen sin migraciones. Su base arranca vacía.
- Los nombres de usuario y emails que ya estuvieran guardados con mayúsculas no se convierten. No había datos guardados, porque antes no existían migraciones.
- Las búsquedas por nombre de usuario o email deben normalizar su entrada con `User.NormalizeIdentifier`. `UserService` ya pasa valores que vienen del modelo.
- Dapper sigue siendo solo para SQL Server. Soportar Dapper en PostgreSQL necesitaría su propia capa `Finance.Data.Dapper.PostgreSql`.
