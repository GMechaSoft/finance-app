#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Gbso.Finance.Wal/Gbso.Finance.Wal.csproj", "Gbso.Finance.Wal/"]
RUN dotnet restore "Gbso.Finance.Wal/Gbso.Finance.Wal.csproj"
COPY . .
WORKDIR "/src/Gbso.Finance.Wal"
RUN dotnet build "Gbso.Finance.Wal.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Gbso.Finance.Wal.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Gbso.Finance.Wal.dll"]