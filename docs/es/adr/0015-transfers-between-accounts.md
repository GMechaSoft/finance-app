# ADR-0015: Transferencias entre cuentas propias

> Traducción de la versión original en [inglés](../../adr/0015-transfers-between-accounts.md).

**Estado:** Aceptado
**Fecha:** 2026-12-17
**Relacionado:** [ADR-0009](0009-account-types.md), [ADR-0010](0010-identifiers.md), issue #4 (HU-0004)

## 1. Contexto

Mover dinero entre dos cuentas exigía escribir dos notas a mano, sin nada que las mantuviera iguales.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Qué es una transferencia | Sus dos notas: un débito en el origen y un crédito en el destino. No hay tabla de transferencias, porque solo repetiría el valor, la fecha y el comentario de las notas |
| Enlace | Las dos notas llevan el mismo `TransferId`, el id de la nota débito. La persistencia sigue asignando todos los ids (ADR-0010). Un índice único sobre `TransferId` + `Type` permite un débito y un crédito |
| La otra cuenta | Cada nota guarda también `CounterpartAccountId`, así que una lista puede decir "Transferencia a Tarjeta Visa" sin más consultas. Una nota nunca cambia de cuenta, así que la copia no puede quedar desactualizada |
| Crear | `POST api/Transfer`. Las dos notas y los dos saldos se guardan en una unidad de trabajo |
| Corregir y eliminar | Con los endpoints de notas, desde cualquiera de los dos lados. El valor, la fecha y el comentario son comunes; la categoría y el concepto son de cada nota. El tipo no puede cambiar: es la dirección de la transferencia |
| Pagar una deuda | Una transferencia a una cuenta `Credit` o `Debt`. Nada especial: la nota crédito sube su saldo negativo |
| Reglas de saldo | Las de cada cuenta. También se rechaza corregir o eliminar cuando el destino, un activo, ya gastó el dinero |
| Moneda | Las dos cuentas deben tener la misma, porque las dos notas tienen el mismo valor |

## 3. Consecuencias

- Una transferencia se crea sin categoría. Se puede añadir después corrigiendo una de las notas. Los informes de gastos deben excluir las notas con `TransferId`, o el dinero movido entre cuentas propias contaría como gastado.
- Se puede seguir cambiando la moneda de una cuenta que tiene transferencias, como con cualquier otra nota: los importes no se convierten.
