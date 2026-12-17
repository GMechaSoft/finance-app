# ADR-0013: Catalog of Financial Institutions

**Status:** Accepted
**Date:** 2026-12-17
**Related:** [ADR-0010](0010-identifiers.md), issue #11 (HU-0011)

## 1. Context

`Account.FinancialInstitutionId` was a required but free `Guid`: nothing checked it and the mobile app sent a fixed placeholder. The user must choose the bank, wallet or cash from a list and see its name.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Scope | One catalog shared by every user, read-only. Users do not create institutions: "Otra entidad" covers what is missing |
| Data | Seeded by the EF model (`FinancialInstitutionsCatalog`, `HasData`), so each provider's migrations carry it. A change to the list is a new migration. InMemory has no migrations: startup calls `EnsureCreated` to store the seed |
| Ids | Fixed in the seed, an exception to ADR-0010: reference data must have the same id in every database |
| Old accounts | "Otra entidad" keeps the placeholder id of the mobile app (`…0001`). The migration points any other unknown id to it and then adds the foreign key (`Restrict`) |
| Model | `FinancialInstitution` only has the rehydrate constructor: the application never creates or edits one. Its repository port is read-only and does not extend `IRepository<T>` |
| Validation | Creating an account, or changing its institution, with an id that is not in the catalog answers 404, like a missing person |
| Name | The account keeps returning only `financialInstitutionId`. Clients already load the catalog for the form, so they resolve the name from it; a second copy of the name in `AccountDto` would add a join or a lookup to every account response |

## 3. Consequences

- `GET api/FinancialInstitution` returns `{ id, name, type }`, ordered by type (bank, digital wallet, cash, other) and name. It needs a session like the rest.
- The list is for Colombia, where the app is used. Another country means more rows, and probably a country column.
- If users ask for their own institutions, add an optional owner to the table instead of a second catalog.
