# Finance
# Environment Development Rules
  TAB indentation
  UTF-8 encoding

# Build & Test
  dotnet build finance-app-api.sln
  dotnet test finance-app-api.sln

El código que antes venía del paquete `Clean.Sdk` ahora vive dentro de los proyectos `Finance.*` (Domain, Data, Data.EfCore, Infrastructure). Ya no se necesita el feed local de NuGet.

# Entity Framework Migration Command
  dotnet ef migrations add [MigrationName] --startup-project src/Finance.Api --project src/Finance.Data.EfCore.MSSQL
