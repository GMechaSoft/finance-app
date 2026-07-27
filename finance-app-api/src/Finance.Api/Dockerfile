#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443
ENV Environments__RunningInDocker=true

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Finance.Api/Finance.Api.csproj", "Finance.Api/"]
COPY ["Finance.Domain/Finance.Domain.csproj", "Finance.Domain/"]
COPY ["Finance.Dtos/Finance.Dtos.csproj", "Finance.Dtos/"]
COPY ["Finance.Infrastructure/Finance.Infrastructure.csproj", "Finance.Infrastructure/"]
COPY ["Finance.Application/Finance.Application.csproj", "Finance.Application/"]
COPY ["Finance.Data.EfCore/Finance.Data.EfCore.csproj", "Finance.Data.EfCore/"]
RUN dotnet restore "Finance.Api/Finance.Api.csproj"
COPY . .
WORKDIR "/src/Finance.Api"
RUN dotnet build "Finance.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Finance.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Finance.Api.dll"]