# ADR-0002: Implementación del registro de usuarios

> Traducción de la versión original en [inglés](../../adr/0002-user-registration.md).

**Estado:** Propuesto — el hash de contraseñas lo reemplaza el [ADR-0008](0008-jwt-authentication.md) (PBKDF2 con salt en lugar de SHA-256)  
**Fecha:** 2026-07-13  
**Deciden:** Arquitecto, Orquestador  
**Historia:** [HU-0001](../stories/HU-0001.md)

> Este es el diseño original. La mayor parte cambió después: los handlers usan MediatR, las reglas de validación están en `Features/Users` y la contraseña debe tener entre 10 y 20 caracteres. `CLAUDE.md` describe el código actual.

## 1. Contexto

El sistema debe implementar el registro de usuarios según la [HU-0001](../stories/HU-0001.md) (8 criterios de aceptación). El módulo de usuarios está a medias: existe el modelo de dominio `User` (sin campo `Email`), `UserController` está comentado por completo, faltan el servicio de dominio y el handler de aplicación, y `UserRepository.ValidateUserAsync` lanza `NotImplementedException`. El código sigue Clean Architecture con patrones CQRS propios y usa los atributos `[Service]`, `[AplicacionHandler]`, `[MapperProfile]` y `[Repository]` para registrarse solo en DI.

## 2. Decisiones

### D1: Añadir el campo `Email` al modelo de dominio `User`

**Motivo:** el CA-03 exige validar el formato del email. El email es un concepto de dominio de primer nivel (identidad, notificaciones, contacto). Añadirlo como propiedad independiente, en lugar de sobrecargar `UserName`, mantiene clara la semántica.

**Impacto:** se modifican `User`, `UserEntity`, `UserDto`, `UserConfiguration`, `UserMProfile` y `UserValrul`.

### D2: Estrategia de validación en dos niveles

**Motivo:** en cada capa hay preocupaciones de validación distintas. `ConfirmPassword` es un asunto de interfaz y no pertenece al modelo de dominio.

| Nivel | Validador | Objetivo | Alcance |
|------|-----------|--------|-------|
| DTO | `RegisterUserRequestValrul` (nuevo) | `RegisterUserRequest` | CA-01 a CA-07: campos obligatorios, nombre realista, formato del email, complejidad de la contraseña, coincidencia de la confirmación |
| Dominio | `UserValrul` (modificado) | `User` | Invariantes del dominio: longitud del hash de la contraseña = 64 caracteres, campos no vacíos después del mapeo |

### D3: Seguir el patrón Handler existente (no MediatR)

**Motivo:** el código usa una clase base propia `Handler` con el atributo `[AplicacionHandler]` y métodos con nombre (por ejemplo, `CreateAccountAsync`). Usar `IRequestHandler` de MediatR introduciría inconsistencia sin un beneficio claro para esta funcionalidad.

**Patrón:** `RegisterUserHandler : Handler` con `[AplicacionHandler]`, inyección con `Lazy<T>` y el método público `RegisterUserAsync(RegisterUserRequest, CancellationToken)`.

### D4: Patrón de servicio con interfaz

**Motivo:** un contrato (`IUserService`) permite probar y sigue el principio de inversión de dependencias. La clase concreta `UserService : Service` lo implementa y usa `[Service]` para que DI la descubra.

**Responsabilidades:**
1. Calcular el hash de la contraseña en claro con `Hasher.ToSha256()`
2. Comprobar que `UserName` es único con `IUserRepository.UserNameExistsAsync()`
3. Comprobar que `Email` es único con `IUserRepository.EmailExistsAsync()`
4. Guardar con `IUserRepository.SaveAsync()` + `SaveChangesAsync()`
5. Devolver el `User` guardado, con la contraseña en hash

### D5: Registro de interfaces en DomainServiceProvider

**Motivo:** `DomainServiceProvider.AddDomainServices()` de finance-app solo registra tipos concretos. Para resolver `Lazy<IUserService>` también debe registrar la relación entre interfaz y clase concreta, como el patrón `ServiceProvider` del SDK.

```csharp
var @interface = type.GetInterface($"I{type.Name}");
services.AddScoped(type);
if (@interface != null)
    services.AddScoped(@interface, type);
```

### D6: Límite del hash de la contraseña

**Motivo:** la contraseña viaja en claro por Request → mapeo del Handler → Service. El servicio calcula el hash de inmediato y construye un `User` nuevo con el hash SHA256 antes de guardarlo. La contraseña en claro nunca se guarda y vive lo mínimo en memoria.

**Mejora futura:** un value object `Password` podría imponer el hash al construirse y eliminar la obsesión por los primitivos.

### D7: El controlador inyecta el Handler, no el Service

**Motivo:** siguiendo el patrón de `NoteController`, el controlador es un adaptador fino. Inyecta `Lazy<RegisterUserHandler>`, no `Lazy<IUserService>`. El handler es la capa de orquestación de la aplicación; el servicio es un asunto interno del dominio.

### D8: `ConfirmPassword` es una propiedad solo de interfaz

**Motivo:** confirmar la contraseña es un patrón de experiencia de usuario del formulario, no una regla de negocio. Pertenece solo a `RegisterUserRequest` (que hereda de `UserDto` y añade `ConfirmPassword`). El modelo de dominio `User` nunca la ve.

## 3. Alternativas consideradas

| Alternativa | Motivo del rechazo |
|-------------|-----------------|
| Usar `UserName` como email (sin campo `Email`) | Semánticamente incorrecto. El CA-03 exige validar el email; el nombre de usuario y el email sirven para cosas distintas. |
| Usar el patrón `IRequestHandler` de MediatR | El código usa un patrón `Handler` propio. La consistencia vale más que adoptar MediatR para una sola funcionalidad. |
| Inyectar `Lazy<IUserService>` directamente en el controlador (sin Handler) | Viola la separación de responsabilidades. El handler es la capa de orquestación; el controlador debe ser un adaptador fino. |
| Poner `ConfirmPassword` en `UserDto` | Contamina el DTO compartido con algo que solo interesa al formulario. `UserDto` se reutiliza en las respuestas de consulta, donde la confirmación no tiene sentido. |
| Registrar `UserService` solo como clase concreta (sin interfaz) | Limita las pruebas y viola DIP. Un contrato es la práctica habitual en Clean Architecture. |

## 4. Consecuencias

**Positivas:**
- Separación limpia: validación del DTO (entradas del formulario) → validación del dominio (invariantes) → servicio (orquestación) → repositorio (persistencia).
- Los 8 criterios de aceptación de la HU-0001 quedan cubiertos con una correspondencia explícita.
- Sigue las convenciones del código, sin desviarse de los patrones.
- La contraseña nunca se guarda en claro.

**Negativas / riesgos:**
- Hay que modificar `DomainServiceProvider`, es decir, el cableado de la infraestructura. Riesgo: romper los registros `[Service]` existentes si falla la lógica de resolución de interfaces.
- La contraseña en claro existe un momento en memoria entre el mapeo del handler y el hash del servicio. Aceptable para el alcance actual.
- `CreateNoteService` no extiende la clase base `Service` (inconsistencia previa). Se recomienda un ticket aparte de deuda técnica.

**Deuda técnica:**
- `CreateNoteService` debería extender `Service`, por consistencia con `CreateAccountService` y el nuevo `UserService`.
- El atributo `[ConfirguracionEntityEfCore]` de `UserConfiguration` tiene un error de escritura ("Confirguracion").

## 5. Cumplimiento

| Criterio | Cubierto por |
|-----------|-----------|
| CA-01: Campos obligatorios | `RegisterUserRequestValrul` (nivel DTO) — `NotEmpty()` en todos los campos |
| CA-02: Nombre realista | `RegisterUserRequestValrul` — regex `^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]{2,50}$` |
| CA-03: Formato del email | `RegisterUserRequestValrul` — `.EmailAddress()` |
| CA-04: Complejidad de la contraseña | `RegisterUserRequestValrul` — regex `^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$` |
| CA-05: Validación en frontend y backend | El validador del DTO cubre el backend; los formularios reactivos de Angular cubren el frontend (fase 2) |
| CA-06: Coincidencia de la confirmación | `RegisterUserRequestValrul` — `Equal(x => x.Password)` en `ConfirmPassword` |
| CA-07: Contraseña de 8 caracteres como mínimo | `RegisterUserRequestValrul` — `.MinimumLength(8)` |
| CA-08: Nombre de usuario único | `UserService` — comprueba con `IUserRepository.UserNameExistsAsync()` + `EmailExistsAsync()` |

## 6. Componentes afectados

### CREAR (5 archivos)
| Archivo | Capa |
|------|-------|
| `Finance.Domain/Ports/Services/IUserService.cs` | Dominio |
| `Finance.Domain/Services/UserService.cs` | Dominio |
| `Finance.Application/Handlers/Users/RegisterUserHandler.cs` | Aplicación |
| `Finance.Application/Handlers/Users/RegisterUserRequest.cs` | Aplicación |
| `Finance.Application/ValidationRules/RegisterUserRequestValrul.cs` | Aplicación |

### MODIFICAR (10 archivos)
| Archivo | Capa | Cambio |
|------|-------|--------|
| `Finance.Domain/Models/User.cs` | Dominio | Añadir la propiedad `Email`; actualizar los constructores |
| `Finance.Domain/Ports/Repositories/IUserRepository.cs` | Dominio | Añadir `UserNameExistsAsync`, `EmailExistsAsync` |
| `Finance.Application/Dtos/UserDto.cs` | Aplicación | `Id`: `int` → `Guid`; añadir `Email` |
| `Finance.Application/Mappers/UserMProfile.cs` | Aplicación | Añadir el mapeo de `Email` y el mapa `Request→User` |
| `Finance.Application/ValidationRules/UserValrul.cs` | Aplicación | Reescribir para los invariantes del dominio (hash = 64 caracteres) |
| `Finance.Data/Entities/UserEntity.cs` | Datos | Pasar `Email` al constructor base |
| `Finance.Data.EfCore/Configurations/UserConfiguration.cs` | Datos | Añadir la configuración de la columna `Email` |
| `Finance.Data.EfCore/UserRepository.cs` | Datos | Añadir `[Repository]`; implementar los métodos nuevos |
| `Finance.Api/Controllers/UserController.cs` | API | Descomentar; inyectar el handler; `POST api/user` |
| `Finance.Infrastructure/Extensions/DomainServiceProvider.cs` | Infra | Registrar las interfaces junto a los tipos concretos |

### ELIMINAR (1 archivo)
| Archivo | Motivo |
|------|--------|
| `Finance.Application/Handlers/Accounts/RegisterUserRequest.cs` | Mal ubicado; hereda de `AccountDto` |
