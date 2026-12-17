# ADR-0013: Catálogo de entidades financieras

> Traducción de la versión original en [inglés](../../adr/0013-financial-institutions-catalog.md).

**Estado:** Aceptado
**Fecha:** 2026-12-17
**Relacionado:** [ADR-0010](0010-identifiers.md), issue #11 (HU-0011)

## 1. Contexto

`Account.FinancialInstitutionId` era un `Guid` obligatorio pero libre: nada lo comprobaba y la app móvil enviaba uno fijo de relleno. El usuario debe elegir el banco, la billetera o el efectivo de una lista y ver su nombre.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Alcance | Un catálogo compartido por todos los usuarios, de solo lectura. Los usuarios no crean entidades: "Otra entidad" cubre lo que falte |
| Datos | Los siembra el modelo de EF (`FinancialInstitutionsCatalog`, `HasData`), así que van en las migraciones de cada proveedor. Un cambio de la lista es una migración nueva. InMemory no tiene migraciones: el arranque llama a `EnsureCreated` para guardar la siembra |
| Ids | Fijos en la siembra, una excepción al ADR-0010: los datos de referencia deben tener el mismo id en todas las bases |
| Cuentas antiguas | "Otra entidad" conserva el id de relleno de la app móvil (`…0001`). La migración le asigna cualquier otro id desconocido y después añade la clave foránea (`Restrict`) |
| Modelo | `FinancialInstitution` solo tiene el constructor de rehidratación: la aplicación nunca crea ni edita una. El puerto de su repositorio es de solo lectura y no extiende `IRepository<T>` |
| Validación | Crear una cuenta, o cambiar su entidad, con un id que no está en el catálogo responde 404, igual que con una persona que no existe |
| Nombre | La cuenta sigue devolviendo solo `financialInstitutionId`. Los clientes ya cargan el catálogo para el formulario, así que sacan el nombre de ahí; una segunda copia del nombre en `AccountDto` añadiría un join o una búsqueda a cada respuesta de cuenta |

## 3. Consecuencias

- `GET api/FinancialInstitution` devuelve `{ id, name, type }`, ordenado por tipo (banco, billetera digital, efectivo, otra) y nombre. Necesita sesión, como el resto.
- La lista es la de Colombia, donde se usa la app. Otro país significa más filas y probablemente una columna de país.
- Si los usuarios piden sus propias entidades, se añade un dueño opcional a la tabla en lugar de un segundo catálogo.
