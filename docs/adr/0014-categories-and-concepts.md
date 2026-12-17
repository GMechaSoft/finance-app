# ADR-0014: Categories and Concepts

**Status:** Accepted
**Date:** 2026-12-17
**Related:** [ADR-0008](0008-jwt-authentication.md), issue #3 (HU-0003)

## 1. Context

Users want to classify their notes to see what the money is spent on. The list is personal, and notes that already exist have no classification.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Two entities | `Categoria` belongs to a user and `Concepto` to a category. Two tables instead of one self-referencing table: there are exactly two levels |
| Owner | A concept has no user column; its owner is the one of its category, as an account takes it from its person |
| Note | `CategoriaId` and `ConceptoId` are optional. The category is stored even when there is a concept, so a note can have only a category. A concept without its category is rejected, and so is one of another category. A concept never moves to another category, so stored pairs stay consistent |
| Deactivate | An inactive category or concept cannot be chosen, but the notes that have it keep it, also when they are corrected for another reason. Only a new choice is checked |
| Delete | With notes: 409. A category without notes is deleted together with its concepts. The foreign keys are `Restrict` |
| Names | Unique in the user (category) or in the category (concept), ignoring case; 409 otherwise |
| Initial set | Registration stores Hogar, Servicios, Crédito, Tarjeta, Estudios and Deducciones, without concepts, in the same unit of work as the user. They are ordinary categories |
| Status change | `POST {id}/activar` and `POST {id}/desactivar`: the active flag is not part of `Actualizar`, as with `Usuario` |

## 3. Consequences

- Users registered before this change have no categories: the story asks for the set at registration only. They can create their own.
- With the Dapper provider the user is written at once, before its categories, so a failure in between leaves a user without them. The EF providers store everything or nothing.
- Name uniqueness ignoring case is checked by the service; the database index is case-sensitive on PostgreSQL. Two simultaneous requests could store "Viajes" and "viajes".
