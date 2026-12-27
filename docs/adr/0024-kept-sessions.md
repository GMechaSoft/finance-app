# ADR-0024: Sessions Kept by the Browser

**Status:** Accepted
**Date:** 2026-12-26
**Related:** [ADR-0008](0008-jwt-authentication.md)

## 1. Context

ADR-0008 issues one access token with no way to renew it. The web app keeps it in `sessionStorage`, so closing the tab or the end of its lifetime sends the user back to the sign in page. A longer lifetime would not fix it (the tab still has to stay open) and would leave a token that cannot be revoked valid for longer.

## 2. Decision

The user can ask, at sign in, for the browser to keep the session ("Mantener sesión iniciada", off by default). The access token does not change. What is added is a second credential whose only use is to get new access tokens.

| Topic | Decision |
|-------|----------|
| Credential | `{sessionId}.{secret}`, with 256 random bits of secret. The database stores only its SHA-256 (`RememberedSessions`): a copy of it does not give access. A fast hash is enough for a random secret |
| Where it lives | A cookie that is `HttpOnly` (scripts cannot read it), `SameSite=Strict`, `Path=/api/Auth` and persistent. It never travels in a response body |
| Endpoints | `POST api/Auth/login` with `rememberMe` sets the cookie; `POST api/Auth/refresh` answers like login and replaces it; `POST api/Auth/logout` ends the session on the server and deletes the cookie. A sign in ends the session of a cookie already present |
| Rotation | Every renewal replaces the secret. The one just replaced is still accepted for 30 seconds, without a new cookie, for tabs that renew at once. Later it means two holders of the same token: the session ends |
| Concurrency | `SecretHash` is a concurrency token: of two renewals at the same time only one replaces it |
| End | A fixed time from the sign in (`AuthOptions:RememberedSessionLifetime`, 7 days by default); renewing does not extend it. It also ends on sign out, when the user is inactive, or on reuse |
| Forged requests (CSRF) | Only `refresh` and `logout` authenticate with the cookie. Besides `SameSite=Strict`, both require the header `X-Session-Request`, which another origin cannot add without a preflight that CORS rejects. Every other endpoint still takes only the `Authorization` header |
| Plain HTTP | The cookie is `Secure` unless `AuthOptions:SecureCookie` is `false`. The Docker instances turn it off: they are served over HTTP, and the browser would drop the cookie |
| One host, several instances | Cookies are not separated by port, so each instance names its own (`AuthOptions:CookieName`) |
| Injected scripts (XSS) | nginx sends a `Content-Security-Policy` that only allows the app's own scripts and connections. Styles allow inline ones, which Angular needs; critical CSS inlining is off because it uses an inline event handler |
| Web | The interceptor renews once when the token is missing or a call answers 401, shared by the calls waiting, and retries. The guards renew before sending anyone to sign in |

## 3. Consequences

- Without the box, nothing changes: no cookie and no row.
- Over plain HTTP anyone who can listen on the network can copy the cookie, as they already can the password and the token. The cookie lasts longer than the token. Rotation ends the session when both copies are used, but it does not prevent the first use. HTTPS is the real fix.
- `HttpOnly` stops a script from taking the cookie, not from using it while the page is open. The content security policy and Angular's escaping are what keep scripts out.
- Access tokens still cannot be revoked: after signing out or deactivating a user, an issued one works until it expires. Keep `ExpireTimeSpan` short (1 h in Docker); with kept sessions there is no reason to lengthen it.
- If the answer of a renewal is lost on the way, the browser keeps the replaced secret; after 30 seconds it counts as reuse and the user signs in again.
- There is no list of sessions and no "sign out everywhere". Expired rows are deleted at the user's next kept sign in.
- A client that is not a browser (the future MCP layer) can use the same endpoints, but it is not decided here.
