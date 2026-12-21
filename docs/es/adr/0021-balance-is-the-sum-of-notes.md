# ADR-0021: El saldo es la suma de los movimientos, sin saldo inicial

> Traducción de la versión original en [inglés](../../adr/0021-balance-is-the-sum-of-notes.md).

**Estado:** Aceptado
**Fecha:** 2026-12-20
**Relacionado:** [ADR-0009](0009-account-types.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0020](0020-loan-conditions-and-schedule.md), issue #27 (HU-0027)

**Reemplaza:** el saldo inicial de la cuenta (`Account.InitialBalance`) y el campo "Deuda actual" de la primera versión de la HU-0027.

## 1. Contexto

Una cuenta se creaba con un saldo inicial, guardado en `Account.InitialBalance`, que nunca cambiaba. `Balance` era el saldo inicial más los movimientos. Las pruebas manuales mostraron que esa cifra queda suelta en todos los tipos:

- En una tarjeta no tiene cuotas, interés ni fecha, así que un extracto no sabe cuándo cobrarla. `CardStatement` la restaba de cada saldo anterior.
- En un préstamo lo que se debe ya está en las condiciones (`Loan.Principal`, ADR-0020), que calculan las cuotas; el saldo inicial lo repite.
- En ninguna cuenta se podía corregir después de crearla.

## 2. Decisión

| Tema | Decisión |
|------|----------|
| Saldo | `Balance` es siempre la suma de `Note.SignedAmount` de la cuenta. Una cuenta nueva empieza en 0 |
| Creación | Ningún tipo pide saldo inicial ni deuda actual. El constructor de creación y `AccountInput` no tienen saldo |
| Dinero o deuda de partida | El usuario lo registra después como un movimiento, con los formularios de siempre: un abono en un activo, compras o un débito en una tarjeta, el desembolso en un préstamo. La app nunca crea ese movimiento por su cuenta |
| Recálculo | `RecalculateBalance` deja `Balance = Σ movimientos` |
| Extractos | `CardStatement` ya no recibe la cuenta: el saldo anterior son las cuotas facturadas menos los pagos |
| Datos existentes | La migración `DropInitialBalance` borra la columna sin convertirla en movimientos. Su `Down` vuelve a crear la columna como `Balance − Σ movimientos`, que es justo el valor que tenía |
| Inversiones | Por ahora no hay "monto invertido": es una historia aparte |

## 3. Consecuencias

- Una sola fuente de verdad: cada peso de un saldo tiene un movimiento con fecha que se puede corregir o borrar.
- Una cuenta migrada desde una base con saldo inicial conserva su `Balance` guardado, pero "Recalcular saldo" la deja en la suma de sus movimientos hasta que el usuario registre el movimiento que falta. Los datos reales no eran definitivos, así que se aceptó.
- Una deuda de tarjeta anterior a la app se cobra en el extracto de la fecha de su movimiento, con las cuotas y el interés que el usuario le dé.
- El API ya no recibe `balance` en `POST api/Account` ni devuelve `initialBalance`. Si un cliente todavía envía `balance`, se ignora.
