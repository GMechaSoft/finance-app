# [HU-0001] Análisis y plan de acción — Registrar un usuario nuevo

> Traducción de la versión original en [inglés](../../stories/HU-0001-analysis-plan.md).

> Plan del 2026-07-13, conservado como registro. El código ha cambiado mucho desde entonces: ver el [ADR-0002](../adr/0002-user-registration.md) y `CLAUDE.md`.

## 1. Análisis del Código

### 1.1 Estructura General del Proyecto

| Capa | Ubicación | Estado |
|------|-----------|--------|
| **Clean.Sdk** (SDK reutilizable) | `Clean.Sdk/` | ✅ Completo — Clean Architecture + CQRS, atributos DI, EF Core |
| **Backend .NET 8 API** | `finance-app/finance-app-dotnet-business/` | 🟡 Parcial — CRUD de Cuentas/Notas funcional, Usuarios incompleto |
| **Frontend Angular** | `finance-app/finance-app-web-ui/` | ❌ No existe — solo configs `.vscode` |

### 1.2 Diagnóstico del Módulo de Usuarios (Backend)

| Componente | Archivo | Estado |
|------------|---------|--------|
| Modelo de dominio | `Finance.Domain/Models/User.cs` | ✅ `Guid Id`, `Name`, `UserName`, `Password`, `IsActive` |
| DTO | `Finance.Application/Dtos/UserDto.cs` | ⚠️ `Id` es `int` (debe ser `Guid`) |
| Interfaz de repositorio | `Finance.Domain/Ports/Repositories/IUserRepository.cs` | ✅ `ValidateUserAsync`, `EnableAsync`, `DisableAsync` |
| Repositorio EF Core | `Finance.Data.EfCore/UserRepository.cs` | ⚠️ `ValidateUserAsync` lanza `NotImplementedException` |
| Repositorio Dapper | `Finance.Data.Dapper.MSSQL/UserRepository.cs` | ✅ CRUD completo, `ValidateUserAsync` sin implementar |
| Configuración EF | `Finance.Data.EfCore/Configurations/UserConfiguration.cs` | ✅ `CHAR(64)` para hash, índice único en `UserName` |
| Perfil AutoMapper | `Finance.Application/Mappers/UserMProfile.cs` | ⚠️ Funcional pero mapea `Password` en un solo sentido |
| Reglas de validación | `Finance.Application/ValidationRules/UserValrul.cs` | ⚠️ No cubre todos los CA de HU-0001 |
| Servicio de dominio | `IUserService` / `UserService` | ❌ **NO EXISTE** |
| Handler de aplicación | `RegisterUserHandler` | ❌ **NO EXISTE** |
| Controller | `Finance.Api/Controllers/UserController.cs` | ❌ **Totalmente comentado** |
| Hasher (SHA256) | `Finance.Application/Utilities/Hasher.cs` | ✅ `Hasher.ToSha256(string)` |
| JWT Auth | `Finance.Infrastructure/Extensions/WebApiProvider.cs` | ✅ Configurado con `AuthOptions` |
| DI Wiring | `Finance.Infrastructure/Extensions/` | ✅ Auto-descubrimiento por atributos (`[Service]`, `[AplicacionHandler]`, `[Repository]`) |
| Entidad EF | `Finance.Data/Entities/UserEntity.cs` | ✅ Hereda de `User` |
| Request mal ubicado | `Finance.Application/Handlers/Accounts/RegisterUserRequest.cs` | ❌ Hereda de `AccountDto`, ubicación incorrecta |

### 1.3 Anomalías Detectadas

| # | Anomalía | Archivos | Impacto |
|---|----------|----------|---------|
| A1 | **Email vs Username**: HU-0001 CA-03 requiere validación de email, pero el modelo tiene solo `UserName` | `User.cs`, `UserDto.cs` | Alto — requiere decisión de diseño |
| A2 | **Tipo de Id inconsistente**: `UserDto.Id` es `int`, `User.Id` es `Guid` | `UserDto.cs` | Alto — error de compilación en mapping |
| A3 | **Controller comentado**: `UserController` 100% comentado, referencia a `IUserService` inexistente | `UserController.cs` | Alto — bloquea la API |
| A4 | **Servicio de dominio faltante**: No existe `IUserService` ni `UserService` | — | Alto — capa crítica ausente |
| A5 | **Handler de aplicación faltante**: No existe handler con `[AplicacionHandler]` | — | Alto — capa de orquestación ausente |
| A6 | **`ValidateUserAsync` no implementado**: Ambos repositorios lanzan `NotImplementedException` | `UserRepository.cs` (EF Core + Dapper) | Alto — lógica de login bloqueada |
| A7 | **Request mal ubicado**: `RegisterUserRequest` hereda de `AccountDto` en lugar de `UserDto` | `RegisterUserRequest.cs` | Bajo — archivo huérfano a eliminar |
| A8 | **Validaciones desalineadas**: Reglas actuales no cumplen los CA (min 10 chars para la contraseña vs requisito HU de 8; no hay validación de nombre realista, email, etc.) | `UserValrul.cs` | Alto — seguridad y UX incorrectas |

### 1.4 Estado del Frontend

| Aspecto | Estado |
|---------|--------|
| Proyecto Angular | ❌ No iniciado — no existe `angular.json`, `package.json`, ni `src/` |
| Config VS Code | ✅ `launch.json` apunta a `http://localhost:4200`, `tasks.json` con tarea `npm-start` |
| Dependencias | ❌ Sin Node Modules, sin Angular CLI configurado |

---

## 2. Plan de Acción

El plan sigue el **Ciclo Atómico de Desarrollo**: Diseño → Documentación (ADR) → Implementación.

### 2.1 Fase 0: Diseño y ADR

| # | Tarea | Artefacto | Responsable |
|---|-------|-----------|-------------|
| 0.1 | Validar decisión arquitectónica: añadir campo `Email` al modelo `User` vs usar `UserName` como email | Diagrama + justificación | Architect |
| 0.2 | Definir contrato de `IUserService` | Interfaz + especificación | Architect |
| 0.3 | Definir `RegisterUserRequest` y `RegisterUserResponse` | Records/schemas | Architect |
| 0.4 | Decidir si el handler usará MediatR `IRequestHandler` o el patrón existente (Handler + método nombrado) | ADR 0002 | Architect |
| 0.5 | Documentar decisiones en ADR | `docs/adr/0002-user-registration.md` | Documenter |

### 2.2 Fase 1: Backend — Completar API de registro

| # | Tarea | Archivo(s) | Depende de |
|---|-------|------------|------------|
| 1.1 | Crear `IUserService` + `UserService` con `[Service]` | `Finance.Domain/Services/IUserService.cs`, `UserService.cs` | Fase 0 |
| 1.2 | Actualizar `UserDto`: cambiar `Id` a `Guid`, añadir `Email`, `ConfirmPassword` | `Finance.Application/Dtos/UserDto.cs` | Fase 0 |
| 1.3 | Actualizar `UserMProfile` para mapeo completo bidireccional | `Finance.Application/Mappers/UserMProfile.cs` | 1.2 |
| 1.4 | Crear `RegisterUserRequest` + `RegisterUserResponse` en `Handlers/Users/` | `Finance.Application/Handlers/Users/` | 1.2 |
| 1.5 | Crear `RegisterUserHandler` con `[AplicacionHandler]` | `Finance.Application/Handlers/Users/RegisterUserHandler.cs` | 1.1, 1.4 |
| 1.6 | Actualizar `UserValrul` para cubrir todos los CA de HU-0001 | `Finance.Application/ValidationRules/UserValrul.cs` | 1.2 |
| 1.7 | Implementar `ValidateUserAsync` en repositorio EF Core | `Finance.Data.EfCore/UserRepository.cs` | — |
| 1.8 | Descomentar y actualizar `UserController` con endpoint `POST /api/register` | `Finance.Api/Controllers/UserController.cs` | 1.5 |
| 1.9 | Actualizar entidad EF (`UserEntity`) si se añade `Email` | `Finance.Data/Entities/UserEntity.cs` | 1.2 |
| 1.10 | Actualizar `UserConfiguration` con columna `Email` | `Finance.Data.EfCore/Configurations/UserConfiguration.cs` | 1.9 |
| 1.11 | Eliminar `RegisterUserRequest` mal ubicado | `Finance.Application/Handlers/Accounts/RegisterUserRequest.cs` | — |
| 1.12 | Ejecutar `dotnet build` y tests del backend | — | 1.1–1.11 |

### 2.3 Fase 2: Frontend — Desarrollo Angular

| # | Tarea | Descripción | Depende de |
|---|-------|-------------|------------|
| 2.1 | Inicializar proyecto Angular (latest) en `finance-app-web-ui/` con `ng new` | Crear `angular.json`, `package.json`, `src/` | — |
| 2.2 | Instalar dependencias: Angular Material o Bootstrap, HttpClientModule, ReactiveFormsModule | `npm install` | 2.1 |
| 2.3 | Crear estructura de módulos: `AuthModule`, `SharedModule` | Módulos Angular | 2.1 |
| 2.4 | Crear componente **RegisterComponent** con Reactive Form: nombre, username, email, password, confirmPassword | `register.component.ts` | 2.3 |
| 2.5 | Implementar validaciones frontend sincrónicas: | `register.component.ts` | 2.4 |
| | • **CA-01**: Validar required en todos los campos | | |
| | • **CA-02**: Nombre realista — solo letras, min 2 chars, sin números/símbolos | | |
| | • **CA-03**: Email — patrón regex `^\\S+@\\S+\\.\\S+$` | | |
| | • **CA-04**: Password — mayúscula, minúscula, número, símbolo (mínimo 1 cada uno) | | |
| | • **CA-06**: Confirmación de contraseña — validador personalizado cross-field | | |
| | • **CA-07**: Password min 8 caracteres | | |
| 2.6 | Mostrar mensajes de error descriptivos por campo | `register.component.html` | 2.5 |
| 2.7 | Crear **AuthService** con método `register(payload)` → `POST /api/register` | `auth.service.ts` | 2.3, Fase 1 |
| 2.8 | Configurar `environment.ts` con `apiUrl` apuntando al backend | `environments/` | 2.1 |
| 2.9 | Manejar respuesta exitosa (CA-08): redirección a login o mensaje de éxito | `register.component.ts` | 2.7 |
| 2.10 | Manejar error de usuario duplicado (CA-08): mostrar mensaje de username ya registrado | `register.component.ts` | 2.7 |
| 2.11 | Implementar Proxy de Angular (`proxy.conf.json`) para desarrollo sin CORS | `proxy.conf.json` | 2.1 |
| 2.12 | Verificar `ng serve` y funcionalidad del formulario | — | 2.1–2.11 |

### 2.4 Mapeo HU-0001 → Implementación

| Criterio | Backend | Frontend |
|----------|---------|----------|
| **CA-01**: Datos requeridos | FluentValidation `NotEmpty` en `UserValrul` | ReactiveForms `Validators.required` |
| **CA-02**: Nombre realista | Regex + `Length(2, 50)` en `UserValrul` | PatternValidator `^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]{2,}$` |
| **CA-03**: Formato email | FluentValidation `EmailAddress()` + regex | PatternValidator email |
| **CA-04**: Complejidad password | Regex (uppercase, lowercase, digit, symbol) en `UserValrul` | Validación cross-field + pattern |
| **CA-05**: Frontend y Backend | ✅ Aplica a todas las reglas anteriores | ✅ Aplica a todas las reglas anteriores |
| **CA-06**: Confirmación password | Backend: validación en handler (comparar campos) | Custom validator `passwordMatch` |
| **CA-07**: Longitud mínima 8 | `Length(8, 64)` en `UserValrul` | `Validators.minLength(8)` |
| **CA-08**: Username único | Query a BD en `UserService`, error si existe | Mostrar error 409 desde API |

### 2.5 Fase 3: Integración y Verificación

| # | Tarea | Descripción |
|---|-------|-------------|
| 3.1 | Ejecutar `dotnet build` completo (SDK + Backend) | Verificar que no hay errores de compilación |
| 3.2 | Ejecutar tests del backend | `dotnet test` en proyectos de prueba |
| 3.3 | Verificar `ng build --prod` | Sin errores de compilación Angular |
| 3.4 | Prueba de integración manual: levantar API + Frontend, registrar usuario | Verificar flujo completo |
| 3.5 | Documentar resultado y actualizar HU-0001 si es necesario | Cierre de la HU |

---

## 3. Decisión Arquitectónica Recomendada

### Sobre el Email vs UserName (Anomalía A1):

La HU-0001 menciona en CA-03 la validación de formato de correo electrónico. La decisión recomendada es:

- **Añadir campo `Email`** al modelo `User` como propiedad independiente.
- **Mantener `UserName`** como alias opcional o derivado del email (parte antes del `@`).
- **CA-03 aplica sobre `Email`**, no sobre `UserName` o `Password`.

Esto evita romper la semántica actual del modelo y cumple con todos los criterios de aceptación. La validación de email se aplica tanto en frontend (regex) como en backend (FluentValidation `EmailAddress` + regex).

### Sobre el Patrón del Handler:

Los handlers existentes (`CreateAccountHandler`) extienden `Handler` directamente con métodos nombrados (NO usan MediatR `IRequestHandler`). Se recomienda **seguir el mismo patrón** para mantener consistencia, a menos que se decida migrar todo a MediatR en una fase posterior.

---

*Documento generado el 2026-07-13 como parte del plan de acción para [HU-0001](HU-0001.md).*
