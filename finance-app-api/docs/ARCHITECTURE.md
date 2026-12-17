# Architecture Documentation: finance-dotnet-webapi

> This document predates the refactor. `CLAUDE.md` at the repository root describes the current architecture; where they disagree, that file is right.

## 1. General Architecture Overview

This document describes the architecture of the `finance-dotnet-webapi` project, a personal finance API built with .NET 8. The architecture is based on **Clean Architecture** and **Hexagonal Architecture** principles, with the goal of creating a decoupled, maintainable, scalable, and easy-to-test system.

### Design Principles

*   **Framework Independence**: The core of the application (business logic) is independent of UI frameworks, databases, etc.
*   **Testability**: All layers, especially the domain and application, can be tested in isolation.
*   **Separation of Concerns**: Each layer has a clear and unique responsibility.
*   **Dependency Rule**: Dependencies flow inward. External layers depend on internal layers, but not vice versa.

## 2. Project Structure and Layers

The project is organized into the following layers, each with a specific purpose:

### `Finance.Domain`
*   **Purpose**: It is the heart of the application. Contains fundamental business logic and rules.
*   **Responsibilities**:
    *   Define business **entities** (`Account`, `User`, `Person`, `Note`).
    *   Contain critical **business rules** and validations using `ValidationSet` and `ValidateAndThrow()`.
    *   Define **ports** (interfaces) for external services (`IRepository<T>`).
*   **Dependencies**: Does not depend on any other layer of the project.
*   **Key Entities**:
    *   `Account`: Represents financial accounts (debit, credit, debt, investment).
    *   `User`: Application users with authentication.
    *   `Person`: Legal persons managing finances.
    *   `Note`: Transaction notes (debit/credit entries).

### `Finance.Application`
*   **Purpose**: Orchestrate application use cases.
*   **Responsibilities**:
    *   Implement command handlers (`*Handler`) and query handlers.
    *   Contain application logic that does not belong to the domain.
    *   Use domain ports to interact with external layers.
    *   Implement the **Mediator/CQS** pattern through command and query handlers.
    *   Validate DTOs using `AbstractValidator<T>` with predefined rule sets.
*   **Dependencies**: Depends on `Finance.Domain`.

### `Finance.Api`
*   **Purpose**: Expose application functionality to the outside world through a REST API.
*   **Responsibilities**:
    *   Define **controllers** (`*Controller`) and API endpoints.
    *   Handle HTTP requests and responses.
    *   Perform **DTO (Data Transfer Object)** validation.
    *   Invoke use cases in the application layer via mediator pattern.
*   **Dependencies**: Depends on `Finance.Application` and `Finance.Domain`.

### `Finance.Data.*` and `Finance.Infrastructure`
*   **Purpose**: Contain concrete implementations of external services.
*   **Responsibilities**:
    *   Implement **adapters** for ports defined in the domain.
    *   Implement the **Repository** pattern for data access (using Entity Framework Core).
    *   Interact with databases, third-party services, file systems, etc.
    *   Provide lazy-loading helpers for DI resolution.
*   **Dependencies**: Depend on `Finance.Domain`.

## 3. Key Architectural Patterns

*   **Dependency Injection (DI)**: The native DI container of ASP.NET Core is used. Components are auto-registered via attributes (`[Service]`, `[Repository]`, `[AplicacionHandler]`, `[MapperProfile]`).
*   **Repository Pattern**: Abstract the data access layer. Multiple implementations exist (EF Core, In-memory for testing).
*   **Mediator and CQS (Command Query Separation)**: Uses MediatR for decoupled communication between controllers and handlers.
*   **AutoMapper**: Profile-based mapping for DTO-Entity conversions.
*   **FluentValidation**: Application-level validation using predefined rule sets.
*   **Lazy Loading**: Domain services and repositories are injected as `Lazy<T>` to prevent circular dependencies and optimize startup.

## 4. Request Flow

An example of a request flow to register a new account:
1.  **`Api`**: `AccountController` receives an HTTP POST request with `AccountDto`.
2.  **`Api`**: Maps DTO to `CreateAccountCommand` and sends it through the mediator.
3.  **`Application`**: `CreateAccountHandler` receives the command.
4.  **`Application`**: Validates the command and uses `IAccountRepository` to check existence.
5.  **`Domain`**: `Account` entity is created; business rules are executed in the constructor.
6.  **`Application`**: Handler uses the repository to save the new account.
7.  **`Data`**: EF Core implementation persists the entity to the database.
8.  **`Api`**: Controller returns an HTTP 201 (Created) response.

## 5. Domain Model and Visualizations

The domain model is centered around the following relationships:
*   **`Person`** (1) $\rightarrow$ (*) **`Account`**
*   **`Account`** (1) $\rightarrow$ (*) **`Note`**
*   **`Account`** $\rightarrow$ **`AccountType`**, **`Currency`**
*   **`Note`** $\rightarrow$ **`NoteType`**

### Domain Class Diagram
The detailed class diagram is maintained in Mermaid format for version control and easy updates:
`docs/diagrams/domain/DomainModel.mmd`

### Enum Types
*   **`AccountType`**: Debit (1), Credit (2), Debt (3), Investment (4)
*   **`NoteType`**: Debit (1), Credit (2)
*   **`Currency`**: USD (US Dollar), COP (Colombian Peso)
