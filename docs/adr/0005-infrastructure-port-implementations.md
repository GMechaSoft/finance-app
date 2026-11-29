# ADR-0005: Infrastructure Implementations of Domain Ports

**Status:** Accepted
**Date:** 2026-11-29
**Supersedes:** ADR 0007 of branch `refactor/refactor-old` (infrastructure port implementations)

## 1. Context

The domain defines ports that it cannot implement itself without depending on the framework: `ILoggerService`, `IDateTimeProvider` and `IHasherProvider` (`Finance.Domain/Sdk/Ports`). In the old branch, `IDateTimeProvider`, `ILoggerService` and `Lazy<IMapper>` had no implementation or registration, so DI failed at startup. ADR 0007 of that branch added `SystemDateTimeProvider` and `MicrosoftLoggerService` in `Finance.Infrastructure.Utilities` and registered them by hand in `Program.cs`.

## 2. Decision

The implementations live in `Finance.Infrastructure/Sdk/Providers`. They are `internal`, and they are registered in one place, `ProviderExtension.AddProviders()`. The composition root (`InfrastructureExtension.AddInfrastructureServices`) calls it.

| Port | Implementation | Lifetime | Notes |
|------|----------------|----------|-------|
| `ILoggerService` | `LoggerService` | Scoped | Adapter over `ILogger<T>`, with structured templates (`"{Message}"`) |
| `IDateTimeProvider` | `DateTimeProvider` | Singleton | `UtcNow`, `Now`, `Today`, `LocalTimeZone` |
| `IHasherProvider` | `Hasher` | Singleton | SHA256 in lowercase hex (64 characters). `RegistrarUsuarioCommandHandler` uses it before building `Usuario` |

`Lazy<T>` is resolved generically from DI (`AddLazySupport`), so there is no `EnableLazyLoading()` call per registration. `IMapper` comes from `cfg.AddMaps` over the Application assembly.

## 3. Consequences

- `Program.cs` doesn't register providers. It only calls `AddInfrastructureServices`/`WebApiPosBuild`.
- The domain and Application depend only on the interfaces. Tests replace them with fakes; for example, `TestClock` in `Finance.Data.EfCore.XUnit` checks the audit dates.
- `Finance.Api` cannot see the implementations: they are `internal`, and the API doesn't reference Domain (`ArchitectureTests`).
