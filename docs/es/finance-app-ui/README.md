# FinanceAppWebUi

> Traducción de la versión original en [inglés](../../../finance-app-ui/README.md).

Este proyecto se generó con [Angular CLI](https://github.com/angular/angular-cli) versión 22.0.6.

## Servidor de desarrollo

Para arrancar un servidor local de desarrollo, ejecuta:

```bash
ng serve
```

Con el servidor en marcha, abre `http://localhost:4200/` en el navegador. La aplicación se recarga sola cuando cambias algún archivo fuente.

Las llamadas a `/api` van a la API en `http://localhost:8080` (`proxy.conf.json`), por ejemplo la de `docker compose up -d`.

## Estructura

| Carpeta (`src/app/`) | Contenido |
|---------------------|---------|
| `core/` | Contratos de la API (`models.ts`), sesión, interceptor y guards, formatos, mensajes de error, segmentos de URL de las cuentas (`slugs.ts`) |
| `services/` | Un servicio HTTP por recurso de la API |
| `features/` | Pantallas: `login`, `register`, `holders` (titulares), `accounts` (lista, detalle con movimientos, formularios), `card` (datos de la tarjeta de crédito, compras, extractos), `categories` |
| `testing/` | Datos y utilidades del DOM para las pruebas; no forman parte del build |

El código está en inglés; los textos y las URL que ve el usuario están en español. Los ids nunca se muestran, ni siquiera en la barra de direcciones: una cuenta se señala por su nombre (`/cuentas/ahorros-nomina`). Las reglas de negocio no se repiten aquí: las aplica la API y las pantallas muestran sus mensajes.

## Build

Para construir el proyecto ejecuta:

```bash
ng build
```

Compila el proyecto y deja el resultado en la carpeta `dist/`. Por defecto, el build de producción optimiza la aplicación en rendimiento y velocidad.

## Pruebas unitarias

Para ejecutar las pruebas unitarias con [Vitest](https://vitest.dev/):

```bash
ng test
```

## Pruebas de extremo a extremo

Para las pruebas de extremo a extremo (e2e), ejecuta:

```bash
ng e2e
```

Angular CLI no trae por defecto un framework de pruebas de extremo a extremo. Puedes elegir el que te convenga.

## Más recursos

Para más información sobre Angular CLI, con la referencia detallada de los comandos, visita [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli).
