# ADR-0010: Identificadores

> Traducción de la versión original en [inglés](../../adr/0010-identifiers.md).

**Estado:** Aceptado
**Fecha:** 2026-12-03

## 1. Contexto

Los informes combinarán registros de varias tablas y, con el tiempo, de varias bases (PostgreSQL ahora; SQL Server y Dapper siguen siendo posibles). Los ids no deben colisionar nunca, deben indexarse bien y no deben mostrarse a los usuarios. Opciones: enteros autoincrementales de la base, UUID aleatorios (v4) o UUID ordenados por tiempo (v7, o el GUID secuencial de SQL Server).

## 2. Decisión

- Todo id es un `Guid` que asigna el **backend al guardar el registro**, nunca el dominio ni el cliente (los constructores de creación dejan `Id` vacío; `SaveAsync` devuelve el modelo rehidratado).
- EF Core los genera con su generador de valores para claves `Guid`: en PostgreSQL, Npgsql 9 genera **UUIDv7** (ordenados por tiempo, por ejemplo `01a23f46-5674-7585-…`); en SQL Server, `SequentialGuidValueGenerator` de EF produce GUID ordenados según la comparación de SQL Server. Los dos insertan al final del índice de la clave primaria, así que se indexan como un autoincremental sin sus inconvenientes.
- Sin autoincrementales de la base: un entero solo es único en una tabla y una base, revela el volumen y colisionaría al unir en un informe datos de varias fuentes.
- Los ids viajan en la API (el cliente los necesita para señalar los registros), pero la interfaz muestra las cuentas por su nombre y nunca enseña los ids.

## 3. Consecuencias

- Los ids ocupan 16 bytes en lugar de 4–8. Aceptable para el volumen de unas finanzas personales.
- `Finance.Data.Dapper.MSSQL` sigue usando `Guid.NewGuid()` (aleatorio). Si Dapper llega a ser una opción real, también debería generar ids secuenciales (con .NET 9+, `Guid.CreateVersion7()`).
- Las listas que necesitan un orden estable de inserción pueden desempatar por el id (notas: fecha descendente y luego id descendente).
