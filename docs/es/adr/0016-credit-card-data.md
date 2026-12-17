# ADR-0016: Datos de la tarjeta de crédito en una tabla 1:1

> Traducción de la versión original en [inglés](../../adr/0016-credit-card-data.md).

**Estado:** Aceptado
**Fecha:** 2026-12-17
**Relacionado:** [ADR-0009](0009-account-types.md), issue #5 (HU-0005)

## 1. Contexto

Una tarjeta de crédito necesita datos que ninguna otra cuenta tiene: día de corte, día de pago, cupo y dos tasas. El ADR-0009 previó este momento y dejó dos opciones para los datos: TPH (columnas anulables en `Accounts`) o una tabla 1:1 por tipo.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Almacenamiento | Tabla 1:1 `CreditCards`, cuya clave es el id de la cuenta. Todas las columnas son NOT NULL, algo que TPH no puede ofrecer. `Account`, sus notas y sus consultas no cambian |
| Modelo | `CreditCard`, separado de `Account`. La cuenta lleva el saldo; la tarjeta calcula las fechas y el cupo disponible |
| Opcional | Las tarjetas que ya existían no tienen datos y siguen siendo válidas. Para ellas `GET` responde 204 |
| Endpoints | `GET`, `PUT` (crear o reemplazar) y `DELETE` en `api/Account/{id}/card` |
| Tipo | Solo una cuenta `Credit` acepta los datos (409). Con datos guardados, la cuenta no puede cambiar de tipo hasta que se quiten (409). Eliminar la cuenta elimina los datos de su tarjeta |
| Tasas | El cliente envía un valor y cómo está expresado (EA o MV). Se guarda un solo valor, la tasa efectiva anual, y la mensual se deriva: `1 + EA = (1 + MV)^12`. Guardar las dos permitiría que no coincidieran |
| Precisión de una tasa | 6 decimales del porcentaje, así que una tasa mensual escrita con hasta 4 decimales vuelve igual |
| Rango de una tasa | De 0 a 100 % EA (5,946309 % MV). Por encima de cualquier tasa legal, y detecta una tasa anual enviada como mensual |
| Días | De 1 a 31. En un mes más corto, 31 significa su último día |
| Fecha de pago | El primer día de pago después del cierre del corte, en el mismo mes o en el siguiente |
| Cupo disponible | Cupo menos lo que se debe (el saldo negativo). Puede ser negativo (sobregirada). Un saldo a favor no lo aumenta |

## 3. Consecuencias

- `Account.CutoffDate` se queda: todas las cuentas lo tienen y es obligatorio. En una tarjeta con datos cuenta `ClosingDay`, y la web muestra en su lugar la fecha del próximo corte.
- No hizo falta una estrategia por tipo: `AccountTypeRules` sigue teniendo una sola regla.
- Otro tipo con datos propios (un préstamo, issue #14) sigue el mismo patrón: su propia tabla 1:1.
