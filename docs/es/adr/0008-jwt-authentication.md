# ADR-0008: Autenticación JWT, autorización y propiedad de los datos

> Traducción de la versión original en [inglés](../../adr/0008-jwt-authentication.md).

**Estado:** Aceptado
**Fecha:** 2026-12-03
**Modifica:** [ADR-0002](0002-user-registration.md) (hash de contraseñas)

## 1. Contexto

Solo existía el registro. No había inicio de sesión, ningún endpoint pedía token (`Program.cs` llamaba a `UseAuthorization` sin `UseAuthentication`) y `User` no estaba ligado a los datos, así que cualquiera podía leer o cambiar cualquier cuenta. Las contraseñas se guardaban como un SHA-256 sin salt, que se ataca rápido por fuerza bruta y da hashes iguales para contraseñas iguales.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Inicio de sesión | `POST api/Auth/login` (`SignInCommand`: `Identifier` = nombre de usuario o email, `Password`). `UserService.AuthenticateAsync` carga el usuario y comprueba el hash. Usuario desconocido, contraseña incorrecta y usuario inactivo lanzan `UnauthorizedException` con el mismo mensaje (→ 401). Con un usuario desconocido también se calcula el hash, para que el tiempo de respuesta no revele qué nombres de usuario existen |
| Nombre de usuario y email | Los nombres de usuario ya no pueden contener `@` (reglas del dominio y de Application). Un identificador con `@` se busca como email y, si no, como nombre de usuario: sin ambigüedad y con una sola búsqueda indexada |
| Token | JWT HS256 emitido por `JwtTokenProvider` (puerto `ITokenProvider`): `sub` = id del usuario, `unique_name`, `jti`, `iat`/`nbf`/`exp`. El emisor, la audiencia, la clave y la duración vienen de `AuthOptions`. La clave debe tener ≥ 32 bytes; con opciones incompletas el arranque falla (`ConfigurationException`) |
| Validación | `AddJwtBearer` con la misma clave, emisor y audiencia, solo `HS256`, caducidad obligatoria, 1 minuto de tolerancia de reloj y `MapInboundClaims = false` |
| Autorización | Una política de respaldo exige un usuario autenticado en todos los endpoints. Solo `POST api/User` y `POST api/Auth/login` son `[AllowAnonymous]`. No hay roles |
| Usuario actual | `ICurrentUserProvider` (puerto del dominio) lee `sub` de la petición (`HttpContextCurrentUserProvider`). Los handlers pasan el id a los servicios de dominio; los servicios no saben nada de HTTP |
| Propiedad | `Person.UserId` (obligatorio, inmutable, FK `Restrict`). Una cuenta pertenece al dueño de su persona; una nota, al dueño de su cuenta. Los repositorios exponen `IUserOwnedRepository<T>` (`GetForUserAsync`, `ListForUserAsync`), que filtran en la consulta. El registro de otro usuario se informa como 404, nunca 403, para que no se puedan sondear ids |
| Hash de la contraseña | `Hasher`: PBKDF2-HMAC-SHA256, salt aleatorio de 16 bytes, 600.000 iteraciones (OWASP), guardado como `pbkdf2-sha256.{iterations}.{salt}.{hash}` (≤ 128 caracteres, `varchar(128)`). El formato lleva su coste, así que se puede subir más adelante. La verificación usa `FixedTimeEquals` |
| Perfil | `GET api/User/me` devuelve `UserProfileDto` (id, name, userName, email). El registro responde ahora 201 con el mismo DTO, que no tiene campo de contraseña |
| Paquetes | `Microsoft.IdentityModel.*` fijado en una sola versión (8.14.0): JwtBearer 8.0 trae Protocols 7.x mientras Tokens se resuelve en 8.x |

## 3. Consecuencias

- Los clientes deben llamar a `POST api/Auth/login` y enviar `Authorization: Bearer {token}`. Swagger tiene un botón "Authorize".
- Los usuarios guardados con el hash SHA-256 viejo no pueden iniciar sesión; deben registrarse de nuevo. Las personas que ya existían no tienen dueño, así que la migración `AutenticacionPropiedadYFechaDeNota` no puede añadir la FK sobre filas viejas: hay que recrear las bases de desarrollo (`docker compose down -v`).
- No hay token de refresco ni revocación: un token vale hasta que caduca (`AuthOptions:ExpireTimeSpan`, 1 h en Docker). Desactivar a un usuario tiene efecto en su siguiente inicio de sesión.
- El [ADR-0024](0024-kept-sessions.md) añade una sesión opcional que el navegador conserva y que se puede revocar. El token de acceso sigue como se describe aquí.
- `AuthOptions` se lee de `AppSettings` (el escaneo de `[AppSettingProvider]` solo cubre el ensamblado Domain, así que `IOptions<AuthOptions>` no está enlazado).
- Cada petición que toca una cuenta o una nota hace una consulta que llega hasta la persona para comprobar el dueño. `Persons.UserId` y `Notes(AccountId, Date)` tienen índice.
