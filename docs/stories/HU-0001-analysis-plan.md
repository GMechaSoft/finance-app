# [HU-0001] Analysis and Action Plan — Register new user

> Plan of 2026-07-13, kept as a record. The code has changed a lot since then: see [ADR-0002](../adr/0002-user-registration.md) and `CLAUDE.md`.

## 1. Code analysis

### 1.1 General structure of the project

| Layer | Location | Status |
|------|-----------|--------|
| **Clean.Sdk** (reusable SDK) | `Clean.Sdk/` | ✅ Complete — Clean Architecture + CQRS, DI attributes, EF Core |
| **.NET 8 API back end** | `finance-app/finance-app-dotnet-business/` | 🟡 Partial — CRUD of accounts/notes works, users incomplete |
| **Angular front end** | `finance-app/finance-app-web-ui/` | ❌ Does not exist — only `.vscode` settings |

### 1.2 Diagnosis of the users module (back end)

| Component | File | Status |
|------------|---------|--------|
| Domain model | `Finance.Domain/Models/User.cs` | ✅ `Guid Id`, `Name`, `UserName`, `Password`, `IsActive` |
| DTO | `Finance.Application/Dtos/UserDto.cs` | ⚠️ `Id` is `int` (it must be `Guid`) |
| Repository interface | `Finance.Domain/Ports/Repositories/IUserRepository.cs` | ✅ `ValidateUserAsync`, `EnableAsync`, `DisableAsync` |
| EF Core repository | `Finance.Data.EfCore/UserRepository.cs` | ⚠️ `ValidateUserAsync` throws `NotImplementedException` |
| Dapper repository | `Finance.Data.Dapper.MSSQL/UserRepository.cs` | ✅ Complete CRUD, `ValidateUserAsync` not implemented |
| EF configuration | `Finance.Data.EfCore/Configurations/UserConfiguration.cs` | ✅ `CHAR(64)` for the hash, unique index on `UserName` |
| AutoMapper profile | `Finance.Application/Mappers/UserMProfile.cs` | ⚠️ Works, but maps `Password` one way only |
| Validation rules | `Finance.Application/ValidationRules/UserValrul.cs` | ⚠️ Does not cover every CA of HU-0001 |
| Domain service | `IUserService` / `UserService` | ❌ **DOES NOT EXIST** |
| Application handler | `RegisterUserHandler` | ❌ **DOES NOT EXIST** |
| Controller | `Finance.Api/Controllers/UserController.cs` | ❌ **Fully commented out** |
| Hasher (SHA256) | `Finance.Application/Utilities/Hasher.cs` | ✅ `Hasher.ToSha256(string)` |
| JWT auth | `Finance.Infrastructure/Extensions/WebApiProvider.cs` | ✅ Configured with `AuthOptions` |
| DI wiring | `Finance.Infrastructure/Extensions/` | ✅ Auto-discovery by attributes (`[Service]`, `[AplicacionHandler]`, `[Repository]`) |
| EF entity | `Finance.Data/Entities/UserEntity.cs` | ✅ Inherits from `User` |
| Misplaced request | `Finance.Application/Handlers/Accounts/RegisterUserRequest.cs` | ❌ Inherits from `AccountDto`, wrong location |

### 1.3 Anomalies found

| # | Anomaly | Files | Impact |
|---|----------|----------|---------|
| A1 | **Email vs user name**: HU-0001 CA-03 asks for email validation, but the model only has `UserName` | `User.cs`, `UserDto.cs` | High — needs a design decision |
| A2 | **Inconsistent id type**: `UserDto.Id` is `int`, `User.Id` is `Guid` | `UserDto.cs` | High — mapping does not compile |
| A3 | **Commented-out controller**: `UserController` is 100% commented out and refers to an `IUserService` that does not exist | `UserController.cs` | High — blocks the API |
| A4 | **Missing domain service**: neither `IUserService` nor `UserService` exists | — | High — a critical layer is missing |
| A5 | **Missing application handler**: no handler with `[AplicacionHandler]` | — | High — the orchestration layer is missing |
| A6 | **`ValidateUserAsync` not implemented**: both repositories throw `NotImplementedException` | `UserRepository.cs` (EF Core + Dapper) | High — sign-in logic blocked |
| A7 | **Misplaced request**: `RegisterUserRequest` inherits from `AccountDto` instead of `UserDto` | `RegisterUserRequest.cs` | Low — orphan file to delete |
| A8 | **Misaligned validations**: the current rules do not meet the CAs (at least 10 characters for the password against the 8 of the story; no check of realistic name, email, etc.) | `UserValrul.cs` | High — wrong security and UX |

### 1.4 Status of the front end

| Aspect | Status |
|---------|--------|
| Angular project | ❌ Not started — no `angular.json`, `package.json` or `src/` |
| VS Code settings | ✅ `launch.json` points to `http://localhost:4200`, `tasks.json` has an `npm-start` task |
| Dependencies | ❌ No Node modules, Angular CLI not configured |

---

## 2. Action plan

The plan follows the **atomic development cycle**: design → documentation (ADR) → implementation.

### 2.1 Phase 0: Design and ADR

| # | Task | Artifact | Responsible |
|---|-------|-----------|-------------|
| 0.1 | Validate the architecture decision: add an `Email` field to the `User` model vs use `UserName` as email | Diagram + rationale | Architect |
| 0.2 | Define the contract of `IUserService` | Interface + specification | Architect |
| 0.3 | Define `RegisterUserRequest` and `RegisterUserResponse` | Records/schemas | Architect |
| 0.4 | Decide whether the handler uses MediatR `IRequestHandler` or the existing pattern (Handler + named method) | ADR 0002 | Architect |
| 0.5 | Document the decisions in an ADR | `docs/adr/0002-user-registration.md` | Documenter |

### 2.2 Phase 1: Back end — complete the registration API

| # | Task | File(s) | Depends on |
|---|-------|------------|------------|
| 1.1 | Create `IUserService` + `UserService` with `[Service]` | `Finance.Domain/Services/IUserService.cs`, `UserService.cs` | Phase 0 |
| 1.2 | Update `UserDto`: change `Id` to `Guid`, add `Email`, `ConfirmPassword` | `Finance.Application/Dtos/UserDto.cs` | Phase 0 |
| 1.3 | Update `UserMProfile` for a complete two-way mapping | `Finance.Application/Mappers/UserMProfile.cs` | 1.2 |
| 1.4 | Create `RegisterUserRequest` + `RegisterUserResponse` in `Handlers/Users/` | `Finance.Application/Handlers/Users/` | 1.2 |
| 1.5 | Create `RegisterUserHandler` with `[AplicacionHandler]` | `Finance.Application/Handlers/Users/RegisterUserHandler.cs` | 1.1, 1.4 |
| 1.6 | Update `UserValrul` to cover every CA of HU-0001 | `Finance.Application/ValidationRules/UserValrul.cs` | 1.2 |
| 1.7 | Implement `ValidateUserAsync` in the EF Core repository | `Finance.Data.EfCore/UserRepository.cs` | — |
| 1.8 | Uncomment and update `UserController` with a `POST /api/register` endpoint | `Finance.Api/Controllers/UserController.cs` | 1.5 |
| 1.9 | Update the EF entity (`UserEntity`) if `Email` is added | `Finance.Data/Entities/UserEntity.cs` | 1.2 |
| 1.10 | Update `UserConfiguration` with an `Email` column | `Finance.Data.EfCore/Configurations/UserConfiguration.cs` | 1.9 |
| 1.11 | Delete the misplaced `RegisterUserRequest` | `Finance.Application/Handlers/Accounts/RegisterUserRequest.cs` | — |
| 1.12 | Run `dotnet build` and the back-end tests | — | 1.1–1.11 |

### 2.3 Phase 2: Front end — Angular development

| # | Task | Description | Depends on |
|---|-------|-------------|------------|
| 2.1 | Start an Angular project (latest) in `finance-app-web-ui/` with `ng new` | Create `angular.json`, `package.json`, `src/` | — |
| 2.2 | Install dependencies: Angular Material or Bootstrap, HttpClientModule, ReactiveFormsModule | `npm install` | 2.1 |
| 2.3 | Create the module structure: `AuthModule`, `SharedModule` | Angular modules | 2.1 |
| 2.4 | Create the **RegisterComponent** component with a reactive form: name, username, email, password, confirmPassword | `register.component.ts` | 2.3 |
| 2.5 | Implement the synchronous front-end validations: | `register.component.ts` | 2.4 |
| | • **CA-01**: every field is required | | |
| | • **CA-02**: realistic name — letters only, at least 2 characters, no numbers/symbols | | |
| | • **CA-03**: email — regex `^\\S+@\\S+\\.\\S+$` | | |
| | • **CA-04**: password — upper case, lower case, number, symbol (at least 1 of each) | | |
| | • **CA-06**: password confirmation — custom cross-field validator | | |
| | • **CA-07**: password of at least 8 characters | | |
| 2.6 | Show a descriptive error message per field | `register.component.html` | 2.5 |
| 2.7 | Create an **AuthService** with a `register(payload)` method → `POST /api/register` | `auth.service.ts` | 2.3, Phase 1 |
| 2.8 | Configure `environment.ts` with an `apiUrl` that points to the back end | `environments/` | 2.1 |
| 2.9 | Handle the successful answer (CA-08): go to sign in or show a success message | `register.component.ts` | 2.7 |
| 2.10 | Handle the duplicate user error (CA-08): say that the user name is already registered | `register.component.ts` | 2.7 |
| 2.11 | Set up the Angular proxy (`proxy.conf.json`) to develop without CORS | `proxy.conf.json` | 2.1 |
| 2.12 | Check `ng serve` and that the form works | — | 2.1–2.11 |

### 2.4 Mapping HU-0001 → implementation

| Criterion | Back end | Front end |
|----------|---------|----------|
| **CA-01**: Required data | FluentValidation `NotEmpty` in `UserValrul` | ReactiveForms `Validators.required` |
| **CA-02**: Realistic name | Regex + `Length(2, 50)` in `UserValrul` | PatternValidator `^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]{2,}$` |
| **CA-03**: Email format | FluentValidation `EmailAddress()` + regex | Email PatternValidator |
| **CA-04**: Password complexity | Regex (uppercase, lowercase, digit, symbol) in `UserValrul` | Cross-field validation + pattern |
| **CA-05**: Front end and back end | ✅ Applies to every rule above | ✅ Applies to every rule above |
| **CA-06**: Password confirmation | Back end: check in the handler (compare the fields) | Custom validator `passwordMatch` |
| **CA-07**: Minimum length 8 | `Length(8, 64)` in `UserValrul` | `Validators.minLength(8)` |
| **CA-08**: Unique user name | Database query in `UserService`, error if it exists | Show the 409 error of the API |

### 2.5 Phase 3: Integration and verification

| # | Task | Description |
|---|-------|-------------|
| 3.1 | Run a complete `dotnet build` (SDK + back end) | Check that there are no build errors |
| 3.2 | Run the back-end tests | `dotnet test` on the test projects |
| 3.3 | Check `ng build --prod` | No Angular build errors |
| 3.4 | Manual integration test: start the API and the front end, register a user | Check the complete flow |
| 3.5 | Document the result and update HU-0001 if needed | Closing of the story |

---

## 3. Recommended architecture decision

### Email vs UserName (anomaly A1)

CA-03 of HU-0001 mentions the validation of the email format. The recommended decision is:

- **Add an `Email` field** to the `User` model as an independent property.
- **Keep `UserName`** as an optional alias or derived from the email (the part before the `@`).
- **CA-03 applies to `Email`**, not to `UserName` or `Password`.

This does not break the current meaning of the model and meets every acceptance criterion. The email is validated in the front end (regex) and in the back end (FluentValidation `EmailAddress` + regex).

### Handler pattern

The existing handlers (`CreateAccountHandler`) extend `Handler` directly with named methods (they do NOT use MediatR `IRequestHandler`). The recommendation is to **follow the same pattern** for consistency, unless everything is migrated to MediatR in a later phase.

---

*Document generated on 2026-07-13 as part of the action plan for [HU-0001](HU-0001.md).*
