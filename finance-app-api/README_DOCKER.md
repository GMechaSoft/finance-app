# Docker

Levanta la API y SQL Server con Docker Compose. Las decisiones están en [ADR-0003](../docs/adr/0003-docker-local-environment.md).

## Requisitos

En este equipo se usa **Docker Engine dentro de WSL (Ubuntu)**, no Docker Desktop. Todos los comandos se ejecutan desde WSL:

```bash
cd /mnt/c/workspace/personal-projects/finance-app-with-sdk/finance-app/finance-app-api
```

## Uso

```bash
docker compose up -d --build        # construye la imagen y levanta finance.database + finance.api
docker compose logs -f finance.api  # logs de la API
docker compose down                 # para todo (añade -v para borrar los datos de SQL Server)
```

- API: <http://localhost:8080>. Swagger: <http://localhost:8080/swagger> (solo en Development, que activa `docker-compose.override.yml`).
- SQL Server: `localhost,1433`, usuario `sa`.
- WSL reenvía los puertos a Windows, así que la UI (`npm start`, origen `http://localhost:4200`) llega a la API en `localhost:8080`.

Para construir solo la imagen: `docker build -f src/Finance.Api/Dockerfile -t financeapi .` (el contexto es `finance-app-api/`).

## Configuración

La API lee la configuración de variables de entorno con la forma de `AppSettings`. Están en `docker-compose.yml`:

| Variable de compose | Uso | Valor por defecto (solo desarrollo) |
|---------------------|-----|-------------------------------------|
| `MSSQL_SA_PASSWORD` | Contraseña de `sa` y de la cadena de conexión | `Finance#Dev2026` |
| `AUTH_SIGNING_KEY` | Clave de firma JWT (`AuthOptions__SigningKey`) | clave local |
| `UI_ORIGIN` | Origen permitido por CORS | `http://localhost:4200` |

Para cambiarlas, crea un `.env` junto a `docker-compose.yml` (no lo subas al repositorio):

```env
MSSQL_SA_PASSWORD=OtraClave#Segura1
AUTH_SIGNING_KEY=una-clave-larga-de-al-menos-32-bytes
```

Para usar la base en memoria en lugar de SQL Server, cambia `DbConnections__main__DbType` a `InMemory` en `docker-compose.yml`.

## Limitaciones conocidas

- **Aún no hay migraciones de EF.** La base `Finance` se crea vacía y los endpoints que la usan fallan hasta que exista la primera migración (`dotnet ef migrations add Inicial --startup-project src/Finance.Api --project src/Finance.Data.EfCore.MSSQL`).
- No se configura HTTPS dentro del contenedor: la API escucha en HTTP 8080.
