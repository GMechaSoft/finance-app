# Guía de desarrollo - Finance

> Traducción de la versión original en [inglés](../../../../../finance-app-api/docs/technical/development_guide.md).

## 1. Preparar el proyecto

### Requisitos previos

- .NET SDK 9.0.200+ (lee `.slnx`; los proyectos apuntan a `net8.0`)
- PostgreSQL o SQL Server (o el proveedor InMemory para pruebas)

### Ejecutar la aplicación

```bash
# Restaurar los paquetes
dotnet restore finance-app-api.slnx

# Ejecutar la API
dotnet run --project src/Finance.Api   # necesita las variables de entorno de AppSettings, ver ../../README.md
```

## 2. Añadir una funcionalidad

### Paso 1: Dominio

1. Crea el modelo en `Finance.Domain/Models`, con sus constructores de creación y rehidratación y `Update(...)`.
2. Define el puerto del repositorio en `Finance.Domain/Ports/Repositories` y el del servicio en `Finance.Domain/Ports/Services`.
3. Implementa el servicio en `Finance.Domain/Services` y márcalo con `[Service]`.
4. Añade los mensajes a `Resources/ValidationMessages.resx` y los nombres de los campos nuevos a `Resources/FieldLabels.resx`, los dos en español.

### Paso 2: Datos

1. Crea la entidad en `Finance.Data/Entities` y su mapper en `Finance.Data/Mappers`.
2. Añade la configuración en `Finance.Data.EfCore/Configurations`.
3. Implementa el repositorio en `Finance.Data.EfCore/Repositories` y márcalo con `[Repository]`.
4. Añade una migración para cada proveedor en uso.

### Paso 3: Aplicación

Crea una carpeta en `Finance.Application/Features` con los comandos y consultas, un handler para cada uno, el record de entrada, el DTO, el perfil de mapeo y las reglas de validación. Los perfiles y los handlers se encuentran al escanear el ensamblado.

### Paso 4: API

Crea un controlador en `Finance.Api/Controllers` que envíe los comandos con MediatR.

## 3. Estándares de código

- **Idioma**: código, comentarios y commits en inglés; textos para el usuario en español ([ADR-0019](../../../adr/0019-english-code-spanish-texts.md)).
- **Indentación**: tabuladores. **Codificación**: UTF-8.
- **Nombres**: `{Command}Handler`, `I{Name}Service`, `I{Model}Repository`.
- **Async**: usa siempre el sufijo `Async` y pasa el `CancellationToken`.
- **Documentación**: todo miembro público de `src/` tiene un `/// <summary>`.

`CLAUDE.md`, en la raíz del repositorio, tiene las reglas completas.
