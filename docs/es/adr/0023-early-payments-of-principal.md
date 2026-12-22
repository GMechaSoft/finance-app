# ADR-0023: Abonos a capital

**Estado:** Aceptado
**Fecha:** 2026-12-22
**Relacionados:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0020](0020-loan-conditions-and-schedule.md), [ADR-0021](0021-balance-is-the-sum-of-notes.md), issue #55 (HU-0055), #14, #28

## 1. Contexto

Las cuotas de una compra y la tabla de un crédito se calculan a partir de la nota de la compra o de las condiciones, nunca se guardan (ADR-0017, ADR-0020). Un pago solo bajaba el saldo, y lo que un pago de tarjeta excedía quedaba a favor (ADR-0018). Los bancos hacen otra cosa con eso: abonan a capital y el plan cambia. Después de un pago así, las cuotas de la app dejaban de coincidir con las del banco.

Tarjetas y créditos son distintos (como se aplica en Colombia): en la tarjeta el orden es fijo y no se elige nada; en el crédito el usuario elige entre terminar antes o pagar menos cada mes.

## 2. Decisión

### Tarjetas

| Tema | Decisión |
|------|----------|
| Qué se guarda | Nada nuevo. Todo crédito de la tarjeta es un pago |
| Orden | Un pago cubre lo que los extractos facturaron y falta por pagar. El resto abona a capital de las compras hechas hasta ese día, las más antiguas primero. Lo que exceda todo el capital queda a favor |
| Efecto | Siempre menos cuotas: cada compra mantiene el valor de su cuota |
| Cálculo | `CardLedger` recorre compras y pagos corte a corte, porque lo que un pago cubre depende de lo facturado hasta entonces. `CardPurchase` guarda las cuotas que resultan. Esto reemplaza la regla del "saldo a favor" de ADR-0018 |

### Créditos

| Tema | Decisión |
|------|----------|
| Qué se guarda | `PrepaymentEffect` en la nota crédito (`ReduceTerm` \| `ReduceInstalment`). Un crédito sin él es un pago normal y no cambia la tabla. Sin tabla nueva: la nota ya tiene fecha, valor y, si el dinero sale de otra cuenta, la transferencia (ADR-0015) |
| Cálculo | `AmortizationSchedule` lee esas notas |
| Límites | No antes del desembolso; no más que el capital que se debe a esa fecha. Se valida en `NoteService`, así que corregir una nota también se valida |
| API | `GET api/Account/{id}/loan/prepayment/preview` muestra lo que queda sin abonar y con cada efecto, sin guardar. `POST api/Account/{id}/loan/prepayment` lo guarda |

### Ambos

El capital abonado deja de generar interés el día del abono: la cuota siguiente cobra el interés del capital restante por todo el periodo, más el del abonado por los días hasta el abono. Las cuotas ya facturadas no cambian.

## 3. Consecuencias

- Borrar un pago restaura el plan: no se sobrescribió nada.
- Los extractos de tarjeta dependen ahora de todo el historial de pagos. Una tarjeta con pagos o compras antiguos faltantes o equivocados mostrará capital abonado donde el banco no.
- Una devolución registrada como crédito de la tarjeta se trata como un pago: no anula una compra en particular.
- Algún banco puede aplicar el excedente en otro orden (por ejemplo, por tasa); eso pediría un ajuste por tarjeta.
- Rediferir sin abonar (#28) no está cubierto; necesita guardar un cambio del plan.
