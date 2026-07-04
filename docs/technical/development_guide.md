# Development Guide - Finance

## 1. Project Setup
### Prerequisites
- .NET 8 SDK
- SQL Server (or InMemory provider for testing)

### Running the Application
```bash
# Restore packages
dotnet restore GMechaSoft.Finance.Api.sln

# Run the API
dotnet run --project Finance.Api/Finance.Api.csproj
```

## 2. Adding New Features

### Step 1: Domain Layer
1. Create the Entity in `Finance.Domain/Models`.
2. Define the Repository Interface in `Finance.Domain/Ports/Repositories`.
3. Implement the Domain Service in `Finance.Domain/Services` and mark it with `[Service]`.

### Step 2: Application Layer
1. Create the DTO in `Finance.Application/Dtos`.
2. Implement the Mapper Profile in `Finance.Application/Mappers` and mark it with `[MapperProfile]`.
3. Create the Handler in `Finance.Application/Handlers` and mark it with `[AplicacionHandler]`.
4. Add validation rules in `Finance.Application/ValidationRules`.

### Step 3: Data Layer
1. Create the EF Entity in `Finance.Data.EfCore/Entities`.
2. Add the mapping configuration in `Finance.Data.EfCore/Configurations`.
3. Implement the Repository in `Finance.Data.EfCore` and mark it with `[Repository]`.

### Step 4: API Layer
1. Create a Controller in `Finance.Api/Controllers` to expose the handler's functionality.

## 3. Coding Standards
- **Indentation**: Use TABs.
- **Encoding**: UTF-8.
- **Naming**: 
    - Handlers: `{RequestName}Handler`
    - Services: `I{Name}Service`
    - Repositories: `I{Entity}Repository`
- **Async**: Always use `Async` suffix and pass `CancellationToken`.
