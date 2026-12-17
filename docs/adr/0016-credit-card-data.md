# ADR-0016: Credit Card Data in a 1:1 Table

**Status:** Accepted
**Date:** 2026-12-17
**Related:** [ADR-0009](0009-account-types.md), issue #5 (HU-0005)

## 1. Context

A credit card needs data that no other account has: statement day, payment day, credit limit and two rates. ADR-0009 foresaw this moment and left two options for the data: TPH (nullable columns in `CuentasContables`) or a 1:1 table per type.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Storage | 1:1 table `TarjetasCredito`, whose key is the id of the account. Every column is NOT NULL, which TPH cannot offer. `CuentaContable`, its notes and its queries do not change |
| Model | `TarjetaCredito`, separate from `CuentaContable`. The account keeps the balance; the card computes dates and the available limit |
| Optional | The cards that already existed have no data and are still valid. `GET` answers 204 for them |
| Endpoints | `GET`, `PUT` (create or replace) and `DELETE` on `api/Cuenta/{id}/tarjeta` |
| Type | Only a `Credito` account accepts the data (409). With data stored, the account cannot change its type until the data is removed (409). Deleting the account deletes its card data |
| Rates | The client sends a value and how it is expressed (EA or MV). One value is stored, the effective annual rate, and the monthly one is derived: `1 + EA = (1 + MV)^12`. Storing both could make them disagree |
| Precision of a rate | 6 decimals of the percentage, so a monthly rate typed with up to 4 decimals comes back unchanged |
| Range of a rate | 0 to 100 % EA (5.946309 % MV). Above any legal rate, and it catches an annual rate sent as monthly |
| Days | 1 to 31. In a shorter month, 31 means its last day |
| Payment date | The first payment day after the statement closes, in the same month or the next one |
| Available limit | Limit minus what is owed (the negative balance). It can be negative (overdrawn). A balance in favour does not raise it |

## 3. Consequences

- `CuentaContable.FechaCorte` stays: every account has it and it is required. For a card with data, `DiaCorte` is the one that counts, and the web shows the next statement date instead.
- No strategy per type was needed: `TipoCuentaReglas` still has one rule.
- Another type with its own data (a loan, issue #14) follows the same pattern: its own 1:1 table.
