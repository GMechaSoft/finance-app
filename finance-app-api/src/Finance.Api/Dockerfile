# Imagen de Finance.Api. El contexto de construcción es finance-app-api/ (donde están
# Directory.Build.props, Directory.Packages.props y nuget.config), no la carpeta del proyecto:
#   docker build -f src/Finance.Api/Dockerfile .        (desde finance-app-api/)
# Visual Studio usa el mismo contexto (DockerfileContext en Finance.Api.csproj).

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
# Las imágenes de .NET 8 traen el usuario sin privilegios "app" y escuchan en 8080.
USER $APP_UID
WORKDIR /app
EXPOSE 8080
ENV Environments__RunningInDocker=true

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Primero solo la configuración de compilación y los .csproj: la restauración queda en
# caché mientras no cambien las dependencias.
COPY ["Directory.Build.props", "Directory.Packages.props", "nuget.config", "./"]
COPY ["src/Finance.Api/Finance.Api.csproj", "src/Finance.Api/"]
COPY ["src/Finance.Application/Finance.Application.csproj", "src/Finance.Application/"]
COPY ["src/Finance.Domain/Finance.Domain.csproj", "src/Finance.Domain/"]
COPY ["src/Finance.Infrastructure/Finance.Infrastructure.csproj", "src/Finance.Infrastructure/"]
COPY ["src/Finance.Data/Finance.Data.csproj", "src/Finance.Data/"]
COPY ["src/Finance.Data.EfCore/Finance.Data.EfCore.csproj", "src/Finance.Data.EfCore/"]
COPY ["src/Finance.Data.EfCore.MSSQL/Finance.Data.EfCore.MSSQL.csproj", "src/Finance.Data.EfCore.MSSQL/"]
COPY ["src/Finance.Data.EfCore.PostgreSql/Finance.Data.EfCore.PostgreSql.csproj", "src/Finance.Data.EfCore.PostgreSql/"]
COPY ["src/Finance.Data.EfCore.InMemory/Finance.Data.EfCore.InMemory.csproj", "src/Finance.Data.EfCore.InMemory/"]
COPY ["src/Finance.Data.Dapper.MSSQL/Finance.Data.Dapper.MSSQL.csproj", "src/Finance.Data.Dapper.MSSQL/"]
RUN dotnet restore "src/Finance.Api/Finance.Api.csproj"
COPY ["src/", "src/"]
# Finance.Infrastructure.csproj enlaza assets/api-assets/appsettings*.json como Content.
COPY ["assets/", "assets/"]
WORKDIR "/src/src/Finance.Api"
RUN dotnet build "Finance.Api.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Finance.Api.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Finance.Api.dll"]
