# ADR-0018: Card Statements Computed from the Notes

**Status:** Accepted
**Date:** 2026-12-17
**Related:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0017](0017-card-purchases-and-instalments.md), issue #7 (HU-0007)

## 1. Context

A statement lists what a card bills on a date and how much is left to pay. Storing it needs a process that runs when each statement closes, and that has to be corrected every time an earlier purchase changes.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Storage | None. `CardStatement` is computed from the card and its notes. The next statement has the next instalment of each purchase because the date says so, not because something ran |
| Which one | `GET api/Account/{id}/statement?date=`: the one that bills that date; without it, the last one closed. The answer has the dates of the previous and the next one |
| Total of the month | Instalments plus the interest of that statement: the registered one when there is one, the computed one otherwise |
| Earlier balance | Opening debt plus earlier statements minus the payments up to the closing day. Negative when the payments were ahead. It is shown apart from the total of the month, and it counts in what is left to pay |
| Payments | Any credit of the card: the transfer of ADR-0015, a deposit or a refund. They cover the oldest debt first, so a late payment settles the old statement |
| Paying | `POST api/Transfer` to the card. No endpoint of its own |
| State | Open until the end of its day; then paid, pending, or overdue when the payment date has passed |
| Interest and balance | The balance of the card only moves through notes, so the interest needs one. `POST api/Account/{id}/statement/interest` stores it as a debit marked with its statement (`InterestClosingDate`). It can be repeated: the note takes the current interest. A unique index allows one per statement |
| Bank's interest | The app's interest is an estimate. Correcting the value of the registered note to what the bank charged makes the statement, what is left to pay and what a payment covers use that value, in that statement and in the later ones |

## 3. Consequences

- If the interest is not registered, the balance of the card is better than the real one by that amount. The web says so in the statement. It is an explicit action because reading must not write, and there is no scheduler.
- With the interest registered, what is left to pay plus the instalments not billed yet equals the debt of the card.
- A registered interest does not follow later corrections of purchases: it is charged as stored until it is registered again. The web shows both values when they differ.
- The interest of each purchase stays computed, so the rows of a statement may not add up to the interest it charges.
- Correcting an old purchase, or changing the statement day, changes past statements. They are not a copy of what the bank sent.
- There is no interest for late payment, and no minimum payment.
- The budget (HU-0008) can take `pending` and `paymentDueDate` from the statement.
