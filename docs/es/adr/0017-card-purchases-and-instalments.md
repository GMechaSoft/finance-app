# ADR-0017: Compras con tarjeta como notas débito con un plan de cuotas

> Traducción de la versión original en [inglés](../../adr/0017-card-purchases-and-instalments.md).

**Estado:** Aceptado
**Fecha:** 2026-12-17
**Relacionado:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0016](0016-credit-card-data.md), issue #6 (HU-0006)

## 1. Contexto

Una compra con tarjeta tiene fecha, descripción y valor, que una nota débito ya guarda, más cuotas, una tasa, si es un avance en efectivo y un número de radicado. La nota también mueve el saldo de la tarjeta, del que depende el cupo disponible.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Qué es una compra | Una nota débito de la tarjeta con un `InstalmentPlan`. La nota lleva el valor, la fecha, la descripción (su comentario), la categoría y el concepto. Una tabla aparte los repetiría, o habría que mantenerla al día |
| Almacenamiento | Cuatro columnas anulables en `Notes`, con una restricción check: el plan entero o nada. La misma elección que el enlace de una transferencia (ADR-0015). Con el plan dentro de la nota, crear, corregir y eliminar una compra es una sola escritura |
| Saldo | El valor completo se carga en la fecha de la compra, así que ocupa el cupo de inmediato, como hace un banco |
| Débitos sin plan | Una comisión, o un movimiento registrado antes de esta historia, cuenta como una cuota sin interés. `PUT api/Purchase/{id}` le da un plan |
| Cuotas | Calculadas, nunca guardadas: `CardPurchase` combina la nota con las fechas de corte de la tarjeta. Nada tiene que ejecutarse cuando cierra un corte |
| Tasa | El cliente la envía como anual o mensual (`rate: { value, type }`, como en los datos de la tarjeta). Se calcula y se guarda la mensual, y se devuelven las dos. Se copia de la tarjeta (compras o avances) cuando el cliente no envía ninguna. Un cambio posterior de la tarjeta no cambia las compras pasadas |
| Interés | Ninguno con una cuota, salvo que sea un avance. Primera cuota: valor × tasa × días hasta el corte / 30. Las demás: saldo pendiente × tasa |
| Redondeo | Las cuotas se redondean hacia abajo a centavos y la última se lleva el resto, así que siempre suman el valor |
| Día de corte | Lo que se compra el día de corte se factura ese día. Un corte cierra cuando termina su día |
| Endpoints | `GET api/Account/{id}/purchases`, `POST api/Purchase`, `PUT api/Purchase/{id}`. Se elimina con `DELETE api/Note/{id}` |
| Con los endpoints de notas | Una compra conserva su plan cuando se corrige su nota. No puede convertirse en crédito ni perder su descripción |

## 3. Consecuencias

- Las compras necesitan los datos de la tarjeta (si no, 409): el día de corte sitúa las cuotas.
- Cambiar el día de corte de la tarjeta mueve las fechas de todas las cuotas, también las pasadas, y el interés de la primera.
- El interés no está en el saldo de la tarjeta: pertenece al extracto (HU-0007).
