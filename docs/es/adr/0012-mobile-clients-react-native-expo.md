# ADR-0012: Cliente móvil y futura web con React Native + Expo

> Traducción de la versión original en [inglés](../../adr/0012-mobile-clients-react-native-expo.md).

**Estado:** Aceptado; modificado el 2026-12-20 (sección 4): se quitaron la app móvil conectada y los paquetes compartidos
**Fecha:** 2026-12-06
**Relacionado:** [ADR-0008](0008-jwt-authentication.md), [ADR-0011](0011-single-compose.md), issue #40 (HU-0040)

## 1. Contexto

El cliente web es Angular (`finance-app-ui`) y eso ya está decidido. Hace falta un cliente móvil. Se prevén dos productos con necesidades distintas:

| | Sistema conectado | Sistema todo en uno |
|---|---|---|
| Datos | Servidor: API + base de datos | Locales, en el teléfono |
| Lógica de negocio | En la API .NET | Reimplementada en el dispositivo |
| Usuarios | Muchos: registro, inicio de sesión, JWT, datos por usuario | Uno: sin autenticación ni identificación |
| Clientes | Móvil y, más adelante, una web en React | Solo móvil |
| Pantallas | Las de la API | Libres: pueden ser distintas |

El proyecto hermano `gafete-system` ya eligió para su app móvil React Native + Expo con puertos de plataforma, y un monorepo con paquetes compartidos.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Tecnología | React Native con Expo (gestionado) y Expo Router. Android primero; solo módulos incluidos en Expo Go hasta que haga falta código nativo. iOS se añade después, detrás de los mismos puertos |
| Ubicación | `finance-app-clients/`, un monorepo de npm workspaces (`packages/*`, `apps/*`), junto a `finance-app-ui`. npm y no pnpm: es lo que ya usa el repo, y Metro con pnpm necesita arreglos de hoisting que aquí no aportan nada |
| Dos sistemas, dos apps | `apps/mobile` (conectada, esta fase), `apps/web` (conectada, React, futura) y `apps/mobile-local` (todo en uno, futura). La app todo en uno **no** es un modo de la conectada: la autenticación pertenece solo al sistema conectado, así que ningún puerto común oculta esa diferencia |
| `packages/core` | TypeScript puro, sin dependencias en ejecución, sin React, sin React Native, sin DOM y sin conceptos de autenticación. Modelos de finanzas y errores de dominio |
| `packages/api-client` | Cliente HTTP de la API de Finance: interfaces de repositorio, adaptadores con `fetch`, manejo del token con un puerto `TokenStore`, `UnauthorizedError`, `UserProfile`. Depende solo de `core`. Solo para el sistema conectado |
| Reglas de negocio | **No** se reimplementan en TypeScript en esta fase: las aplica la API y la app muestra sus mensajes 400/404/409. Reimplementarlas es parte del sistema todo en uno, donde se decidirá |
| Reglas de dependencia | `core` no importa nada del workspace; `api-client` → `core`; `apps/mobile` → `core` y `api-client`; `apps/mobile-local` → `core`, nunca `api-client`. Lo comprueba una prueba sobre los `package.json` |
| Fuentes, no builds | Los paquetes exportan `src/index.ts`; Metro y Vitest consumen el TypeScript directamente, sin paso de build |
| Pruebas | Vitest para la lógica pura (`core`, `api-client`). Sin pruebas de componentes de React Native, como en gafete-system |
| Configuración | `EXPO_PUBLIC_API_URL` (`.env`, ver `.env.example`); `10.0.2.2:8080` llega a la API del host desde el emulador de Android |

## 3. Consecuencias

- La app móvil conectada y una futura web en React pueden compartir `core` y `api-client` sin cambios.
- `core` queda libre de conceptos de servidor, así que la app todo en uno puede reutilizar sus modelos y añadir su propia persistencia y reglas sin arrastrar HTTP ni sesiones.
- Las interfaces de repositorio están por ahora en `api-client`. Si el sistema todo en uno acaba compartiendo su forma, pasarán entonces a `core`.
- Los importes viajan como `number` con dos decimales, como los envía la API. La aritmética con dinero es de la fase todo en uno y necesitará un enfoque seguro con decimales.
- Los enums viajan como números (la API no tiene conversor a texto), y los cuerpos de error usan PascalCase (`Message`, `Validations`) porque `ExceptionMiddleware` serializa con las opciones por defecto, mientras que las respuestas normales son camelCase. El cliente absorbe las dos formas.
- Sin paso de build, los paquetes no se pueden publicar tal cual; ninguna app del monorepo lo necesita.

## 4. Modificación (2026-12-20): sin app móvil conectada ni paquetes compartidos

La web (`finance-app-ui`) ya funciona desde el navegador del teléfono, así que un cliente del API dedicado a teléfonos no compensa su costo. Los paquetes existían para compartirse entre apps, y ninguna app los va a compartir. Se quitó todo `finance-app-clients/`: `apps/mobile`, `packages/core`, `packages/api-client` y la prueba de límites. Tampoco se prevé una web en React (`apps/web`).

| Tema | Ahora |
|------|-------|
| Acceso móvil al sistema conectado | La web, en el navegador del teléfono. Tiene sus propios modelos y servicios HTTP y nunca usó estos paquetes |
| Única app móvil prevista | La local (HU-0040, #40): primero Android, sin autenticación, con su propia base de datos local, las reglas de negocio en el dispositivo y sin compartir datos con el servidor. Su ubicación y tecnología se deciden al construirla; la sección 2 queda solo como referencia |
| Paquetes compartidos | Ninguno. Cada app tiene sus propios modelos |
| Prueba de punta a punta del API | La prueba en vivo de `api-client` se fue con él. Ya ninguna prueba automática llama al API por HTTP |
