# ADR-0017: Card Purchases as Debit Notes with an Instalment Plan

**Status:** Accepted
**Date:** 2026-12-17
**Related:** [ADR-0015](0015-transfers-between-accounts.md), [ADR-0016](0016-credit-card-data.md), issue #6 (HU-0006)

## 1. Context

A card purchase has a date, a description and a value, which a debit note already stores, plus instalments, a rate, whether it is a cash advance and a filing number. The note also moves the balance of the card, which is what the available limit depends on.

## 2. Decision

| Topic | Decision |
|-------|----------|
| What a purchase is | A debit note of the card with an `InstalmentPlan`. The note holds value, date, description (its comment), category and concept. A separate table would repeat them, or would have to be kept in step |
| Storage | Four nullable columns in `Notes`, with a check constraint: the whole plan or none of it. Same choice as the link of a transfer (ADR-0015). With the plan inside the note, creating, correcting and deleting a purchase are one write |
| Balance | The whole value is charged on the date of the purchase, so it takes up the limit at once, as a bank does |
| Debits without plan | A fee, or a movement registered before this story, counts as one instalment without interest. `PUT api/Purchase/{id}` gives it a plan |
| Instalments | Computed, never stored: `CardPurchase` combines the note with the statement dates of the card. Nothing has to run when a statement closes |
| Rate | The client sends it as annual or monthly (`rate: { value, type }`, as in the card data). The monthly one is computed and stored, and both come back. It is copied from the card (purchases or advances) when the client sends none. A later change of the card does not change past purchases |
| Interest | None with one instalment, unless it is an advance. First instalment: value × rate × days to the statement / 30. The others: pending balance × rate |
| Rounding | Instalments are rounded down to cents and the last one takes the rest, so they always add up to the value |
| Statement day | What is bought on the statement day is billed that day. A statement closes when its day ends |
| Endpoints | `GET api/Account/{id}/purchases`, `POST api/Purchase`, `PUT api/Purchase/{id}`. Delete with `DELETE api/Note/{id}` |
| Through the note endpoints | A purchase keeps its plan when its note is corrected. It cannot become a credit or lose its description |

## 3. Consequences

- Purchases need the card data (409 without it): the statement day places the instalments.
- Changing the statement day of the card moves the dates of every instalment, also the past ones, and the interest of the first.
- The interest is not in the balance of the card: it belongs to the statement (HU-0007).
