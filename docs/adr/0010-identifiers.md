# ADR-0010: Identifiers

**Status:** Accepted
**Date:** 2026-12-03

## 1. Context

Reports will combine records of several tables and, eventually, several databases (PostgreSQL now; SQL Server and Dapper remain possible). Ids must never collide, must index well, and must not be shown to users. Options: database auto-increment integers, random UUIDs (v4), time-ordered UUIDs (v7 or SQL Server's sequential GUID).

## 2. Decision

- Every id is a `Guid`, assigned by the **backend when the record is stored**, never by the domain or the client (the create constructors leave `Id` empty; `SaveAsync` returns the rehydrated model).
- EF Core generates them with its value generator for `Guid` keys: on PostgreSQL, Npgsql 9 generates **UUIDv7** (time-ordered, e.g. `01a23f46-5674-7585-…`); on SQL Server, EF's `SequentialGuidValueGenerator` produces GUIDs ordered for SQL Server's comparison. Both insert at the end of the primary-key index, so they index like an auto-increment without its drawbacks.
- No database auto-increment: an integer is only unique within one table and one database, leaks volume, and would collide when data from several sources is merged into a report.
- Ids travel in the API (the client needs them to address records), but the UI shows accounts by name and never displays ids.

## 3. Consequences

- Ids are 16 bytes instead of 4–8. Acceptable for a personal-finance volume.
- `Finance.Data.Dapper.MSSQL` still uses `Guid.NewGuid()` (random). If Dapper becomes a real option, it should generate sequential ids too (with .NET 9+, `Guid.CreateVersion7()`).
- Lists that need a stable order by insertion can use the id as a tie-breaker (notes: date desc, then id desc).
