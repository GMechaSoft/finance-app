# ADR-0011: Un solo archivo de compose para toda la aplicación

> Traducción de la versión original en [inglés](../../adr/0011-single-compose.md).

**Estado:** Aceptado
**Fecha:** 2026-12-03
**Modifica:** [ADR-0003](0003-docker-local-environment.md)

## 1. Contexto

Los archivos de compose estaban en `finance-app-api/` y solo levantaban la API y la base; la web había que ejecutarla con `npm start`. Además dependían de Visual Studio: `docker-compose.dcproj` (en la solución), un `docker-compose.override.yml` que aplica Visual Studio, un `launchSettings.json` raíz con un perfil "Docker Compose", un perfil de arranque "Docker", `DockerComposeProjectPath`/`DockerfileContext` en `Finance.Api.csproj`, el paquete `Microsoft.VisualStudio.Azure.Containers.Tools.Targets` y un arreglo para `.dcproj` en `Directory.Build.props`. Ahora se trabaja en el proyecto con VS Code y otros editores.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Ubicación | `docker-compose.yml` y `docker-compose.mssql.yml` en la raíz del repositorio. Contextos de build: `finance-app-api/` (API, sin cambios) y `finance-app-ui/` (web) |
| Archivos | Un archivo base con la configuración de desarrollo ya fusionada (el override desaparece), más `docker-compose.mssql.yml` para cambiar de base. Todavía no hay un archivo por entorno |
| Contenedor de la web | `finance-app-ui/Dockerfile` en varias etapas: `node:24-alpine` ejecuta `npm ci` y el `ng build` de producción; `nginxinc/nginx-unprivileged:stable-alpine` (sin root, puerto 8080) lo sirve |
| Acceso a la API desde la web | nginx redirige `/api/` a `finance.api:8080`, la misma ruta que usa `proxy.conf.json` en desarrollo, así que el código de la web mantiene URL relativas y no necesita CORS. El destino se resuelve en cada petición con el DNS de Docker, así que nginx arranca incluso antes que la API |
| Puertos | Web `4200`, API `8080` (Swagger), PostgreSQL `5432`, todos modificables (`UI_PORT`, `API_PORT`, `DB_PORT`) |
| Visual Studio | Se eliminan el proyecto de contenedores y sus enganches (los archivos y ajustes del contexto). `Properties/launchSettings.json` conserva el perfil `Finance.Api` |

## 3. Consecuencias

- `docker compose up -d --build` en la raíz levanta toda la aplicación. Ver `README_DOCKER.md`.
- Visual Studio ya no ofrece la depuración "Docker Compose"; cualquier editor usa los mismos comandos. Para depurar la API se ejecuta en el host (`dotnet run`) contra el contenedor de la base.
- El nombre del proyecto es fijo (`name: finance-app`): el volumen de una base creada desde `finance-app-api/` (`finance-app-api_pgdata`) no se reutiliza. De todos modos había que recrearla por la migración del 2026-12-03.
- HTTPS dentro de los contenedores sigue fuera del alcance.
