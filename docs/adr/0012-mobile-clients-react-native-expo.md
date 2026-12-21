# ADR-0012: Mobile and Future Web Clients with React Native + Expo

**Status:** Accepted; amended on 2026-12-20 (section 4): the connected mobile app and the shared packages were removed
**Date:** 2026-12-06
**Related:** [ADR-0008](0008-jwt-authentication.md), [ADR-0011](0011-single-compose.md), issue #40 (HU-0040)

## 1. Context

The web client is Angular (`finance-app-ui`) and is settled. A mobile client is needed. Two products are foreseen, with different needs:

| | Connected system | All-in-one system |
|---|---|---|
| Data | Server: API + database | Local, on the phone |
| Business logic | In the .NET API | Re-implemented on the device |
| Users | Many: register, login, JWT, ownership per user | One: no authentication, no identification |
| Clients | Mobile and, later, a React web app | Mobile only |
| Screens | Those of the API | Free: they may differ |

The sibling project `gafete-system` already chose React Native + Expo with platform ports for its mobile app, and a monorepo with shared packages.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Stack | React Native with Expo (managed) and Expo Router. Android first; only modules shipped in Expo Go until native code is needed. iOS is added later behind the same ports |
| Location | `finance-app-clients/`, an npm-workspaces monorepo (`packages/*`, `apps/*`), next to `finance-app-ui`. npm, not pnpm: it is what the repo already uses, and Metro with pnpm needs hoisting workarounds that give nothing here |
| Two systems, two apps | `apps/mobile` (connected, this phase), `apps/web` (connected, React, future) and `apps/mobile-local` (all-in-one, future). The all-in-one app is **not** a mode of the connected one: authentication belongs only to the connected system, so no common port hides that difference |
| `packages/core` | Pure TypeScript with no runtime dependencies, no React, no React Native, no DOM and no authentication concepts. Finance models and domain errors |
| `packages/api-client` | HTTP client of the Finance API: repository interfaces, `fetch` adapters, token handling through a `TokenStore` port, `UnauthorizedError`, `UserProfile`. Depends only on `core`. Connected system only |
| Business rules | **Not** re-implemented in TypeScript in this phase: the API applies them and the app shows its 400/404/409 messages. Re-implementing them is part of the all-in-one system, where it will be decided |
| Dependency rules | `core` imports nothing from the workspace; `api-client` → `core`; `apps/mobile` → `core` and `api-client`; `apps/mobile-local` → `core`, never `api-client`. Enforced by a test over the `package.json` files |
| Sources, not builds | Packages export `src/index.ts`; Metro and Vitest consume the TypeScript directly, with no build step |
| Tests | Vitest for pure logic (`core`, `api-client`). No React Native component tests, as in gafete-system |
| Config | `EXPO_PUBLIC_API_URL` (`.env`, see `.env.example`); `10.0.2.2:8080` reaches the host API from the Android emulator |

## 3. Consequences

- The connected mobile app and a future React web app can share `core` and `api-client` unchanged.
- `core` stays free of server concepts, so the all-in-one app can reuse its models and add its own persistence and rules without pulling in HTTP or sessions.
- Repository interfaces live in `api-client` for now. If the all-in-one system turns out to share their shape, they move to `core` then.
- Amounts travel as `number` with two decimals, as the API sends them. Money arithmetic belongs to the all-in-one phase and will need a decimal-safe approach.
- Enums travel as numbers (the API has no string enum converter), and error bodies use PascalCase (`Message`, `Validations`) because `ExceptionMiddleware` serializes with default options, while normal responses are camelCase. The client absorbs both.
- Without a build step, packages cannot be published as-is; that is not needed by any app in the monorepo.

## 4. Amendment (2026-12-20): no connected mobile app, no shared packages

The web (`finance-app-ui`) already works from the browser of a phone, so a dedicated client of the API for phones is not worth its cost. The packages were there to be shared between apps, and no app will share them. The whole of `finance-app-clients/` was removed: `apps/mobile`, `packages/core`, `packages/api-client` and the boundary test. No React web app (`apps/web`) is planned either.

| Topic | Now |
|-------|-----|
| Mobile access to the connected system | The web, in the browser of the phone. It has its own models and HTTP services and never used these packages |
| Only planned mobile app | The local one (HU-0040, #40): Android first, no authentication, its own local database, the business rules on the device, no data shared with the server. Its location and stack are decided when it is built; section 2 is only a reference |
| Shared packages | None. Each app keeps its own models |
| End-to-end test of the API | The live smoke test of `api-client` left with it. No automated test calls the API over HTTP any more |
