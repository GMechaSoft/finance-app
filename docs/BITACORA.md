# Bitácora del proyecto

Registro cronológico de avances, decisiones y pendientes. Las entradas más recientes van arriba.

---

## 2026-11-29 — Proveedor PostgreSQL

**Rama:** `feat/postgresql` (desde `refactor/refactor`) · **Estado:** sin commit

### Contexto

`DbType.PostgreSql` existía, pero lanzaba una excepción al arrancar. La capa EF ya tenía todo el modelo en `ContextoPrincialEf`, y las configuraciones no tenían SQL propio de SQL Server. Bloqueaban dos cosas del modelo: `FechaCorte` (`DateTime`, que Npgsql rechaza si no es UTC) y la unicidad de usuario y email, que en PostgreSQL distingue mayúsculas.

### Decisiones

| Tema | Decisión |
|------|----------|
| Capa | Nuevo proyecto `Finance.Data.EfCore.PostgreSql` (→ `Finance.Data.EfCore`), igual que MSSQL e InMemory. Usa Npgsql 9.0.4. Ver ADR-0007 |
| `FechaCorte` | Pasa a `DateOnly` en todas las capas: es solo una fecha. Se guarda como `date` en ambos motores |
| Usuario y email | El dominio los normaliza a minúsculas (`Usuario.NormalizarIdentificador`), así la unicidad no depende de la intercalación |
| Migraciones | `InitialCreate` en el proyecto PostgreSQL. `PostgreSqlModelTests` falla si falta una migración |
| Docker | PostgreSQL 17 por defecto. SQL Server pasa a `docker-compose.mssql.yml`. Ver `finance-app-api/README_DOCKER.md` |

### Verificación

- Build sin errores ni advertencias nuevas. 157 tests correctos (Domain 98, Data.EfCore 33, Application 15, Api 11).
- `docker compose up --build`: la API aplicó `InitialCreate`. `POST /api/User` con `AnaPerez` / `Ana@Example.COM` guardó `anaperez` / `ana@example.com`, y un segundo registro con `anaperez` fue rechazado.

### Pendiente

- Migraciones de SQL Server (y Dapper): su base sigue vacía.
- El registro duplicado responde 500 en lugar de 4xx (`InvalidOperationException` en `UsuarioService`).
- `NotaContable.Valor` es `float` (`real` en PostgreSQL). Para montos convendría `decimal`.

---

## 2026-11-29 — Integración de la refactorización vieja (`refactor/refactor-old`)

**Rama:** `refactor/refactor` (antes `refactor/inline-sdk`) · **Estado:** sin commit

### Contexto

Las ramas `refactor/refactor` y `refactor/refactor-old` solo comparten el primer commit, porque se reescribió el historial. De los 33 commits de la vieja, 22 tienen un equivalente exacto. Los 11 restantes se compararon por contenido. El código (DI, puertos de infraestructura, AutoMapper parcheado, quitar `Gbso`) ya estaba integrado o superado. Faltaban Docker, las ADR y el diagrama del modelo.

### Decisiones

| Tema | Decisión |
|------|----------|
| Docker | Se rehace sobre la estructura actual: imágenes .NET 8, contexto `finance-app-api/`, SQL Server 2022 en lugar de PostgreSQL (que no está soportado) y configuración por variables de entorno. Ver ADR-0003 y `finance-app-api/README_DOCKER.md` |
| Host de Docker | Docker Engine en WSL (Ubuntu), no Docker Desktop |
| ADR | Las de Docker (0001–0005 viejas) se condensan en 0003. Las viejas 0006–0008 pasan a 0004–0006, reescritas según el código actual, porque describían clases que ya no existen |
| Diagrama | Se recupera `docs/diagrams/domain/DomainModel.mmd`, actualizado (ids Guid, `Email`, `Actualizar`, `Activar`/`Desactivar`). No se trae el `.drawio` desactualizado |
| No se traen | `AGENTS.md`, `GEMINI.md`, `.opencode/skills`, `README_DOCKER.md`/`DOCKER_UPGRADE_SUMMARY.md` viejos y el feed NuGet local (solo servía para Clean.Sdk) |

### Pendiente

- Crear la primera migración de EF: sin ella, la base de Docker queda vacía.

---

## 2026-11-26 — Integración de Clean.Sdk en Finance API

**Rama:** `refactor/inline-sdk` (repo `finance-app`) · **Estado:** sin commit

### Contexto

El SDK `Clean.Sdk` nació para compartir código y buenas prácticas entre proyectos. Mantenerlo centralizado y actualizado resultó demasiado costoso. Además, con las herramientas de IA actuales ya no hace falta centralizar. Se decidió mover a `finance-app-api` todo el código del SDK que la API usa y dejar de consumirlo como paquete NuGet.

### Decisiones

| Tema | Decisión |
|------|----------|
| Namespaces | `Clean.Sdk.*` → `Finance.*`, aprovechando para corregir errores de escritura |
| Alcance | Solo se trae lo que la API usa; lo obsoleto o sin uso se descarta |
| Tests del SDK | Se migran los que cubren código que sigue existiendo |
| AutoMapper | Se elimina `[MapperProfile]`; los perfiles se registran escaneando el ensamblado (`cfg.AddMaps`) |
| Registro de servicios | Un `[Service]` se registra como clase concreta, y también como `I{Clase}` si esa interfaz existe. Un `[Repository]` sigue exigiendo interfaz |

### Avances

**Código movido** (cada proyecto del SDK a su equivalente)

| SDK | Destino | Contenido |
|-----|---------|-----------|
| `Clean.Sdk.Domain` | `Finance.Domain` | Excepciones (`AppException`, `NotFoundException`, `ValidationException`, `InvalidArgumentException`), `ValidationSet` y extensiones, puertos (`IRepository<T>`, `ILoggerService`, `IDateTimeProvider`), `Service`, atributos, helpers, `Messages.resx` |
| `Clean.Sdk.Data` | `Finance.Data` | `IDomainEntity`, `IAuditableEntity` |
| `Clean.Sdk.Data.EfCore` | `Finance.Data.EfCore` | `EfRepository<TModel, TEntity, TContext>`, `IEfDbContext` |
| `Clean.Sdk.Infrastructure` | `Finance.Infrastructure` | `AppSettingExtension` (fusionado con el de Finance), `ServiceExtension`, `LazyLoadingExtension`, `AssemblyTypeHelper`, `ConfigurationException` |

**Descartado por no tener uso:** `CrudService`, `SaveService`, `UpdateService`, `DeleteService`, `ActionService` y sus interfaces, `IService`, `NullException`, `NullOrEmptyException`, `NotAuthorizeException`, `EfDbContext`, `EntityHelper`, `EnumHelper`, `StringEnumConverter`, `StringNullableEnumConverter`, `SdkDomanAssemblyHelper`. Siguen disponibles en el historial del repo `Clean.Sdk`.

**Renombrados:** `AppExeption` → `AppException`, `SdkInfrastructureAssembly` → `AssemblyTypeHelper`, `dbConecction` → `dbConnection`, `secctionName` → `sectionName`, `AddConfiguratonSources` → `AddConfigurationSources`, `NotFoundExcepton` → `NotFoundException` (clave del recurso), `localTimeZone` → `LocalTimeZone`, `NotaRepository` → `NotaContableRepository`. El namespace `Viaje.PostVenta.Infrastructure.Extensions`, copiado de otro proyecto, pasó a `Finance.Infrastructure.Extensions`.

**Build y paquetes**
- Se eliminaron las `PackageReference` a `Clean.Sdk.*`, la configuración `DebugWithCore`, `Directory.Build.targets` y el feed `LocalFeed` de `nuget.config`.
- Se quitó `PrivateAssets="all"` de los paquetes de runtime en `src/`. Antes, EF Core, JwtBearer, Dapper, etc. no llegaban a la salida de `Finance.Api`. Solo siguen privados EF Design/Tools y las herramientas de contenedores.
- Se agregaron `Moq` y `Moq.EntityFrameworkCore` a `Directory.Packages.props`.

**Correcciones de problemas previos**
- `Finance.Application` no compilaba (21 errores): `using Finance.Domain.Recursos` apuntaba a una carpeta ya renombrada, se usaba un recurso `internal` de Domain y faltaba `using FluentValidation`. Ahora Application usa su propio `RecursosDeReglasDeValidacionDeAplicacion`.
- La ruta a `assets/api-assets` en `Finance.Infrastructure.csproj` estaba rota desde que el código se movió a `src/`.
- `CuentaContableMapProfile` y `NotaContableMapProfile` nunca se registraban porque no tenían el atributo. Además, `NotaContableMapProfile` tenía el constructor `protected`.
- `CuentaContableRepository` y `PersonaRepository` no tenían `[Repository]`.
- Nadie implementaba `ILoggerService` ni `IDateTimeProvider`. Se crearon `LoggerService` y `DateTimeProvider` en `Finance.Infrastructure/Providers/`, y `ProviderExtension.AddProviders()` (que también registra `IHasherProvider`).

**Tests**
- Proyectos nuevos: `tests/Finance.Domain.XUnit` (validaciones y modelo, 67 tests) y `tests/Finance.Data.EfCore.XUnit` (`EfRepository`, 6 tests). Ambos se agregaron a `finance-app-api.sln`.
- No se migraron los tests de servicios ni de conversores de enums, porque ese código se descartó.

**Documentación:** se actualizaron el `README.md` de la API y el `CLAUDE.md` del workspace.

### Verificación

- `dotnet build finance-app-api.sln` en Debug y Release: 0 errores.
- `dotnet test finance-app-api.sln`: 75 tests pasan (Domain 67, Data.EfCore 6, Application 2). `Finance.Api.XUnit` no tiene tests.
- Arranque de la API con InMemory, pasando la configuración por variables de entorno: Swagger responde 200. La DI por atributos, MediatR, FluentValidation con los mensajes del `.resx` y AutoMapper resuelven correctamente.

### Pendientes

1. **Configuración de arranque.** `AppSettings` espera `MainDbConnectionName`, `DbConnections:{nombre}:{DbType,ConnectionString}`, `AuthOptions` y `AllowCors`. Pero los `assets/api-assets/appsettings*.json` usan otra forma (`DbType`, `ConnectionStrings`) y nadie los carga (las constantes `FILE_CONFIGURATION_PATH` no se usan). Por eso `dotnet run` falla con `Connection "" not found`.
2. **`POST /api/User` falla.** `UsuarioMProfile` no puede construir `Usuario`, que no tiene constructor sin parámetros.
3. **Los errores de validación devuelven 500 en lugar de 400.** `ExceptionMiddleware` no está registrado en `Program.cs`.
4. **La validación de cuentas no aplica ninguna regla.** `RegistrarCuentaContableCommandHandler` usa el rule set `PARA_CREAR`, pero `CuentaContableValidationRules` no define ninguno.
5. **`finance-app-api.slnx` está vacía.** Hay que usar `finance-app-api.sln`.
6. **El workspace raíz sigue apuntando al SDK.** `finance-app-with-sdk.slnx`, `build.ps1`/`build.sh` y `.vscode/tasks.json` todavía referencian `Clean.Sdk` o rutas antiguas.
7. **Decidir qué hacer con el repo `Clean.Sdk`** (archivar o eliminar). La API ya no depende de él.
8. **Hacer commit de la rama `refactor/inline-sdk`.**
