# ADR-0015: Transfers Between Own Accounts

**Status:** Accepted
**Date:** 2026-12-17
**Related:** [ADR-0009](0009-account-types.md), [ADR-0010](0010-identifiers.md), issue #4 (HU-0004)

## 1. Context

Moving money between two accounts needed two notes written by hand, with nothing that kept them equal.

## 2. Decision

| Topic | Decision |
|-------|----------|
| What a transfer is | Its two notes: a debit in the origin and a credit in the destination. There is no transfer table, because it would only repeat the value, date and comment of the notes |
| Link | Both notes carry the same `TransferenciaId`, the id of the debit note. Persistence still assigns every id (ADR-0010). A unique index on `TransferenciaId` + `Tipo` allows one debit and one credit |
| Other account | Each note also stores `CuentaContraparteId`, so a list can say "Transferencia a Tarjeta Visa" without more queries. A note never changes its account, so the copy cannot go stale |
| Create | `POST api/Transferencia`. Both notes and both balances are stored in one unit of work |
| Correct and delete | With the note endpoints, from either side. Value, date and comment are shared; category and concept are of each note. The type cannot change: it is the direction of the transfer |
| Paying a debt | A transfer to a `Credito` or `Deuda` account. Nothing special: the credit note raises its negative balance |
| Balance rules | Those of each account. Correcting or deleting is also rejected when the destination, an asset, has already spent the money |
| Currency | Both accounts must have the same one, because both notes have the same value |

## 3. Consequences

- A transfer is created without category. It can be added afterwards by correcting one of the notes. Reports of expenses must leave out notes with `TransferenciaId`, or money moved between own accounts would count as spent.
- Changing the currency of an account that has transfers is still allowed, as with any other note: the amounts are not converted.
