#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443
ENV Environments__RunningInDocker=true

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Gbso.Finanzas.Api/Gbso.Finanzas.Api.csproj", "Gbso.Finanzas.Api/"]
COPY ["Gbso.Finanzas.Domain/Gbso.Finanzas.Domain.csproj", "Gbso.Finanzas.Domain/"]
COPY ["Gbso.Finanzas.Dtos/Gbso.Finanzas.Dtos.csproj", "Gbso.Finanzas.Dtos/"]
COPY ["Gbso.Finanzas.Infrastructure/Gbso.Finanzas.Infrastructure.csproj", "Gbso.Finanzas.Infrastructure/"]
COPY ["Gbso.Finanzas.Application/Gbso.Finanzas.Application.csproj", "Gbso.Finanzas.Application/"]
COPY ["Gbso.Finanzas.Data.EfCore/Gbso.Finanzas.Data.EfCore.csproj", "Gbso.Finanzas.Data.EfCore/"]
RUN dotnet restore "Gbso.Finanzas.Api/Gbso.Finanzas.Api.csproj"
COPY . .
WORKDIR "/src/Gbso.Finanzas.Api"
RUN dotnet build "Gbso.Finanzas.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Gbso.Finanzas.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Gbso.Finanzas.Api.dll"]