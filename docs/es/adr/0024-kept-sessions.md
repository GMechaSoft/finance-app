# ADR-0024: Sesiones que conserva el navegador

**Estado:** Aceptado
**Fecha:** 2026-12-26
**Relacionados:** [ADR-0008](0008-jwt-authentication.md)

## 1. Contexto

El ADR-0008 emite un único token de acceso sin forma de renovarlo. La web lo guarda en `sessionStorage`, así que cerrar la pestaña o llegar al final de su vigencia devuelve al usuario al inicio de sesión. Una vigencia más larga no lo resuelve (la pestaña tiene que seguir abierta) y deja válido por más tiempo un token que no se puede revocar.

## 2. Decisión

El usuario puede pedir, al iniciar sesión, que el navegador la conserve («Mantener sesión iniciada», desmarcada por defecto). El token de acceso no cambia. Se añade una segunda credencial que solo sirve para obtener tokens de acceso nuevos.

| Tema | Decisión |
|------|----------|
| Credencial | `{idDeSesión}.{secreto}`, con 256 bits aleatorios de secreto. La base de datos guarda solo su SHA-256 (`RememberedSessions`): una copia de ella no da acceso. Para un secreto aleatorio basta un hash rápido |
| Dónde vive | Una cookie `HttpOnly` (los scripts no la leen), `SameSite=Strict`, `Path=/api/Auth` y persistente. Nunca viaja en el cuerpo de una respuesta |
| Endpoints | `POST api/Auth/login` con `rememberMe` crea la cookie; `POST api/Auth/refresh` responde como el inicio de sesión y la reemplaza; `POST api/Auth/logout` termina la sesión en el servidor y borra la cookie. Un inicio de sesión termina la sesión de una cookie que ya estuviera |
| Rotación | Cada renovación reemplaza el secreto. El recién reemplazado se sigue aceptando 30 segundos, sin cookie nueva, para las pestañas que renuevan a la vez. Después significa que hay dos poseedores del mismo token: la sesión termina |
| Concurrencia | `SecretHash` es un token de concurrencia: de dos renovaciones simultáneas solo una lo reemplaza |
| Fin | Un plazo fijo desde el inicio de sesión (`AuthOptions:RememberedSessionLifetime`, 7 días por defecto); renovar no lo alarga. También termina al cerrar sesión, si el usuario está inactivo o ante una reutilización |
| Peticiones falsificadas (CSRF) | Solo `refresh` y `logout` se autentican con la cookie. Además de `SameSite=Strict`, ambos exigen la cabecera `X-Session-Request`, que otro origen no puede añadir sin una consulta previa que CORS rechaza. El resto de endpoints sigue aceptando solo la cabecera `Authorization` |
| HTTP sin cifrar | La cookie es `Secure` salvo que `AuthOptions:SecureCookie` sea `false`. Las instancias Docker lo desactivan: se sirven por HTTP y el navegador descartaría la cookie |
| Un equipo, varias instancias | Las cookies no se separan por puerto, así que cada instancia nombra la suya (`AuthOptions:CookieName`) |
| Scripts inyectados (XSS) | nginx envía una `Content-Security-Policy` que solo permite los scripts y las conexiones de la propia aplicación. Los estilos admiten los que van en línea, que Angular necesita; la inserción del CSS crítico se desactiva porque usa un manejador de eventos en línea |
| Web | El interceptor renueva una vez cuando falta el token o una llamada responde 401, compartido por las llamadas en espera, y reintenta. Las guardas renuevan antes de mandar a nadie al inicio de sesión |

## 3. Consecuencias

- Sin la casilla no cambia nada: no hay cookie ni fila.
- Por HTTP sin cifrar, quien pueda escuchar la red puede copiar la cookie, como ya puede copiar la contraseña y el token. La cookie dura más que el token. La rotación termina la sesión cuando se usan las dos copias, pero no impide el primer uso. La solución de fondo es HTTPS.
- `HttpOnly` impide que un script se lleve la cookie, no que la use mientras la página está abierta. Lo que deja fuera a los scripts es la política de seguridad de contenido y el escapado de Angular.
- Los tokens de acceso siguen sin poder revocarse: tras cerrar sesión o desactivar un usuario, uno ya emitido funciona hasta que caduca. Conviene mantener `ExpireTimeSpan` corto (1 h en Docker); con las sesiones conservadas no hay motivo para alargarlo.
- Si la respuesta de una renovación se pierde en el camino, el navegador se queda con el secreto reemplazado; pasados 30 segundos cuenta como reutilización y el usuario vuelve a iniciar sesión.
- No hay lista de sesiones ni «cerrar en todas partes». Las filas vencidas se borran en el siguiente inicio de sesión conservado del usuario.
- Un cliente que no es un navegador (la futura capa MCP) puede usar los mismos endpoints, pero aquí no se decide.
