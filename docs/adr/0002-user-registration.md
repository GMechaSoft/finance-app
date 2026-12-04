# ADR-0002: User Registration Implementation

**Status:** Proposed — password hashing superseded by [ADR-0008](0008-jwt-authentication.md) (PBKDF2 with salt instead of SHA-256)  
**Date:** 2026-07-13  
**Deciders:** Architect, Orchestrator  
**Story:** [HU-0001](../stories/HU-0001.md)

## 1. Context

The system must implement user registration per [HU-0001](../stories/HU-0001.md) (8 acceptance criteria). The existing User module is partially implemented: `Usuario` domain model exists (no `Email` field), `UserController` is fully commented out, domain service and application handler are missing, and `UsuarioRepository.ValidarUsuarioAsync` throws `NotImplementedException`. The existing codebase follows a Clean Architecture with custom CQRS patterns using `[Service]`, `[AplicacionHandler]`, `[MapperProfile]`, and `[Repository]` attributes for DI auto-registration.

## 2. Decisions

### D1: Add `Email` field to `Usuario` domain model

**Rationale:** CA-03 requires email format validation. Email is a first-class domain concept (identity, notifications, contact). Adding it as an independent property—rather than overloading `NombreUsuario`—maintains semantic clarity.

**Impact:** `Usuario`, `UsuarioEntity`, `UsuarioDto`, `ConfigurationUsuario`, `UsuarioMProfile`, `UsuarioValrul` are all modified.

### D2: Two-tier validation strategy

**Rationale:** Different validation concerns exist at different layers. `ConfirmContrasenia` is a UI/UX concern and does not belong in the domain model.

| Tier | Validator | Target | Scope |
|------|-----------|--------|-------|
| DTO-level | `RegisterUserRequestValrul` (new) | `RegistrarUsuarioRequest` | CA-01 to CA-07: required fields, name realism, email format, password complexity, confirmation match |
| Domain-level | `UsuarioValrul` (modified) | `Usuario` | Domain invariants: hashed password length = 64 chars, non-empty fields post-mapping |

### D3: Follow existing Handler pattern (not MediatR)

**Rationale:** The codebase uses a custom `Handler` base class with `[AplicacionHandler]` attribute and named methods (e.g., `RegistrarCuentaContableAsync`). Using MediatR `IRequestHandler` would introduce inconsistency without clear benefit for this feature.

**Pattern:** `RegistrarUsuarioHandler : Handler` with `[AplicacionHandler]`, `Lazy<T>` injection, and named public method `RegistrarUsuarioAsync(RegistrarUsuarioRequest, CancellationToken)`.

### D4: Service pattern with interface

**Rationale:** An interface contract (`IUsuarioService`) enables testing and follows the Dependency Inversion Principle. The concrete `UsuarioService : Service` implements it using `[Service]` for DI auto-discovery.

**Responsibilities:**
1. Hash plaintext password via `Hasher.ToSha256()`
2. Check `NombreUsuario` uniqueness via `IUsuarioRepository.ExisteNombreUsuarioAsync()`
3. Check `Email` uniqueness via `IUsuarioRepository.ExisteEmailAsync()`
4. Persist via `IUsuarioRepository.SaveAsync()` + `SaveChangesAsync()`
5. Return the saved `Usuario` with hashed password

### D5: DomainServiceProvider interface registration

**Rationale:** The finance-app's `DomainServiceProvider.AddDomainServices()` currently registers only concrete types. To resolve `Lazy<IUsuarioService>`, the provider must also register the interface-to-concrete mapping, matching the SDK's `ServiceProvider` pattern.

```csharp
var @interface = tipo.GetInterface($"I{tipo.Name}");
services.AddScoped(tipo);
if (@interface != null)
    services.AddScoped(@interface, tipo);
```

### D6: Password hashing boundary

**Rationale:** The password flows as plaintext from Request → Handler mapping → Service. The service immediately hashes it and constructs a new `Usuario` with the SHA256 hash before persistence. The plaintext password is never stored and has a minimal in-memory lifetime.

**Future improvement:** A `Password` value object could enforce hashing on construction and eliminate the primitive obsession.

### D7: Controller injects Handler, not Service

**Rationale:** Following the `NotaController` pattern, the controller is a thin adapter. It injects `Lazy<RegistrarUsuarioHandler>`, not `Lazy<IUsuarioService>`. The handler is the application orchestration layer; the service is an internal domain concern.

### D8: `ConfirmContrasenia` is a UI-only property

**Rationale:** Password confirmation is a form-level UX pattern, not a domain business rule. It belongs exclusively on `RegistrarUsuarioRequest` (which inherits from `UsuarioDto` and adds `ConfirmContrasenia`). The domain model `Usuario` never sees it.

## 3. Alternatives Considered

| Alternative | Rejected Because |
|-------------|-----------------|
| Use `NombreUsuario` as email (no `Email` field) | Semantically wrong. CA-03 explicitly requires email validation; username and email serve different purposes. |
| Use MediatR `IRequestHandler` pattern | Existing codebase uses custom `Handler` pattern. Consistency is more valuable than adopting MediatR for a single feature. |
| Inject `Lazy<IUsuarioService>` directly in Controller (skip Handler) | Violates separation of concerns. The handler is the application orchestration layer; the controller should be a thin adapter. |
| Put `ConfirmContrasenia` on `UsuarioDto` | Pollutes the shared DTO with a form-only concern. `UsuarioDto` is reused for query responses where confirmation is irrelevant. |
| Register `UsuarioService` as concrete only (no interface) | Limits testability and violates DIP. An interface contract is standard practice in Clean Architecture. |

## 4. Consequences

**Positive:**
- Clean separation of concerns: DTO validation (form inputs) → Domain validation (invariants) → Service (orchestration) → Repository (persistence).
- All 8 acceptance criteria of HU-0001 are covered with explicit mapping.
- Follows existing codebase conventions — no pattern deviation.
- Password never persisted as plaintext.

**Negative / Risks:**
- `DomainServiceProvider` must be modified, touching infrastructure wiring. Risk: breaking existing `[Service]` registrations if the interface-resolution logic fails.
- Plaintext password exists briefly in memory between handler mapping and service hashing. Acceptable for current scope.
- `RegistrarNotaService` does not extend `Service` base class (existing inconsistency). Separate tech-debt ticket recommended.

**Technical Debt:**
- `RegistrarNotaService` should extend `Service` for consistency with `RegistrarCuentaContableService` and the new `UsuarioService`.
- `[ConfirguracionEntidadEfCore]` attribute on `ConfigurationUsuario` has a typo ("Confirguracion").

## 5. Compliance

| Criterion | Covered By |
|-----------|-----------|
| CA-01: Required fields | `RegisterUserRequestValrul` (DTO-level) — `NotEmpty()` on all fields |
| CA-02: Name realism | `RegisterUserRequestValrul` — regex `^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]{2,50}$` |
| CA-03: Email format | `RegisterUserRequestValrul` — `.EmailAddress()` |
| CA-04: Password complexity | `RegisterUserRequestValrul` — regex `^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$` |
| CA-05: Frontend + Backend validation | DTO validator covers backend; Angular Reactive Forms cover frontend (Phase 2) |
| CA-06: Password confirmation match | `RegisterUserRequestValrul` — `Equal(x => x.Contrasenia)` on `ConfirmContrasenia` |
| CA-07: Password min 8 chars | `RegisterUserRequestValrul` — `.MinimumLength(8)` |
| CA-08: Unique username | `UsuarioService` — checks via `IUsuarioRepository.ExisteNombreUsuarioAsync()` + `ExisteEmailAsync()` |

## 6. Components Affected

### CREATE (5 files)
| File | Layer |
|------|-------|
| `Finance.Domain/Ports/Services/IUsuarioService.cs` | Domain |
| `Finance.Domain/Services/UsuarioService.cs` | Domain |
| `Finance.Application/Handlers/Usuarios/RegistrarUsuarioHandler.cs` | Application |
| `Finance.Application/Handlers/Usuarios/RegistrarUsuarioRequest.cs` | Application |
| `Finance.Application/ValidationRules/RegisterUserRequestValrul.cs` | Application |

### MODIFY (10 files)
| File | Layer | Change |
|------|-------|--------|
| `Finance.Domain/Models/Usuario.cs` | Domain | Add `Email` property; update constructors |
| `Finance.Domain/Ports/Repositories/IUsuarioRepository.cs` | Domain | Add `ExisteNombreUsuarioAsync`, `ExisteEmailAsync` |
| `Finance.Application/Dtos/UsuarioDto.cs` | Application | `Id`: `int` → `Guid`; add `Email` |
| `Finance.Application/Mappers/UsuarioMProfile.cs` | Application | Add `Email` mapping; add `Request→Usuario` map |
| `Finance.Application/ValidationRules/UsuarioValrul.cs` | Application | Rewrite for domain invariants (hashed pwd = 64 chars) |
| `Finance.Data/Entities/UsuarioEntity.cs` | Data | Pass `Email` to base constructor |
| `Finance.Data.EfCore/Configurations/ConfigurationUsuario.cs` | Data | Add `Email` column config |
| `Finance.Data.EfCore/UserRepository.cs` | Data | Add `[Repository]`; implement new methods |
| `Finance.Api/Controllers/UserController.cs` | API | Uncomment; inject handler; `POST api/user` |
| `Finance.Infrastructure/Extensions/DomainServiceProvider.cs` | Infra | Register interfaces alongside concrete types |

### DELETE (1 file)
| File | Reason |
|------|--------|
| `Finance.Application/Handlers/CuentasContables/RegistrarUsuarioRequest.cs` | Misplaced; inherits from `CuentaDto` |
