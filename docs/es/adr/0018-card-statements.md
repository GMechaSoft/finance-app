# ADR-0018: Extractos de la tarjeta calculados a partir de las notas

> Traducción de la versión original en [inglés](../../adr/0018-card-statements.md).

**Estado:** Aceptado
**Fecha:** 2026-12-17
**Relacionado:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), issue #7 (HU-0007)

## 1. Contexto

Un extracto lista lo que una tarjeta factura en una fecha y cuánto queda por pagar. Guardarlo necesita un proceso que se ejecute al cerrar cada corte y que haya que corregir cada vez que cambia una compra anterior.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Almacenamiento | Ninguno. `CardStatement` se calcula a partir de la tarjeta y sus notas. El siguiente extracto tiene la siguiente cuota de cada compra porque lo dice la fecha, no porque se haya ejecutado algo |
| Cuál | `GET api/Account/{id}/statement?date=`: el que factura esa fecha; sin ella, el último que cerró. La respuesta trae las fechas del anterior y del siguiente |
| Total del mes | Cuotas más el interés de ese extracto: el registrado cuando lo hay, el calculado si no |
| Saldo anterior | Deuda inicial más extractos anteriores menos los pagos hasta el día de corte. Negativo cuando se pagó por adelantado. Se muestra aparte del total del mes y cuenta en lo que queda por pagar |
| Pagos | Cualquier crédito de la tarjeta: la transferencia del ADR-0015, un depósito o una devolución. Cubren primero la deuda más antigua, así que un pago tardío salda el extracto viejo |
| Pagar | `POST api/Transfer` hacia la tarjeta. Sin endpoint propio |
| Estado | Abierto hasta que termina su día; después pagado, pendiente, o vencido cuando pasó la fecha de pago |
| Interés y saldo | El saldo de la tarjeta solo se mueve con notas, así que el interés necesita una. `POST api/Account/{id}/statement/interest` lo guarda como un débito marcado con su extracto (`InterestClosingDate`). Se puede repetir: la nota toma el interés actual. Un índice único permite uno por extracto |
| Interés del banco | El interés de la app es una estimación. Si se corrige el valor de la nota registrada a lo que cobró el banco, el extracto, lo que queda por pagar y lo que cubre un pago usan ese valor, en ese extracto y en los siguientes |

## 3. Consecuencias

- Si el interés no se registra, el saldo de la tarjeta es mejor que el real en esa cantidad. La web lo avisa en el extracto. Es una acción explícita porque leer no debe escribir, y no hay un planificador.
- Con el interés registrado, lo que queda por pagar más las cuotas todavía no facturadas es igual a la deuda de la tarjeta.
- Un interés registrado no sigue las correcciones posteriores de las compras: se cobra como está guardado hasta que se vuelva a registrar. La web muestra los dos valores cuando difieren.
- El interés de cada compra sigue siendo calculado, así que las filas de un extracto pueden no sumar el interés que cobra.
- Corregir una compra antigua, o cambiar el día de corte, cambia los extractos pasados. No son una copia de lo que envió el banco.
- No hay interés de mora ni pago mínimo.
- El presupuesto (HU-0008) puede tomar `pending` y `paymentDueDate` del extracto.
