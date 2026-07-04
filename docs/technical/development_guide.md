# Development Guide - Gbso.Finance

## 1. Project Setup
### Prerequisites
- .NET 8 SDK
- SQL Server (or InMemory provider for testing)

### Running the Application
```bash
# Restore packages
dotnet restore GMechaSoft.Finance.Api.sln

# Run the API
dotnet run --project Gbso.Finanzas.Api/Gbso.Finanzas.Api.csproj
```

## 2. Adding New Features

### Step 1: Domain Layer
1. Create the Entity in `Gbso.Finanzas.Domain/Modelo`.
2. Define the Repository Interface in `Gbso.Finanzas.Domain/Puertos/Repositorios`.
3. Implement the Domain Service in `Gbso.Finanzas.Domain/Servicios` and mark it with `[Service]`.

### Step 2: Application Layer
1. Create the DTO in `Gbso.Finanzas.Application/Dtos`.
2. Implement the Mapper Profile in `Gbso.Finanzas.Application/Mappers` and mark it with `[MapperProfile]`.
3. Create the Handler in `Gbso.Finanzas.Application/Handlers` and mark it with `[AplicacionHandler]`.
4. Add validation rules in `Gbso.Finanzas.Application/ReglaDeValidacion`.

### Step 3: Data Layer
1. Create the EF Entity in `Gbso.Finanzas.Data.EfCore/Entidades`.
2. Add the mapping configuration in `Gbso.Finanzas.Data.EfCore/Configuraciones`.
3. Implement the Repository in `Gbso.Finanzas.Data.EfCore` and mark it with `[Repository]`.

### Step 4: API Layer
1. Create a Controller in `Gbso.Finanzas.Api/Controllers` to expose the handler's functionality.

## 3. Coding Standards
- **Indentation**: Use TABs.
- **Encoding**: UTF-8.
- **Naming**: 
    - Handlers: `{RequestName}Handler`
    - Services: `I{Name}Service`
    - Repositories: `I{Entity}Repository`
- **Async**: Always use `Async` suffix and pass `CancellationToken`.
