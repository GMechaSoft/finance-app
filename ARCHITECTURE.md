# Architecture Documentation: finance-dotnet-webapi

## 1. General Architecture Overview

This document describes the architecture of the `finance-dotnet-webapi` project, a personal finance API built with .NET and C#. The architecture is based on **Clean Architecture** and **Hexagonal Architecture** principles, with the goal of creating a decoupled, maintainable, scalable, and easy-to-test system.

### Design Principles

*   **Framework Independence**: The core of the application (business logic) is independent of UI frameworks, databases, etc.
*   **Testability**: All layers, especially the domain and application, can be tested in isolation.
*   **Separation of Concerns**: Each layer has a clear and unique responsibility.
*   **Dependency Rule**: Dependencies flow inward. External layers depend on internal layers, but not vice versa.

## 2. Project Structure and Layers

The project is organized into the following layers, each with a specific purpose:

### `Gbso.Finanzas.Domain`

*   **Purpose**: It is the heart of the application. Contains fundamental business logic and rules.
*   **Responsibilities**:
    *   Define business **entities** (`CuentaContable`, `Usuario`, `Persona`, `Nota`).
    *   Contain critical **business rules** and validations using `ValidationSet` and `ValidateAndThrow()`.
    *   Define **ports** (interfaces) for external services (`IRepository<T>`).
*   **Dependencies**: Does not depend on any other layer of the project.
*   **Key Entities**:
    *   `CuentaContable`: Represents financial accounts (debit, credit, debt, investment)
    *   `Usuario`: Application users with authentication
    *   `Persona`: Legal persons managing finances
    *   `Nota`: Transaction notes (debit/credit entries)

### `Gbso.Finanzas.Application`

*   **Purpose**: Orchestrate application use cases.
*   **Responsibilities**:
    *   Implement command handlers (`*Handler`) and query handlers.
    *   Contain application logic that does not belong to the domain.
    *   Use domain ports to interact with external layers.
    *   Implement the **Mediator/CQS** pattern through command and query handlers.
    *   Validate DTOs using `AbstractValidator<T>` with predefined rule sets.
*   **Dependencies**: Depends on `Gbso.Finanzas.Domain`.

### `Gbso.Finanzas.Api`

*   **Purpose**: Expose application functionality to the outside world through a REST API.
*   **Responsibilities**:
    *   Define **controllers** (`*Controller`) and API endpoints.
    *   Handle HTTP requests and responses.
    *   Perform **DTO (Data Transfer Object)** validation.
    *   Invoke use cases in the application layer via mediator pattern.
*   **Dependencies**: Depends on `Gbso.Finanzas.Application` and `Gbso.Finanzas.Domain`.

### `Gbso.Finanzas.Data.*` and `Gbso.Finanzas.Infrastructure`

*   **Purpose**: Contain concrete implementations of external services.
*   **Responsibilities**:
    *   Implement **adapters** for ports defined in the domain.
    *   Implement the **Repository** pattern for data access (using Entity Framework Core and/or Dapper).
    *   Interact with databases, third-party services, file systems, etc.
    *   Provide lazy-loading helpers for DI resolution.
*   **Dependencies**: Depend on `Gbso.Finanzas.Domain`.

## 3. Key Architectural Patterns

*   **Dependency Injection (DI)**: The native DI container of ASP.NET Core is used to register and resolve dependencies between layers, promoting low coupling. Components are auto-registered via attributes (`[Service]`, `[Repository]`, `[AplicacionHandler]`, `[MapperProfile]`) in `ExtractorEnsamblados.cs`. Configuration is done in the `Api` layer's `Program.cs`.

*   **Repository Pattern**: Abstract the data access layer, allowing the domain to be technology-agnostic regarding persistence. Multiple repository implementations exist:
    *   `Clean.Sdk` provides a base implementation
    *   `CuentaContableRepository`, `NotaRepository`, `PersonaRepository` in EF Core layer
    *   `UserRepository`, `CuentaContableRepository` in Dapper layer
    *   In-memory repository provider for testing

*   **Mediator and CQS (Command Query Separation)**: The application layer uses command handlers (`*CommandHandler`) for write operations and separate logic for read operations, improving clarity and focus for each use case.

*   **AutoMapper**: Profile-based mapping (`*MProfile`) for DTO-Entity conversions.

*   **FluentValidation**: Predefined validator rule sets (`*Valrul`) include `PARA_CREAR`, `PARA_MODIFICAR`, `PARA_ELIMINAR`, `ID`.

## 4. Request Flow

An example of a request flow to register a new account would be:

1.  **`Api`**: The `CuentaController` receives an HTTP POST request with the `CuentaDto` data.
2.  **`Api`**: The controller maps the DTO to a `RegistrarCuentaContableCommand` and sends it through the mediator.
3.  **`Application`**: The `RegistrarCuentaContableHandler` receives the command.
4.  **`Application`**: The handler validates the command using FluentValidation and utilizes the `ICuentaContableRepository` to check if the account already exists.
5.  **`Domain`**: A new `CuentaContable` entity is created and **business rules** and validations are executed in the constructor.
6.  **`Application`**: The handler uses the repository to save the new account to the database.
7.  **`Data`**: The repository implementation (EF Core or Dapper based on configuration) translates the entity to database format and persists it.
8.  **`Api`**: The controller receives the handler's response and returns an HTTP 201 (Created) response.

## 5. Domain Entities

The following entities represent the core business model:

### Entity Relationships

*   **`Persona`** (1) ---- (*) **`CuentaContable`**: A person owns multiple accounts
*   **`CuentaContable`** (1) ---- (*) **`Nota`**: An account contains multiple notes (transactions)
*   **`Nota`** (1) ---- (1) **`TipoNota`**: A note is classified as debit or credit
*   **`CuentaContable`** (1) ---- (1) **`TipoCuenta`**: An account is typed (debit, credit, debt, investment)
*   **`CuentaContable`** (1) ---- (1) **`Moneda`**: An account uses a currency (USD, COP)
*   **`Usuario`** (0..1) ---- (1) **`Persona`**: An optional user reference for a person

### Enum Types

*   **`TipoCuenta`**: Debito (1), Credito (2), Deuda (3), Inversion (4)
*   **`TipoNota`**: Debito (1), Credito (2)
*   **`Moneda`**: USD (US Dollar), COP (Colombian Peso)

### Notes

*   The `Persona` and `Usuario` classes inherit from `DomainEntity<Guid>` or `DomainEntity<int>` provided by `Clean.Sdk`, which adds the primary identifier and domain entity behavior.
*   `CuentaContableEntity` (in `Gbso.Finanzas.Data.EfCore/Entidades/CuentaContableEntity.cs`) extends the `CuentaContable` model to add auditing capabilities without affecting the pure domain logic.
