# Finance
# Environment Development Rules
  TAB indentation
  UTF-8 encoding

# NuGet Configuration
El proyecto utiliza un feed local para ciertos paquetes. Asegúrate de configurar la ruta correcta en `nuget.config` según tu sistema operativo:

- **Windows**: `<add key="LocalFeed" value="%USERPROFILE%\.nuget\local-packages" />`
- **Linux/Unix**: `<add key="LocalFeed" value="/home/your-user/.nuget/local-packages" />`

# Entity Framework Migration Command
  dotnet ef migrations  add  [MigrationName] --startup-project Finance.Wal --project Finance.Dal
  dotnet ef migrations  add  [MigrationName] -s Finance.Wal -p Finance.Dal
