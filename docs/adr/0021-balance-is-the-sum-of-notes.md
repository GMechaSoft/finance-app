# ADR-0021: The Balance Is the Sum of the Notes, Without an Opening Balance

**Status:** Accepted
**Date:** 2026-12-20
**Related:** [ADR-0009](0009-account-types.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0020](0020-loan-conditions-and-schedule.md), issue #27 (HU-0027)

**Supersedes:** the opening balance of the account (`Account.InitialBalance`) and the "current debt" field of HU-0027's first version.

## 1. Context

An account was created with an opening balance, stored in `Account.InitialBalance`, which never changed. `Balance` was the opening balance plus the notes. Manual tests showed that this figure is loose on every type:

- On a card it has no instalments, interest or date, so a statement cannot know when to bill it. `CardStatement` subtracted it from every previous balance.
- On a loan the amount owed already lives in the conditions (`Loan.Principal`, ADR-0020), which compute the instalments; the opening balance repeats it.
- On any account it could not be corrected after the account was created.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Balance | `Balance` is always the sum of `Note.SignedAmount` of the account. A new account starts at 0 |
| Creation | No type asks for an opening balance or current debt. The create constructor and `AccountInput` have no balance |
| Opening money or debt | The user registers it afterwards as a note, with the usual forms: a credit on an asset, purchases or a debit on a card, the disbursement on a loan. The app never creates such a note by itself |
| Recalculation | `RecalculateBalance` sets `Balance = Σ notes` |
| Statements | `CardStatement` no longer takes the account: the previous balance is billed instalments minus payments |
| Existing data | Migration `DropInitialBalance` drops the column without turning it into notes. Its `Down` adds the column back as `Balance − Σ notes`, which is exactly the value it had |
| Investments | No "invested amount" for now: it is a story of its own |

## 3. Consequences

- One source of truth: every peso of a balance has a note with a date that can be corrected or deleted.
- An account migrated from a database with an opening balance keeps its stored `Balance`, but "Recalcular saldo" leaves it at the sum of its notes until the user registers the missing note. The real data was not final, so it was accepted.
- A card debt from before the app is billed on the statement of the date of its note, with the instalments and interest that the user gives it.
- The API no longer receives `balance` on `POST api/Account` nor returns `initialBalance`. A client that still sends `balance` is ignored.
