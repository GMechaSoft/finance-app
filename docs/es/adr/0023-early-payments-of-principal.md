# ADR-0023: Los abonos a capital son notas crédito marcadas

**Estado:** Aceptado
**Fecha:** 2026-12-22
**Relacionados:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0020](0020-loan-conditions-and-schedule.md), [ADR-0021](0021-balance-is-the-sum-of-notes.md), issue #55 (HU-0055), #14, #28

## 1. Contexto

Las cuotas de una compra y la tabla de un crédito se calculan a partir de la nota de la compra o de las condiciones, nunca se guardan (ADR-0017, ADR-0020). Un pago solo baja el saldo: cubre primero la deuda más antigua y no cambia el plan. Los bancos también permiten abonar a capital, eligiendo entre terminar antes o pagar menos cada mes. La app no podía registrarlo, y después de un abono sus cuotas dejaban de coincidir con las del banco.

## 2. Decisión

| Tema | Decisión |
|------|----------|
| Dónde vive | En la propia nota crédito: `Prepayment(Effect, PurchaseId)`, columnas `PrepaymentEffect` y `PrepaidNoteId`. Sin tabla nueva: la nota ya tiene la fecha, el valor y, si el dinero sale de otra cuenta, la transferencia (ADR-0015) |
| Destino | En tarjeta nombra la compra (llave foránea a su nota, `Restrict`). En un crédito no hay. Los demás tipos de cuenta no aceptan abonos (409) |
| Efecto | `ReduceTerm` mantiene la cuota y termina antes; `ReduceInstalment` mantiene el número y baja cada una |
| Cálculo | `CardPurchase` y `AmortizationSchedule` leen los abonos entre las notas de la cuenta. El capital abonado deja de generar interés el día del abono: la cuota siguiente cobra el interés del capital restante por todo el periodo, más el del abonado por los días hasta el abono |
| Extractos | Un abono no es un pago normal: no cubre lo que los extractos ya facturaron. Lo que no encuentre capital (cambiaron las fechas de la tarjeta) cuenta como pago, así el dinero no se pierde |
| Límites | No antes de la compra o el desembolso; no más que el capital sin facturar antes de esa fecha ni abonado ya. Se valida en `NoteService`, así que corregir una nota también se valida. Una compra con abonos no se borra ni se reduce por debajo de ellos (409) |
| Vista previa | `GET api/Account/{id}/prepayment/preview` calcula lo que queda sin abonar y con cada efecto, sin guardar. `POST api/Account/{id}/prepayment` lo guarda |

## 3. Consecuencias

- Borrar el abono restaura el plan: no se sobrescribió nada.
- Rediferir sin abonar (#28) no está cubierto; necesita guardar un cambio del plan.
- Un banco puede redondear o contar días distinto; la conciliación con su extracto es #33.
