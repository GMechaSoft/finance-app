# ADR-0004: Registro de servicios y repositorios en DI por convención

> Traducción de la versión original en [inglés](../../adr/0004-service-and-repository-registration.md).

**Estado:** Aceptado
**Fecha:** 2026-11-29
**Reemplaza:** el ADR 0006 de la rama `refactor/refactor-old` (estrategia de resolución de interfaces de repositorio)

## 1. Contexto

Los servicios de dominio (`[Service]`) y los repositorios (`[Repository]`) se registran solos en DI al escanear los ensamblados. La rama vieja registraba cada repositorio con `type.GetInterfaces().Single()`. Esa llamada se rompió en cuanto los repositorios heredaron de `EfRepository<…>`, porque `GetInterfaces()` también devuelve `IRepository<TModel>` y las interfaces de la clase base. El ADR 0006 de esa rama la sustituyó por una búsqueda de la "interfaz hoja" basada en tipos, y evitó a propósito las convenciones de nombres.

Cuando el antiguo `Clean.Sdk` se movió a la solución, el registro quedó en `Finance.Infrastructure/Sdk/Extensions/ServiceExtension`, con otra estrategia.

## 2. Decisión

La interfaz se resuelve **por nombre**: `type.GetInterface("I" + type.Name)` (`BuildInterfaceName`).

| Atributo | Se registra como | Si no existe `I{ClassName}` |
|-----------|---------------|-------------------------------|
| `[Service]` | Tipo concreto, más `I{ClassName}` si existe | Solo el tipo concreto |
| `[Repository]` | Tipo concreto e `I{ClassName}` | El arranque falla con `AppException` ("has no interface") |

Los repositorios son puertos del dominio, así que deben consumirse por su interfaz. Un repositorio sin ella es un error de configuración y se ve al arrancar.

## 3. Motivo

- Al comparar por nombre, no importa cuántas interfaces se hereden de `EfRepository` o `IRepository<T>`, y no hay ambigüedad de "primera hoja".
- La convención ya se cumple en todas partes (`UserRepository : IUserRepository`, `UserService : IUserService`). Hacerla explícita falla antes y con más claridad que la heurística basada en tipos.

## 4. Consecuencias

- Una clase cuyo nombre no coincide con el de su interfaz no se registra con ella. En un repositorio, el arranque falla.
- Renombrar un repositorio o su interfaz obliga a renombrar los dos.
- El registro sigue ocurriendo solo en ejecución: si falta `[Service]` o `[Repository]`, la compilación no falla.
