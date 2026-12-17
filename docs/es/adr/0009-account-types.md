# ADR-0009: Tipos de cuenta como etiqueta con reglas por tipo

> Traducción de la versión original en [inglés](../../adr/0009-account-types.md).

**Estado:** Aceptado (datos de la tarjeta de crédito: [ADR-0016](0016-credit-card-data.md))
**Fecha:** 2026-12-03

## 1. Contexto

`Account.Type` (`Debit`, `Credit`, `Debt`, `Investment`) era solo una etiqueta: todos los tipos usaban la regla de los activos (saldo ≥ 0), así que una tarjeta de crédito no podía registrar una compra por encima de su saldo. Se evaluaron dos diseños:

- **A. Una clase, una etiqueta de tipo y reglas que dependen de ella.** Una tabla `Accounts` y una tabla `Notes` que la referencia.
- **B. Una clase (y una tabla) por tipo**: `DebitAccount`, `CreditAccount`, `Wallet`…, cada una con sus reglas.

| Criterio | A. Etiqueta + reglas | B. Clase/tabla por tipo |
|-----------|----------------|--------------------------|
| Notas (movimientos) | Una FK a una tabla | Una FK polimórfica (una FK anulable por tipo, o una tabla de notas por tipo) |
| Listar "todas mis cuentas", saldos, informes | Una consulta | `UNION` de todas las tablas, o joins TPT |
| Migraciones | Una tabla por proveedor | Una tabla por tipo y por proveedor |
| Datos propios de un tipo (cupo, fecha de pago) | Columnas anulables o una tabla 1:1 | Natural |
| Reglas propias de un tipo | Un switch o estrategia según el tipo | Natural (polimorfismo) |
| Cambiar el tipo de una cuenta | Actualizar una columna (validado) | Mover la fila entre tablas conservando su id y sus notas |
| Hoy | Los tipos se diferencian en **una** regla: si el saldo puede ser negativo | Se duplicaría casi todo el código |

## 2. Decisión

**A.** `Account` sigue con una clase y una tabla. Las reglas que dependen del tipo están en un solo lugar, `AccountTypeRules` (junto a `AccountType`), y el modelo le pregunta:

| Tipo | Naturaleza | Regla del saldo |
|------|--------|--------------|
| `Debit` (ahorros/corriente), `Investment`, `Wallet` (efectivo, billetera digital; nuevo) | Activo | Nunca por debajo de `MinBalance` (0): saldo inicial, cada movimiento y un cambio de tipo |
| `Credit` (tarjeta de crédito), `Debt` (préstamo) | Pasivo | Puede ser negativo: el saldo negativo es lo que se debe |

La convención de signos es la misma para todos los tipos: una nota `Debit` (compra, cargo, retiro) resta y una nota `Credit` (pago, depósito) suma. Una tarjeta que empieza en 0 y registra una compra de 150 muestra −150. Se rechaza convertir un pasivo con deuda en un activo.

## 3. Consecuencias

- Un tipo nuevo es un valor del enum y, si hace falta, un caso en `AccountTypeRules`. Sin migración (la columna guarda el número).
- Cuando un tipo necesite datos propios o varias reglas distintas (cupo, intereses, fechas de corte), se evoluciona **dentro de A**: una estrategia por tipo (`IAccountRules` elegida según `AccountType`) y, para los datos, TPH de EF Core (misma tabla, discriminador = `Type`) o una tabla 1:1 por tipo (`CreditAccountDetail`). Las notas siguen apuntando a `Accounts`, así que los movimientos y los informes no cambian.
- Volver a considerar B solo si los tipos dejan de compartir movimientos y saldo, algo que no se espera.
