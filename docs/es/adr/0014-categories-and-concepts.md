# ADR-0014: Categorías y conceptos

> Traducción de la versión original en [inglés](../../adr/0014-categories-and-concepts.md).

**Estado:** Aceptado
**Fecha:** 2026-12-17
**Relacionado:** [ADR-0008](0008-jwt-authentication.md), issue #3 (HU-0003)

## 1. Contexto

Los usuarios quieren clasificar sus notas para ver en qué se gasta el dinero. La lista es personal, y las notas que ya existen no tienen clasificación.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Dos entidades | `Category` pertenece a un usuario y `Concept` a una categoría. Dos tablas en lugar de una que se referencia a sí misma: hay exactamente dos niveles |
| Dueño | Un concepto no tiene columna de usuario; su dueño es el de su categoría, igual que una cuenta lo toma de su persona |
| Nota | `CategoryId` y `ConceptId` son opcionales. La categoría se guarda aunque haya concepto, así que una nota puede tener solo categoría. Se rechaza un concepto sin su categoría, y también uno de otra. Un concepto nunca cambia de categoría, así que las parejas guardadas siguen siendo coherentes |
| Desactivar | Una categoría o un concepto inactivo no se puede elegir, pero las notas que lo tienen lo conservan, también cuando se corrigen por otro motivo. Solo se comprueba una elección nueva |
| Eliminar | Con notas: 409. Una categoría sin notas se elimina junto con sus conceptos. Las claves foráneas son `Restrict` |
| Nombres | Únicos en el usuario (categoría) o en la categoría (concepto), sin distinguir mayúsculas; si no, 409 |
| Conjunto inicial | El registro guarda Hogar, Servicios, Crédito, Tarjeta, Estudios y Deducciones, sin conceptos, en la misma unidad de trabajo que el usuario. Son categorías normales |
| Cambio de estado | `POST {id}/activate` y `POST {id}/deactivate`: el estado activo no forma parte de `Update`, igual que en `User` |

## 3. Consecuencias

- Los usuarios registrados antes de este cambio no tienen categorías: la historia pide el conjunto solo al registrarse. Pueden crear las suyas.
- Con el proveedor Dapper el usuario se escribe de inmediato, antes que sus categorías, así que un fallo entre medias deja un usuario sin ellas. Los proveedores EF guardan todo o nada.
- Que un nombre sea único sin distinguir mayúsculas lo comprueba el servicio; el índice de la base sí las distingue en PostgreSQL. Dos peticiones simultáneas podrían guardar "Viajes" y "viajes".
