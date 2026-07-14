# [HU-0001] Análisis y Plan de Acción — Register new user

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
| Modelo de dominio | `Finance.Domain/Models/Usuario.cs` | ✅ `Guid Id`, `Nombre`, `NombreUsuario`, `Contrasenia`, `EsActivo` |
| DTO | `Finance.Application/Dtos/UsuarioDto.cs` | ⚠️ `Id` es `int` (debe ser `Guid`) |
| Interfaz de repositorio | `Finance.Domain/Ports/Repositories/IUsuarioRepository.cs` | ✅ `ValidarUsuarioAsync`, `HabilitarAsync`, `DeshabilitarAsync` |
| Repositorio EF Core | `Finance.Data.EfCore/UserRepository.cs` | ⚠️ `ValidarUsuarioAsync` lanza `NotImplementedException` |
| Repositorio Dapper | `Finance.Data.Dapper.MSSQL/UserRepository.cs` | ✅ CRUD completo, `ValidarUsuarioAsync` sin implementar |
| Configuración EF | `Finance.Data.EfCore/Configurations/ConfigurationUsuario.cs` | ✅ `CHAR(64)` para hash, índice único en `NombreUsuario` |
| Perfil AutoMapper | `Finance.Application/Mappers/UsuarioMProfile.cs` | ⚠️ Funcional pero mapea `Contrasenia` en un solo sentido |
| Reglas de validación | `Finance.Application/ValidationRules/UsuarioValrul.cs` | ⚠️ No cubre todos los CA de HU-0001 |
| Servicio de dominio | `IUsuarioService` / `UsuarioService` | ❌ **NO EXISTE** |
| Handler de aplicación | `RegistrarUsuarioHandler` | ❌ **NO EXISTE** |
| Controller | `Finance.Api/Controllers/UserController.cs` | ❌ **Totalmente comentado** |
| Hasher (SHA256) | `Finance.Application/Utilidades/Hasher.cs` | ✅ `Hasher.ToSha256(string)` |
| JWT Auth | `Finance.Infrastructure/Extensions/WebApiProvider.cs` | ✅ Configurado con `AuthOptions` |
| DI Wiring | `Finance.Infrastructure/Extensions/` | ✅ Auto-descubrimiento por atributos (`[Service]`, `[AplicacionHandler]`, `[Repository]`) |
| Entidad EF | `Finance.Data/Entities/UsuarioEntity.cs` | ✅ Hereda de `Usuario` |
| Request mal ubicado | `Finance.Application/Handlers/CuentasContables/RegistrarUsuarioRequest.cs` | ❌ Hereda de `CuentaDto`, ubicación incorrecta |

### 1.3 Anomalías Detectadas

| # | Anomalía | Archivos | Impacto |
|---|----------|----------|---------|
| A1 | **Email vs Username**: HU-0001 CA-03 requiere validación de email, pero el modelo tiene solo `NombreUsuario` | `Usuario.cs`, `UsuarioDto.cs` | Alto — requiere decisión de diseño |
| A2 | **Tipo de Id inconsistente**: `UsuarioDto.Id` es `int`, `Usuario.Id` es `Guid` | `UsuarioDto.cs` | Alto — error de compilación en mapping |
| A3 | **Controller comentado**: `UserController` 100% comentado, referencia a `IUsuarioService` inexistente | `UserController.cs` | Alto — bloquea la API |
| A4 | **Servicio de dominio faltante**: No existe `IUsuarioService` ni `UsuarioService` | — | Alto — capa crítica ausente |
| A5 | **Handler de aplicación faltante**: No existe handler con `[AplicacionHandler]` | — | Alto — capa de orquestación ausente |
| A6 | **`ValidarUsuarioAsync` no implementado**: Ambos repositorios lanzan `NotImplementedException` | `UserRepository.cs` (EF Core + Dapper) | Alto — lógica de login bloqueada |
| A7 | **Request mal ubicado**: `RegistrarUsuarioRequest` hereda de `CuentaDto` en lugar de `UsuarioDto` | `RegistrarUsuarioRequest.cs` | Bajo — archivo huérfano a eliminar |
| A8 | **Validaciones desalineadas**: Reglas actuales no cumplen los CA (min 10 chars para Contrasenia vs requisito HU de 8; no hay validación de nombre realista, email, etc.) | `UsuarioValrul.cs` | Alto — seguridad y UX incorrectas |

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
| 0.1 | Validar decisión arquitectónica: añadir campo `Email` al modelo `Usuario` vs usar `NombreUsuario` como email | Diagrama + justificación | Architect |
| 0.2 | Definir contrato de `IUsuarioService` | Interfaz + especificación | Architect |
| 0.3 | Definir `RegisterUserRequest` y `RegisterUserResponse` | Records/schemas | Architect |
| 0.4 | Decidir si el handler usará MediatR `IRequestHandler` o el patrón existente (Handler + método nombrado) | ADR 0002 | Architect |
| 0.5 | Documentar decisiones en ADR | `docs/adr/0002-user-registration.md` | Documenter |

### 2.2 Fase 1: Backend — Completar API de registro

| # | Tarea | Archivo(s) | Depende de |
|---|-------|------------|------------|
| 1.1 | Crear `IUsuarioService` + `UsuarioService` con `[Service]` | `Finance.Domain/Services/IUsuarioService.cs`, `UsuarioService.cs` | Fase 0 |
| 1.2 | Actualizar `UsuarioDto`: cambiar `Id` a `Guid`, añadir `Email`, `ConfirmContrasenia` | `Finance.Application/Dtos/UsuarioDto.cs` | Fase 0 |
| 1.3 | Actualizar `UsuarioMProfile` para mapeo completo bidireccional | `Finance.Application/Mappers/UsuarioMProfile.cs` | 1.2 |
| 1.4 | Crear `RegisterUserRequest` + `RegisterUserResponse` en `Handlers/Usuarios/` | `Finance.Application/Handlers/Usuarios/` | 1.2 |
| 1.5 | Crear `RegistrarUsuarioHandler` con `[AplicacionHandler]` | `Finance.Application/Handlers/Usuarios/RegistrarUsuarioHandler.cs` | 1.1, 1.4 |
| 1.6 | Actualizar `UsuarioValrul` para cubrir todos los CA de HU-0001 | `Finance.Application/ValidationRules/UsuarioValrul.cs` | 1.2 |
| 1.7 | Implementar `ValidarUsuarioAsync` en repositorio EF Core | `Finance.Data.EfCore/UserRepository.cs` | — |
| 1.8 | Descomentar y actualizar `UserController` con endpoint `POST /api/registrar` | `Finance.Api/Controllers/UserController.cs` | 1.5 |
| 1.9 | Actualizar entidad EF (`UsuarioEntity`) si se añade `Email` | `Finance.Data/Entities/UsuarioEntity.cs` | 1.2 |
| 1.10 | Actualizar `ConfigurationUsuario` con columna `Email` | `Finance.Data.EfCore/Configurations/ConfigurationUsuario.cs` | 1.9 |
| 1.11 | Eliminar `RegistrarUsuarioRequest` mal ubicado | `Finance.Application/Handlers/CuentasContables/RegistrarUsuarioRequest.cs` | — |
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
| 2.7 | Crear **AuthService** con método `register(payload)` → `POST /api/registrar` | `auth.service.ts` | 2.3, Fase 1 |
| 2.8 | Configurar `environment.ts` con `apiUrl` apuntando al backend | `environments/` | 2.1 |
| 2.9 | Manejar respuesta exitosa (CA-08): redirección a login o mensaje de éxito | `register.component.ts` | 2.7 |
| 2.10 | Manejar error de usuario duplicado (CA-08): mostrar mensaje de username ya registrado | `register.component.ts` | 2.7 |
| 2.11 | Implementar Proxy de Angular (`proxy.conf.json`) para desarrollo sin CORS | `proxy.conf.json` | 2.1 |
| 2.12 | Verificar `ng serve` y funcionalidad del formulario | — | 2.1–2.11 |

### 2.4 Mapeo HU-0001 → Implementación

| Criterio | Backend | Frontend |
|----------|---------|----------|
| **CA-01**: Datos requeridos | FluentValidation `NotEmpty` en `UsuarioValrul` | ReactiveForms `Validators.required` |
| **CA-02**: Nombre realista | Regex + `Length(2, 50)` en `UsuarioValrul` | PatternValidator `^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]{2,}$` |
| **CA-03**: Formato email | FluentValidation `EmailAddress()` + regex | PatternValidator email |
| **CA-04**: Complejidad password | Regex (uppercase, lowercase, digit, symbol) en `UsuarioValrul` | Validación cross-field + pattern |
| **CA-05**: Frontend y Backend | ✅ Aplica a todas las reglas anteriores | ✅ Aplica a todas las reglas anteriores |
| **CA-06**: Confirmación password | Backend: validación en handler (comparar campos) | Custom validator `passwordMatch` |
| **CA-07**: Longitud mínima 8 | `Length(8, 64)` en `UsuarioValrul` | `Validators.minLength(8)` |
| **CA-08**: Username único | Query a BD en `UsuarioService`, error si existe | Mostrar error 409 desde API |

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

### Sobre el Email vs NombreUsuario (Anomalía A1):

La HU-0001 menciona en CA-03 la validación de formato de correo electrónico. La decisión recomendada es:

- **Añadir campo `Email`** al modelo `Usuario` como propiedad independiente.
- **Mantener `NombreUsuario`** como alias opcional o derivado del email (parte antes del `@`).
- **CA-03 aplica sobre `Email`**, no sobre `NombreUsuario` o `Contrasenia`.

Esto evita romper la semántica actual del modelo y cumple con todos los criterios de aceptación. La validación de email se aplica tanto en frontend (regex) como en backend (FluentValidation `EmailAddress` + regex).

### Sobre el Patrón del Handler:

Los handlers existentes (`RegistrarCuentaContableHandler`) extienden `Handler` directamente con métodos nombrados (NO usan MediatR `IRequestHandler`). Se recomienda **seguir el mismo patrón** para mantener consistencia, a menos que se decida migrar todo a MediatR en una fase posterior.

---

*Documento generado el 2026-07-13 como parte del plan de acción para [HU-0001](HU-0001.md).*
