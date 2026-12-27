# ADR-0008: JWT Authentication, Authorization and Data Ownership

**Status:** Accepted
**Date:** 2026-12-03
**Amends:** [ADR-0002](0002-user-registration.md) (password hashing)

## 1. Context

Only registration existed. There was no sign in, no endpoint required a token (`Program.cs` called `UseAuthorization` without `UseAuthentication`), and `User` was not linked to the data, so any caller could read or change any account. Passwords were stored as an unsalted SHA-256, which is fast to brute-force and gives equal hashes for equal passwords.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Sign in | `POST api/Auth/login` (`SignInCommand`: `Identifier` = user name or email, `Password`). `UserService.AuthenticateAsync` loads the user and checks the hash. Unknown user, wrong password and inactive user all throw `UnauthorizedException` with the same message (→ 401). For an unknown user it still hashes the password, so response time does not reveal which user names exist |
| User name vs email | User names may no longer contain `@` (domain and Application rules). An identifier with `@` is looked up as an email, otherwise as a user name: no ambiguity, one indexed lookup |
| Token | JWT HS256 issued by `JwtTokenProvider` (`ITokenProvider` port): `sub` = user id, `unique_name`, `jti`, `iat`/`nbf`/`exp`. Issuer, audience, key and lifetime come from `AuthOptions`. The key must have ≥ 32 bytes; incomplete options fail at startup (`ConfigurationException`) |
| Validation | `AddJwtBearer` with the same key, issuer, audience, `HS256` only, required expiry, 1-minute clock skew, `MapInboundClaims = false` |
| Authorization | A fallback policy requires an authenticated user on every endpoint. Only `POST api/User` and `POST api/Auth/login` are `[AllowAnonymous]`. No roles |
| Current user | `ICurrentUserProvider` (domain port) reads `sub` from the request (`HttpContextCurrentUserProvider`). Handlers pass the id to the domain services; services stay free of HTTP |
| Ownership | `Person.UserId` (required, immutable, FK `Restrict`). An account belongs to the owner of its person; a note to the owner of its account. Repositories expose `IUserOwnedRepository<T>` (`GetForUserAsync`, `ListForUserAsync`), which filter in the query. Another user's record is reported as 404, never 403, so ids cannot be probed |
| Password hash | `Hasher`: PBKDF2-HMAC-SHA256, 16-byte random salt, 600,000 iterations (OWASP), stored as `pbkdf2-sha256.{iterations}.{salt}.{hash}` (≤ 128 chars, `varchar(128)`). The format carries its cost, so it can be raised later. Verification uses `FixedTimeEquals` |
| Profile | `GET api/User/me` returns `UserProfileDto` (id, name, userName, email). Registration now answers 201 with the same DTO, which has no password field |
| Packages | `Microsoft.IdentityModel.*` pinned to one version (8.14.0): JwtBearer 8.0 pulls Protocols 7.x while Tokens resolves to 8.x |

## 3. Consequences

- Clients must call `POST api/Auth/login` and send `Authorization: Bearer {token}`. Swagger has an "Authorize" button.
- Users stored with the old SHA-256 hash cannot sign in; they must register again. Existing persons have no owner, so the migration `AutenticacionPropiedadYFechaDeNota` cannot add the FK over old rows: development databases must be recreated (`docker compose down -v`).
- No refresh token or revocation: a token is valid until it expires (`AuthOptions:ExpireTimeSpan`, 1 h in Docker). Disabling a user takes effect at the next sign in.
- [ADR-0024](0024-kept-sessions.md) adds an optional session that the browser keeps and can be revoked. The access token stays as described here.
- `AuthOptions` is read from `AppSettings` (the `[AppSettingProvider]` scan only covers the Domain assembly, so `IOptions<AuthOptions>` is not bound).
- Each request that touches an account or a note does one query that joins up to the person to check the owner. `Persons.UserId` and `Notes(AccountId, Date)` are indexed.
