# ADR-0022: Scheduled Movements in Their Own Table

**Status:** Accepted
**Date:** 2026-12-21
**Related:** [ADR-0014](0014-categories-and-concepts.md), [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0021](0021-balance-is-the-sum-of-notes.md), issue #8 (HU-0008), #9, #12

## 1. Context

The user plans each month in a spreadsheet: the income and expenses they expect, an amount that may be an estimate, and later the amount actually paid. The app only knows movements that already happened, so it cannot say what is left to pay or to receive (HU-0008). The decisions of 2026-12-21 (work log) fix the scope:

- A movement is either **scheduled** or **done**. A scheduled one moves no balance.
- **Estimated** is a separate flag on the amount, not a state.
- Card and loan payments can be scheduled as **transfers**.
- There is no payroll object, no bridge account and no "mix" payment method.

Until a payment is made, the user may not know where the money comes from or where it goes: a card payment may be paid from cash or from a savings account, and that is decided on the day. A scheduled movement is a plan, not a movement of an account.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Where it lives | Its own model and table, `ScheduledMovement`, owned by the user (`UserId`). `Note` does not change: notes are only what already happened. There is no state field to send: the action picks it. "Create movement" (`POST api/Note`, `api/Transfer`, `api/Purchase`) stores a done movement, as today, and "Create scheduled movement" (`POST api/ScheduledMovement`) stores a plan. The current movement forms and endpoints do not change |
| What it has | `Kind` (`Income` \| `Expense` \| `Transfer`), `Date`, `Amount`, `IsEstimate`, `IsPreviousMonth`, `CategoryId`, `ConceptId`, `Comment`, `AccountId` (where it is paid from or received into) and `DestinationAccountId` (only for `Transfer`). Both accounts are optional while it is scheduled, and both can change with `Update` |
| Flags | `IsEstimate` (the amount is not known yet) and `IsPreviousMonth` (it belongs to the previous period). Plain `bool`, editable, no effect on any calculation. #12 reads them |
| Balance | Unchanged: ADR-0021 still holds, the balance is the sum of the notes. A scheduled movement is not a note, so it stays out of the balance, "Recalcular saldo", statements (ADR-0018) and instalments (ADR-0017) without any filter |
| Mark as done | `POST api/ScheduledMovement/{id}/done` with the real amount, the date it happened and the accounts (the destination only for a transfer). The web pre-fills them from the plan. It copies the movement to its final place: one note (`Income` → credit, `Expense` → debit) or one transfer (ADR-0015), with the category, concept and comment of the plan, through `NoteService`, in one unit of work. From then on the balance rules of the account apply |
| After done | The plan is **not deleted**: it is marked done (`DoneDate`, the day it was marked) and keeps `NoteId`, the note it produced (for a transfer, the debit note, which is its `TransferId`). It keeps its planned amount, date, accounts, `IsEstimate` and `IsPreviousMonth`, so the month summary (#12) compares scheduled against done through `NoteId`. A done plan cannot be edited or marked again (409); the note is corrected or deleted with the note endpoints |
| Deleting its note | Deleting the note of a done plan (or either note of its transfer) **reopens the plan**: `NoteService` clears its `NoteId` and `DoneDate` in the same unit of work, and the plan is pending again with its planned values. The payment did not happen |
| Link | Only the plan knows the note (`ScheduledMovement.NoteId`). `Note` has no field about plans: a movement does not know whether it was scheduled or estimated |
| One month or several | A scheduled movement is always one occurrence, of one month. Something that repeats (rent every month) is a recurring movement of #9, which generates one scheduled movement per month (#9, CA-02). Each one is marked done on its own, in its month, with its account and its own amount; the recurring movement stays |
| Scheduled transfer | `Kind = Transfer`. Origin and destination are decided, and can change, until it is done. Same currency is checked when it is done |
| Card statement payment | `POST api/Account/{id}/statement/payment?date=` creates a scheduled transfer to the card for the `Pending` of the statement, dated on its `PaymentDueDate`, with no origin. Nothing links it to the statement afterwards |
| Card expense | A scheduled expense done on a card becomes a one-instalment purchase; its plan can be added afterwards with `PUT api/Purchase` |
| Validation | Create and update follow the models' rules: amount > 0 with 2 decimals, date required, comment length, category/concept of the user (an inactive one only rejected as a new choice, ADR-0014). Accounts must be the user's when given; a transfer cannot have the same account on both sides. Marking as done requires the accounts |
| Foreign keys | `CategoryId`, `ConceptId`: `Restrict`, so a category or concept with plans is deactivated, not deleted (409), as with notes. `AccountId`, `DestinationAccountId`: `NO ACTION`. A plan does not depend on an account: `AccountService` clears the account from the pending plans in the same unit of work before deleting it. It is done in code, not with `SET NULL`, because SQL Server rejects two cascade paths from one table to another ("multiple cascade paths"). `NoteId`: `SET NULL`, as a safety net for the rule above |
| Endpoints | `api/ScheduledMovement`: GET list (`?month=2026-12`, `?accountId=`, `?done=`), GET `{id}`, POST (201), PUT `{id}`, DELETE `{id}` (204), `POST {id}/done` |
| Where it is created | From two places, both storing a `ScheduledMovement` through the same endpoint: inside an account (its page offers "Programar movimiento" next to the current "Nuevo movimiento", with that account pre-filled as `AccountId`, or as `DestinationAccountId` for a transfer into it), and from the scheduled movements page with its own form, where every account is optional |
| Lists | Ordered by date, then id. The account's movement list in the web shows that account's plans apart from its notes (CA-08), and a month view shows every plan of the month |
| Persistence | Migration `ScheduledMovements`: a new table only. Existing notes and balances do not change |

## 3. Consequences

- Notes stay "what happened" and ADR-0021 needs no change: no reader of notes (balance, recalculation, statements, instalments, reports, the MCP server of #39) has to filter plans out.
- A plan can be made before its accounts are known, and its accounts can change until it is paid.
- The scheduled movements table holds the plan of every month, pending and done; what happened lives in the notes. The month summary (#12) reads both.
- Category, concept and comment are copied to the note when the plan is done; after that each one is edited on its own, and the note is the truth for what happened.
- Deleting a note has to look for a plan that points to it. The note still has no field about plans: the lookup goes from the plan side (`NoteId`).
- Recurring movements (#9) generate the monthly scheduled movements; how a recurring movement is defined and when it generates them is decided in #9.
- A plan with no account is not shown in any account list, only in the month view.
