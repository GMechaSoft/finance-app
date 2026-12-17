# ADR-0005: Implementación en infraestructura de los puertos del dominio

> Traducción de la versión original en [inglés](../../adr/0005-infrastructure-port-implementations.md).

**Estado:** Aceptado
**Fecha:** 2026-11-29
**Reemplaza:** el ADR 0007 de la rama `refactor/refactor-old` (implementación de puertos de infraestructura)

## 1. Contexto

El dominio define puertos que no puede implementar sin depender del framework: `ILoggerService`, `IDateTimeProvider` e `IHasherProvider` (`Finance.Domain/Sdk/Ports`). En la rama vieja, `IDateTimeProvider`, `ILoggerService` y `Lazy<IMapper>` no tenían implementación ni registro, así que DI fallaba al arrancar. El ADR 0007 de esa rama añadió `SystemDateTimeProvider` y `MicrosoftLoggerService` en `Finance.Infrastructure.Utilities` y los registró a mano en `Program.cs`.

## 2. Decisión

Las implementaciones están en `Finance.Infrastructure/Sdk/Providers`. Son `internal` y se registran en un solo lugar, `ProviderExtension.AddProviders()`, que llama la raíz de composición (`InfrastructureExtension.AddInfrastructureServices`).

| Puerto | Implementación | Ciclo de vida | Notas |
|------|----------------|----------|-------|
| `ILoggerService` | `LoggerService` | Scoped | Adaptador sobre `ILogger<T>`, con plantillas estructuradas (`"{Message}"`) |
| `IDateTimeProvider` | `DateTimeProvider` | Singleton | `UtcNow`, `Now`, `Today`, `LocalTimeZone` |
| `IHasherProvider` | `Hasher` | Singleton | SHA256 en hexadecimal en minúsculas (64 caracteres). `RegisterUserCommandHandler` lo usa antes de construir `User` |

`Lazy<T>` se resuelve de forma genérica desde DI (`AddLazySupport`), así que no hace falta llamar a `EnableLazyLoading()` en cada registro. `IMapper` viene de `cfg.AddMaps` sobre el ensamblado de Application.

## 3. Consecuencias

- `Program.cs` no registra proveedores. Solo llama a `AddInfrastructureServices`/`WebApiPosBuild`.
- El dominio y Application dependen solo de las interfaces. Las pruebas las sustituyen por dobles; por ejemplo, `TestClock` en `Finance.Data.EfCore.XUnit` comprueba las fechas de auditoría.
- `Finance.Api` no puede ver las implementaciones: son `internal` y la API no referencia Domain (`ArchitectureTests`).
