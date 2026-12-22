# ADR-0023: Early Payments of Principal Are Marked Credit Notes

**Status:** Accepted
**Date:** 2026-12-22
**Related:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), [ADR-0018](0018-card-statements.md), [ADR-0020](0020-loan-conditions-and-schedule.md), [ADR-0021](0021-balance-is-the-sum-of-notes.md), issue #55 (HU-0055), #14, #28

## 1. Context

Card instalments and loan schedules are computed from the purchase note or the loan conditions, never stored (ADR-0017, ADR-0020). A payment only lowers the balance: it covers the oldest debt first and never changes the plan. Banks also let the user pay principal early, choosing whether to end sooner or to pay less each month. The app had no way to say so, and after such a payment its instalments no longer matched the bank's.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Where it lives | On the credit note itself: `Prepayment(Effect, PurchaseId)`, columns `PrepaymentEffect` and `PrepaidNoteId`. No table: the note already has the date, the value and, when the money comes from another account, the transfer (ADR-0015) |
| Target | On a card it names the purchase (a foreign key to its note, `Restrict`). On a loan there is none. Other account types take no early payments (409) |
| Effect | `ReduceTerm` keeps the instalment and ends sooner; `ReduceInstalment` keeps the number and lowers each one |
| Computation | `CardPurchase` and `AmortizationSchedule` read the early payments among the notes of the account. The principal paid stops earning interest on the day it is paid: the next instalment charges the interest of the remaining principal for the whole period, plus that of the paid principal for the days until the payment |
| Statements | An early payment is not an ordinary payment: it does not cover what statements billed. Whatever finds no principal left (the card dates changed afterwards) counts as one, so money is never lost |
| Limits | Not before the purchase or disbursement; not more than the principal neither billed before that date nor already paid early. Checked in `NoteService`, so correcting a note is checked too. A purchase with early payments cannot be deleted nor shrunk below them (409) |
| Preview | `GET api/Account/{id}/prepayment/preview` computes what is left without the payment and with each effect, storing nothing. `POST api/Account/{id}/prepayment` stores it |

## 3. Consequences

- Deleting the early payment restores the plan: nothing was overwritten.
- Rescheduling without paying (#28) is not covered; it needs a stored change of the plan.
- A bank may round or count days differently; reconciliation with its statement is #33.
