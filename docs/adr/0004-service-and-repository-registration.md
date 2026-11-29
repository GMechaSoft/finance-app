# ADR-0004: Service and Repository DI Registration by Convention

**Status:** Accepted
**Date:** 2026-11-29
**Supersedes:** ADR 0006 of branch `refactor/refactor-old` (repository interface resolution strategy)

## 1. Context

Domain services (`[Service]`) and repositories (`[Repository]`) register themselves in DI by scanning assemblies. The old branch registered each repository with `tipo.GetInterfaces().Single()`. That call broke as soon as repositories inherited `EfRepository<…>`, because `GetInterfaces()` also returns `IRepository<TModel>` and the base class interfaces. ADR 0006 of that branch replaced it with a type-based "leaf interface" search, and explicitly avoided naming conventions.

After the old `Clean.Sdk` was moved into the solution, registration lives in `Finance.Infrastructure/Sdk/Extensions/ServiceExtension`. It uses a different strategy.

## 2. Decision

The interface is resolved **by name**: `type.GetInterface("I" + type.Name)` (`BuildInterfaceName`).

| Attribute | Registered as | If there is no `I{ClassName}` |
|-----------|---------------|-------------------------------|
| `[Service]` | Concrete type, plus `I{ClassName}` if it exists | Concrete type only |
| `[Repository]` | Concrete type and `I{ClassName}` | Startup fails with `AppException` ("has no interface") |

Repositories are domain ports, so they must be consumed through their interface. A repository without one is a configuration error, and it shows up at startup.

## 3. Rationale

- With name matching, the number of interfaces inherited from `EfRepository` or `IRepository<T>` doesn't matter, and there is no "first leaf" ambiguity.
- The convention already holds everywhere (`UsuarioRepository : IUsuarioRepository`, `UsuarioService : IUsuarioService`). Making it explicit fails sooner and more clearly than the type-based heuristic.

## 4. Consequences

- A class whose name doesn't match its interface name isn't registered under that interface. For a repository, startup fails.
- Renaming a repository or its interface means renaming both.
- Registration is still runtime only: a missing `[Service]`/`[Repository]` doesn't fail at compile time.
