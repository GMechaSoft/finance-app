# ADR-0022: Movimientos programados en su propia tabla

> Traducción de la versión original en [inglés](../../adr/0022-scheduled-and-done-movements.md).

**Estado:** Aceptado
**Fecha:** 2026-12-21
**Relacionado:** [ADR-0014](0014-categories-and-concepts.md), [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0021](0021-balance-is-the-sum-of-notes.md), issue #8 (HU-0008), #9, #12

## 1. Contexto

El usuario planea cada mes en una hoja de cálculo: los ingresos y egresos que espera, un valor que puede ser estimado y, después, el valor que de verdad pagó. La app solo conoce movimientos que ya ocurrieron, así que no puede decir qué falta por pagar o por recibir (HU-0008). Las decisiones del 2026-12-21 (bitácora) fijan el alcance:

- Un movimiento está **programado** o **efectuado**. Uno programado no mueve ningún saldo.
- **Estimado** es una marca aparte sobre el valor, no un estado.
- Los pagos de tarjeta y de préstamo se pueden programar como **transferencias**.
- No hay objeto de nómina, ni cuenta puente, ni método de pago "mix".

Mientras un pago no se hace, el usuario puede no saber de dónde sale la plata ni a dónde va: el pago de una tarjeta puede salir del efectivo o de una cuenta de ahorros, y eso se decide ese día. Un movimiento programado es un plan, no un movimiento de una cuenta.

## 2. Decisión

| Tema | Decisión |
|------|----------|
| Dónde vive | Modelo y tabla propios, `ScheduledMovement`, del usuario (`UserId`). `Note` no cambia: los movimientos son solo lo que ya ocurrió. No hay un campo de estado que enviar: lo define la acción. "Crear movimiento" (`POST api/Note`, `api/Transfer`, `api/Purchase`) guarda un movimiento efectuado, como hoy, y "Crear movimiento programado" (`POST api/ScheduledMovement`) guarda un plan. Los formularios y endpoints actuales de movimientos no cambian |
| Qué tiene | `Kind` (`Income` \| `Expense` \| `Transfer`), `Date`, `Amount`, `IsEstimate`, `IsPreviousMonth`, `CategoryId`, `ConceptId`, `Comment`, `AccountId` (de dónde se paga o dónde se recibe) y `DestinationAccountId` (solo en `Transfer`). Ambas cuentas son opcionales mientras está programado, y ambas se pueden cambiar con `Update` |
| Marcas | `IsEstimate` (aún no se sabe el valor) e `IsPreviousMonth` (corresponde al periodo anterior). `bool` simples, editables, sin efecto en ningún cálculo. Las lee #12 |
| Saldo | Sin cambios: ADR-0021 sigue valiendo, el saldo es la suma de los movimientos. Un programado no es un movimiento, así que queda fuera del saldo, de "Recalcular saldo", de los extractos (ADR-0018) y de las cuotas (ADR-0017) sin ningún filtro |
| Marcar como efectuado | `POST api/ScheduledMovement/{id}/done` con el valor real, la fecha en que ocurrió y las cuentas (el destino solo en una transferencia). La web las trae llenas desde el plan. Copia el movimiento a su lugar final: un movimiento (`Income` → abono, `Expense` → débito) o una transferencia (ADR-0015), con la categoría, el concepto y la observación del plan, a través de `NoteService`, en una unidad de trabajo. Desde ahí aplican las reglas de saldo de la cuenta |
| Después de efectuado | El plan **no se borra**: se marca como efectuado (`DoneDate`, el día en que se marcó) y guarda `NoteId`, el movimiento que produjo (en una transferencia, el débito, que es su `TransferId`). Conserva su valor planeado, fecha, cuentas, `IsEstimate` e `IsPreviousMonth`, para que el resumen del mes (#12) compare lo programado contra lo efectuado a través de `NoteId`. Un plan efectuado no se edita ni se vuelve a efectuar (409); el movimiento se corrige o se borra con los endpoints de movimientos |
| Borrar su movimiento | Borrar el movimiento de un plan efectuado (o cualquiera de los dos de su transferencia) **reabre el plan**: `NoteService` limpia su `NoteId` y `DoneDate` en la misma unidad de trabajo, y el plan vuelve a pendiente con sus valores planeados. El pago no ocurrió |
| Enlace | Solo el plan conoce el movimiento (`ScheduledMovement.NoteId`). `Note` no tiene ningún campo sobre planes: un movimiento no sabe si fue programado o estimado |
| Un mes o varios | Un movimiento programado es siempre una sola ocurrencia, de un mes. Lo que se repite (el arriendo todos los meses) es un movimiento recurrente de #9, que genera un programado por mes (#9, CA-02). Cada uno se marca como efectuado por su lado, en su mes, con su cuenta y su propio valor; el recurrente se queda |
| Transferencia programada | `Kind = Transfer`. Origen y destino se deciden, y pueden cambiar, hasta que se efectúa. La misma moneda se revisa al efectuarla |
| Pago del extracto | `POST api/Account/{id}/statement/payment?date=` crea una transferencia programada hacia la tarjeta por el `Pending` del extracto, con fecha en su `PaymentDueDate` y sin origen. Después nada la une al extracto |
| Gasto con tarjeta | Un gasto programado que se efectúa en una tarjeta queda como compra de una cuota; el plan de cuotas se le agrega después con `PUT api/Purchase` |
| Validación | Crear y editar siguen las reglas de los modelos: valor > 0 con 2 decimales, fecha obligatoria, largo de la observación, categoría y concepto del usuario (uno inactivo solo se rechaza como elección nueva, ADR-0014). Las cuentas, si vienen, deben ser del usuario; una transferencia no puede tener la misma cuenta en ambos lados. Marcar como efectuado exige las cuentas |
| Llaves foráneas | `CategoryId`, `ConceptId`: `Restrict`, así que una categoría o concepto con planes se desactiva, no se borra (409), igual que con movimientos. `AccountId`, `DestinationAccountId`: `NO ACTION`. Un plan no depende de una cuenta: `AccountService` quita la cuenta de los planes pendientes en la misma unidad de trabajo antes de borrarla. Se hace en código y no con `SET NULL` porque SQL Server rechaza dos caminos de borrado en cascada de una tabla a otra ("multiple cascade paths"). `NoteId`: `SET NULL`, como red de seguridad de la regla anterior |
| Endpoints | `api/ScheduledMovement`: GET lista (`?month=2026-12`, `?accountId=`, `?done=`), GET `{id}`, POST (201), PUT `{id}`, DELETE `{id}` (204), `POST {id}/done` |
| Dónde se crea | Desde dos lugares, ambos guardan un `ScheduledMovement` con el mismo endpoint: dentro de una cuenta (su página ofrece "Programar movimiento" junto al "Nuevo movimiento" de hoy, con esa cuenta ya puesta como `AccountId`, o como `DestinationAccountId` en una transferencia hacia ella), y desde la página de movimientos programados con su propio formulario, donde todas las cuentas son opcionales |
| Listas | Por fecha y luego id. La lista de movimientos de una cuenta en la web muestra los planes de esa cuenta aparte de sus movimientos (CA-08), y una vista del mes muestra todos los planes del mes |
| Persistencia | Migración `ScheduledMovements`: solo una tabla nueva. Los movimientos y saldos existentes no cambian |

## 3. Consecuencias

- Los movimientos siguen siendo "lo que pasó" y ADR-0021 no cambia: nada que lea movimientos (saldo, recálculo, extractos, cuotas, informes, el servidor MCP de #39) tiene que filtrar planes.
- Un plan se puede crear antes de conocer sus cuentas, y sus cuentas pueden cambiar hasta que se paga.
- La tabla de programados guarda el plan de cada mes, pendiente y efectuado; lo que pasó vive en los movimientos. El resumen del mes (#12) lee ambos.
- La categoría, el concepto y la observación se copian al movimiento cuando el plan se efectúa; después cada uno se edita por su lado, y el movimiento es la verdad de lo que pasó.
- Borrar un movimiento tiene que buscar el plan que apunta a él. El movimiento sigue sin campos sobre planes: la búsqueda va desde el lado del plan (`NoteId`).
- Los movimientos recurrentes (#9) generan los programados de cada mes; cómo se define un recurrente y cuándo los genera se decide en #9.
- Un plan sin cuenta no aparece en la lista de ninguna cuenta, solo en la vista del mes.
