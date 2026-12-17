# ADR-0019: English Code, Spanish Texts and Bilingual Documentation

**Status:** Accepted
**Date:** 2026-12-17
**Related:** [ADR-0007](0007-postgresql-provider.md), [ADR-0010](0010-identifiers.md)

## 1. Context

The domain, the API contract and the database were in Spanish, and the infrastructure and the comments in English. Names such as `CuentaContableMapProfile` or `ObtenerDelUsuarioAsync` mixed both. The users of the application speak Spanish.

## 2. Decision

| Topic | Decision |
|-------|----------|
| Code | Everything in English: identifiers, files, comments, tests, CSS classes, selectors |
| Contract | Routes, parameters and JSON fields too (`POST api/Cuenta` → `POST api/Account`, `Mensaje` → `Message`). It breaks the old contract, without a compatibility layer: its only clients are the web and the mobile app of this repository, and they change with it |
| Database | Tables, columns, keys and indexes too. The migration `RenameToEnglish` only renames, so the data is kept, and it can be reverted. It is written by hand: EF Core generated a drop and create of the tables |
| Earlier migrations | Not touched: their names are stored in the history of each database |
| Enums | Only their names change. They travel and are stored as numbers |
| What the user reads | In Spanish: texts, titles and URLs of the web, messages of the API, seeded names. The mobile app keeps its texts, which are in English |
| Field names in messages | From `FieldLabels.resx`, not from `nameof`, which would now show the English identifier |
| Documentation | The original is in English. Each document has its Spanish translation in `docs/es/`, with the same path and file name, and both change in the same commit. `CLAUDE.md` and the outdated `ARCHITECTURE.md` have no translation |
| Work log | Old entries keep the names that the code had on their date. The table below relates them to the current ones |

## 3. Vocabulary

| Spanish (until 2026-12-17) | English | Note |
|----------------------------|---------|------|
| `Usuario`, `NombreUsuario`, `Contrasenia` | `User`, `UserName`, `Password` | |
| `Persona` (titular) | `Person` (holder) | `PrimerApellido` → `FirstSurname` |
| `CuentaContable`, `Cuenta` | `Account` | |
| `Saldo`, `SaldoInicial`, `FechaCorte` | `Balance`, `InitialBalance`, `CutoffDate` | |
| `Observacion` | `Remarks` | |
| `NotaContable`, `Nota` (movimiento) | `Note` (movement) | `Valor` → `Amount` |
| `Debito`, `Credito`, `Deuda`, `Inversion`, `Billetera` | `Debit`, `Credit`, `Debt`, `Investment`, `Wallet` | |
| `Moneda` | `Currency` | |
| `EntidadFinanciera` | `FinancialInstitution` | Not "entity", which here is a persistence class |
| `Categoria`, `Concepto` | `Category`, `Concept` | |
| `Transferencia`, `CuentaContraparteId` | `Transfer`, `CounterpartAccountId` | |
| `TarjetaCredito`, `Cupo`, `CupoDisponible` | `CreditCard`, `CreditLimit`, `AvailableCredit` | |
| `DiaCorte`, `DiaLimitePago` | `ClosingDay`, `PaymentDueDay` | |
| `TasaInteres` (`EfectivaAnual`, `MensualVencida`) | `InterestRate` (`EffectiveAnnual`, `Monthly`) | |
| `CompraTarjeta`, `PlanDeCuotas`, `Cuota` | `CardPurchase`, `InstalmentPlan`, `Instalment` | `Radicado` → `FilingNumber`, `Avance` → `Advance` |
| `ExtractoTarjeta`, `Corte`, `InteresesDelCorte` | `CardStatement`, `ClosingDate`, `InterestClosingDate` | |
| `Datos<Model>` | `<Model>Input` | |
| `PARA_CREAR`, `PARA_MODIFICAR`, `SOLO_ID` | `FOR_CREATE`, `FOR_UPDATE`, `ID_ONLY` | |
| `Registrar…`, `Actualizar`, `Obtener…`, `Listar…`, `Eliminar…` | `Create…`, `Update`, `Get…`, `List…`, `Delete…` | `RegistrarUsuario` → `RegisterUser` |

## 4. Consequences

- The API, the web and the mobile app must be deployed together, and the database is migrated when the API starts.
- Hand-written SQL and any external query must use the new names.
- Work that started before the change and touches the code has to be ported to the new names.
- A document is written twice. The Spanish version is for personal use: if it falls behind, the English one is right.
