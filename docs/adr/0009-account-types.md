# ADR-0009: Account Types as a Tag with Type Rules

**Status:** Accepted (credit card data: [ADR-0016](0016-credit-card-data.md))
**Date:** 2026-12-03

## 1. Context

`CuentaContable.Tipo` (`Debito`, `Credito`, `Deuda`, `Inversion`) was only a label: every type used the asset rule (balance ≥ 0), so a credit card could not record a purchase above its balance. Two designs were evaluated:

- **A. One class, a type tag, and rules that depend on the tag.** One table `CuentasContables`, one `NotasContables` table that references it.
- **B. One class (and table) per type**: `CuentaDebito`, `CuentaCredito`, `Billetera`…, each with its own rules.

| Criterion | A. Tag + rules | B. Class/table per type |
|-----------|----------------|--------------------------|
| Notes (movements) | One FK to one table | A polymorphic FK (one nullable FK per type, or one notes table per type) |
| Listing "all my accounts", balances, reports | One query | `UNION` of every table, or TPT joins |
| Migrations | One table per provider | One table per type per provider |
| Type-specific data (credit limit, due date) | Nullable columns, or a 1:1 extension table | Natural |
| Type-specific rules | A switch/strategy keyed by type | Natural (polymorphism) |
| Changing an account's type | Update a column (validated) | Move the row between tables, keeping its id and notes |
| Today | The types differ in **one** rule: whether the balance may be negative | Almost all code would be duplicated |

## 2. Decision

**A.** `CuentaContable` keeps one class and one table. The rules that depend on the type live in one place, `TipoCuentaReglas` (next to `TipoCuenta`), and the model asks it:

| Type | Nature | Balance rule |
|------|--------|--------------|
| `Debito` (savings/checking), `Inversion`, `Billetera` (cash, e-wallet; new) | Asset | Never below `SaldoMinimo` (0): opening balance, every movement, and a change of type |
| `Credito` (credit card), `Deuda` (loan) | Liability | May be negative: the negative balance is what is owed |

The sign convention stays the same for every type: a `Debito` note (purchase, charge, withdrawal) subtracts and a `Credito` note (payment, deposit) adds. A credit card that starts at 0 and records a 150 purchase shows −150. Changing a liability with debt into an asset type is rejected.

## 3. Consequences

- A new type is an enum value plus, if needed, a case in `TipoCuentaReglas`. No migration (the column stores the number).
- When a type needs its own data or several divergent rules (credit limit, interest, statement dates), evolve **within A**: a strategy per type (`IReglasDeCuenta` chosen by `TipoCuenta`) and, for the data, EF Core TPH (same table, discriminator = `Tipo`) or a 1:1 table per type (`CuentaCreditoDetalle`). Notes keep pointing to `CuentasContables`, so movements and reports do not change.
- Revisit B only if the types stop sharing movements and balance, which is not expected.
