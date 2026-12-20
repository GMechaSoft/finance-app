# ADR-0020: Loan Conditions in a 1:1 Table and a Computed Amortization Schedule

**Status:** Accepted
**Date:** 2026-12-20
**Related:** [ADR-0009](0009-account-types.md), [ADR-0016](0016-credit-card-data.md), [ADR-0017](0017-card-purchases-and-instalments.md), issue #14 (HU-0014)

## 1. Context

An account of type `Debt` only has a balance. To show how much of each instalment goes to interest and how much to principal, the app needs the conditions of the loan: amount, disbursement date, first due date, payment day, term, method, rate, how the interest counts days and how the bank rounds. The model must take other methods later (constant principal, growing instalment, UVR) without changing stored loans, and no loan is registered yet.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Storage | 1:1 table `Loans`, whose key is the id of the account, as `CreditCards` (ADR-0016). Every column is NOT NULL except index and spread |
| Optional | A loan without conditions is still valid. `GET` answers 204 and the schedule 409 |
| Endpoints | `GET`, `PUT` (create or replace), `DELETE` on `api/Account/{id}/loan`, and `GET api/Account/{id}/loan/schedule` |
| Type | Only a `Debt` account takes conditions (409). With conditions stored, the account cannot change its type (409). Deleting the account deletes them |
| Schedule | Computed, never stored: `AmortizationSchedule` reads the conditions alone. Changing a condition changes the whole schedule |
| Method | An enum stored with the loan. `AmortizationSchedule` picks the calculation by method; only `FixedInstalment` (French) exists. A new method adds a value and a calculation, and stored loans keep theirs |
| Rate | Typed as EA, MV or NMV (new `RateType.NominalAnnual`, NMV = 12 × MV, also for cards) and stored as EA, as in ADR-0016. An NMV takes 4 decimals: it carries twelve times the error of the monthly rate |
| Variable rate | `RateIndex` (IBR, DTF, IPC, other) and `Spread`, both or none (check constraint). The rate stored is the one in force; its changes belong to #32 |
| Instalment | `C = P · (1 + r₁) · (1 + i)^(n−1) · i / ((1 + i)^n − 1)`, with `i` the monthly rate and `r₁` the rate of the first period. When the first period is a month, `r₁ = i` and it is the usual formula |
| Days | 30/360 (30E/360; the periods between due dates are whole months), actual days × monthly rate / 30, or actual days compounded from the EA over 365. The basis gives `r₁` and the interest of every row |
| Rounding | 0 to 2 decimals, chosen per loan (the web proposes 0 for COP). The instalment and each interest are rounded half away from zero. The last instalment pays whatever balance is left, so nothing is lost: the difference shows as `FinalAdjustment` |
| First period | From one day to 12 months after the disbursement, and on the payment day (or the last day of a shorter month). A longer period can leave a negative principal in the first row: the interest is added to the balance |

## 3. Consequences

- The schedule is what the conditions expect, not what happened. Real payments split into principal, interest and charges, extra payments, insurance and a loan already in progress are later parts of HU-0014.
- With a basis of actual days, the instalment stays fixed and the split changes by month, so the last instalment absorbs the difference.
- `RateDto` (cards, purchases, loans) returns the three forms of a rate.
