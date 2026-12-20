# ADR-0020: Condiciones del crédito en una tabla 1:1 y tabla de amortización calculada

> Traducción de la versión original en [inglés](../../adr/0020-loan-conditions-and-schedule.md).

**Estado:** Aceptado
**Fecha:** 2026-12-20
**Relacionado:** [ADR-0009](0009-account-types.md), [ADR-0016](0016-credit-card-data.md), [ADR-0017](0017-card-purchases-and-instalments.md), issue #14 (HU-0014)

## 1. Contexto

Una cuenta de tipo `Debt` solo tiene saldo. Para mostrar cuánto de cada cuota va a interés y cuánto a capital, la app necesita las condiciones del crédito: monto, fecha de desembolso, primera fecha de pago, día de pago, plazo, método, tasa, cómo cuenta los días el interés y cómo redondea el banco. El modelo debe admitir otros métodos más adelante (capital constante, cuota creciente, UVR) sin cambiar los créditos guardados, y todavía no hay ningún crédito registrado.

## 2. Decisión

| Tema | Decisión |
|------|----------|
| Almacenamiento | Tabla 1:1 `Loans`, cuya clave es el id de la cuenta, como `CreditCards` (ADR-0016). Todas las columnas son NOT NULL salvo índice y puntos |
| Opcional | Un préstamo sin condiciones sigue siendo válido. `GET` responde 204 y la tabla 409 |
| Endpoints | `GET`, `PUT` (crear o reemplazar), `DELETE` en `api/Account/{id}/loan`, y `GET api/Account/{id}/loan/schedule` |
| Tipo | Solo una cuenta `Debt` admite condiciones (409). Con condiciones guardadas, la cuenta no puede cambiar de tipo (409). Eliminar la cuenta las elimina |
| Tabla | Calculada, nunca guardada: `AmortizationSchedule` lee solo las condiciones. Cambiar una condición cambia toda la tabla |
| Método | Un enum guardado con el crédito. `AmortizationSchedule` elige el cálculo según el método; solo existe `FixedInstalment` (francés). Un método nuevo agrega un valor y un cálculo, y los créditos guardados conservan el suyo |
| Tasa | Se escribe como EA, MV o NMV (nuevo `RateType.NominalAnnual`, NMV = 12 × MV, también para las tarjetas) y se guarda como EA, como en el ADR-0016. Una NMV admite 4 decimales: lleva doce veces el error de la tasa mensual |
| Tasa variable | `RateIndex` (IBR, DTF, IPC, otro) y `Spread`, los dos o ninguno (restricción check). La tasa guardada es la vigente; sus cambios son de #32 |
| Cuota | `C = P · (1 + r₁) · (1 + i)^(n−1) · i / ((1 + i)^n − 1)`, con `i` la tasa mensual y `r₁` la tasa del primer periodo. Cuando el primer periodo es un mes, `r₁ = i` y es la fórmula de siempre |
| Días | 30/360 (30E/360; los periodos entre fechas de pago son meses completos), días reales × tasa mensual / 30, o días reales compuestos desde la EA sobre 365. La base da `r₁` y el interés de cada fila |
| Redondeo | De 0 a 2 decimales, elegido por crédito (la web propone 0 para COP). La cuota y cada interés se redondean alejándose de cero en la mitad. La última cuota paga el saldo que quede, así que nada se pierde: la diferencia se ve como `FinalAdjustment` |
| Primer periodo | De un día a 12 meses después del desembolso, y en el día de pago (o el último día de un mes más corto). Un periodo más largo puede dejar un abono a capital negativo en la primera fila: el interés se suma al saldo |

## 3. Consecuencias

- La tabla es lo que esperan las condiciones, no lo que pasó. Los pagos reales separados en capital, interés y cargos, los abonos extraordinarios, los seguros y un crédito ya en curso son partes posteriores de HU-0014.
- Con una base de días reales, la cuota sigue fija y la división cambia cada mes, así que la última cuota absorbe la diferencia.
- `RateDto` (tarjetas, compras, créditos) devuelve las tres formas de una tasa.
