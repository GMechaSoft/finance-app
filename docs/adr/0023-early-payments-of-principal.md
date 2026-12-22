# ADR-0023: Early Payments of Principal

**Status:** Accepted
**Date:** 2026-12-22
**Related:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0020](0020-loan-conditions-and-schedule.md), [ADR-0021](0021-balance-is-the-sum-of-notes.md), issue #55 (HU-0055), #14, #28

## 1. Context

Card instalments and loan schedules are computed from the purchase note or the loan conditions, never stored (ADR-0017, ADR-0020). A payment only lowered the balance, and what a card payment exceeded stayed in favour (ADR-0018). Banks do something else with it: they pay principal, and the plan changes. After such a payment the app's instalments no longer matched the bank's.

Cards and loans differ (as applied in Colombia): on a card the order is fixed and nothing is chosen; on a loan the user chooses whether to end sooner or to pay less each month.

## 2. Decision

### Cards

| Topic | Decision |
|-------|----------|
| What is stored | Nothing new. Every credit of the card is a payment |
| Order | A payment covers what statements have billed and is not paid. The rest pays principal of the purchases dated up to that day, the oldest first. What exceeds all principal stays in favour |
| Effect | Always fewer instalments: each purchase keeps its instalment value |
| Computation | `CardLedger` takes purchases and payments statement by statement, because what a payment covers depends on what was billed until then. `CardPurchase` holds the instalments that result. This replaces the "balance in favour" rule of ADR-0018 |

### Loans

| Topic | Decision |
|-------|----------|
| What is stored | `PrepaymentEffect` on the credit note (`ReduceTerm` \| `ReduceInstalment`). A credit without it is an ordinary payment and does not change the schedule. No table: the note already has date, value and, when the money comes from another account, the transfer (ADR-0015) |
| Computation | `AmortizationSchedule` reads those notes |
| Limits | Not before the disbursement; not more than the principal owed on that date. Checked in `NoteService`, so correcting a note is checked too |
| API | `GET api/Account/{id}/loan/prepayment/preview` shows what is left without the payment and with each effect, storing nothing. `POST api/Account/{id}/loan/prepayment` stores it |

### Both

The principal paid stops earning interest on the day it is paid: the next instalment charges the interest of the remaining principal for the whole period, plus that of the paid principal for the days until the payment. Billed instalments do not change.

## 3. Consequences

- Deleting a payment restores the plan: nothing was overwritten.
- Card statements now depend on the whole history of payments. A card whose old payments or purchases are missing or wrong will show principal paid where the bank does not.
- A refund registered as a credit of the card is treated as a payment: it does not reverse a given purchase.
- Some banks may apply the excess in another order (for example by rate); that would need a setting per card.
- Rescheduling without paying (#28) is not covered; it needs a stored change of the plan.
