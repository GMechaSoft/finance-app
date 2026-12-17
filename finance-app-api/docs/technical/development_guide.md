# Development Guide - Finance

## 1. Project setup

### Prerequisites

- .NET SDK 9.0.200+ (reads `.slnx`; projects target `net8.0`)
- PostgreSQL or SQL Server (or the InMemory provider for testing)

### Running the application

```bash
# Restore packages
dotnet restore finance-app-api.slnx

# Run the API
dotnet run --project src/Finance.Api   # needs the AppSettings env vars, see ../../README.md
```

## 2. Adding a feature

### Step 1: Domain

1. Create the model in `Finance.Domain/Models`, with its create and rehydrate constructors and `Update(...)`.
2. Define the repository port in `Finance.Domain/Ports/Repositories` and the service port in `Finance.Domain/Ports/Services`.
3. Implement the service in `Finance.Domain/Services` and mark it with `[Service]`.
4. Add the messages to `Resources/ValidationMessages.resx` and the names of the new fields to `Resources/FieldLabels.resx`, both in Spanish.

### Step 2: Data

1. Create the entity in `Finance.Data/Entities` and its mapper in `Finance.Data/Mappers`.
2. Add the configuration in `Finance.Data.EfCore/Configurations`.
3. Implement the repository in `Finance.Data.EfCore/Repositories` and mark it with `[Repository]`.
4. Add a migration for each provider in use.

### Step 3: Application

Create a folder in `Finance.Application/Features` with the commands and queries, a handler for each one, the input record, the DTO, the mapping profile and the validation rules. Profiles and handlers are found by scanning the assembly.

### Step 4: API

Create a controller in `Finance.Api/Controllers` that sends the commands through MediatR.

## 3. Coding standards

- **Language**: code, comments and commits in English; texts for the user in Spanish ([ADR-0019](../../../docs/adr/0019-english-code-spanish-texts.md)).
- **Indentation**: tabs. **Encoding**: UTF-8.
- **Naming**: `{Command}Handler`, `I{Name}Service`, `I{Model}Repository`.
- **Async**: always use the `Async` suffix and pass `CancellationToken`.
- **Documentation**: every public member in `src/` has a `/// <summary>`.

`CLAUDE.md`, at the repository root, has the complete rules.
