# Documentación de Arquitectura: finance-dotnet-webapi

## 1. Descripción General de la Arquitectura

Este documento describe la arquitectura del proyecto `finance-dotnet-webapi`, una API de finanzas personales construida con .NET y C#. La arquitectura se basa en los principios de la **Arquitectura Limpia** y la **Arquitectura Hexagonal**, con el objetivo de crear un sistema desacoplado, mantenible, escalable y fácil de probar.

### Principios de Diseño

*   **Independencia del Framework**: El núcleo de la aplicación (lógica de negocio) es independiente de los frameworks de UI, base de datos, etc.
*   **Testeabilidad**: Todas las capas, especialmente el dominio y la aplicación, se pueden probar de forma aislada.
*   **Separación de Responsabilidades**: Cada capa tiene una responsabilidad clara y única.
*   **Regla de la Dependencia**: Las dependencias fluyen hacia adentro. Las capas externas dependen de las capas internas, pero no al revés.

## 2. Estructura del Proyecto y Capas

El proyecto está organizado en las siguientes capas, cada una con un propósito específico:

### `Gbso.Finanzas.Domain`

*   **Propósito**: Es el corazón de la aplicación. Contiene la lógica y las reglas de negocio fundamentales.
*   **Responsabilidades**:
    *   Definir las **entidades** de negocio (ej. `Cuenta`, `Transaccion`).
    *   Contener las **reglas de negocio** críticas y las validaciones.
    *   Definir los **puertos** (interfaces) para los servicios externos, como los repositorios de datos (`IRepository<T>`).
*   **Dependencias**: No depende de ninguna otra capa del proyecto.

### `Gbso.Finanzas.Application`

*   **Propósito**: Orquestar los casos de uso de la aplicación.
*   **Responsabilidades**:
    *   Implementar los **casos de uso** del sistema (ej. "Crear Cuenta", "Registrar Transacción").
    *   Contener la lógica de la aplicación que no pertenece al dominio.
    *   Utilizar los puertos del dominio para interactuar con las capas externas.
    *   Implementar el patrón **Mediator/CQS** a través de manejadores de comandos y consultas.
*   **Dependencias**: Depende de `Gbso.Finanzas.Domain`.

### `Gbso.Finanzas.Api`

*   **Propósito**: Exponer la funcionalidad de la aplicación al mundo exterior a través de una API REST.
*   **Responsabilidades**:
    *   Definir los **controladores** y los endpoints de la API.
    *   Manejar las solicitudes y respuestas HTTP.
    *   Realizar la validación de los **DTOs (Data Transfer Objects)**.
    *   Invocar los casos de uso en la capa de aplicación.
*   **Dependencias**: Depende de `Gbso.Finanzas.Application` y `Gbso.Finanzas.Domain`.

### `Gbso.Finanzas.Data.*` y `Gbso.Finanzas.Infrastructure`

*   **Propósito**: Contener las implementaciones concretas de los servicios externos.
*   **Responsabilidades**:
    *   Implementar los **adaptadores** para los puertos definidos en el dominio.
    *   Implementar el patrón de **Repositorio** y **Unidad de Trabajo** para el acceso a datos (usando Entity Framework Core).
    *   Interactuar con la base de datos, servicios de terceros, sistemas de archivos, etc.
*   **Dependencias**: Dependen de `Gbso.Finanzas.Domain`.

## 3. Patrones Arquitectónicos Clave

*   **Inyección de Dependencias (DI)**: Se utiliza el contenedor de DI nativo de ASP.NET Core para registrar y resolver las dependencias entre las capas, promoviendo el bajo acoplamiento. La configuración se realiza en el `Program.cs` de la capa `Api`.

*   **Patrón de Repositorio y Unidad de Trabajo**: Abstraen la capa de acceso a datos, permitiendo que el dominio sea agnóstico a la tecnología de persistencia. `Clean.Sdk` proporciona una implementación base.

*   **Mediator y CQS (Command Query Separation)**: La capa de aplicación utiliza manejadores de comandos y consultas para separar las operaciones de escritura (Commands) de las de lectura (Queries), mejorando la claridad y el enfoque de cada caso de uso.

## 4. Flujo de una Solicitud

Un ejemplo del flujo de una solicitud para crear una nueva cuenta sería:

1.  **`Api`**: El `CuentasController` recibe una solicitud HTTP POST con los datos de la nueva cuenta en un DTO.
2.  **`Api`**: El controlador crea un comando `CrearCuentaCommand` y lo envía a través del mediador.
3.  **`Application`**: El `CrearCuentaCommandHandler` recibe el comando.
4.  **`Application`**: El manejador utiliza el **repositorio** (a través de su interfaz en el dominio) para verificar si la cuenta ya existe.
5.  **`Domain`**: Se crea una nueva entidad `Cuenta` y se ejecutan las **reglas de negocio** y validaciones.
6.  **`Application`**: El manejador utiliza el repositorio para guardar la nueva cuenta en la base de datos.
7.  **`Data`**: La implementación del repositorio en la capa de datos traduce la entidad a un formato de base de datos y la persiste.
8.  **`Api`**: El controlador recibe la respuesta del manejador y devuelve una respuesta HTTP 201 (Created).

## 5. Diagrama de Clases del Dominio

El siguiente diagrama refleja las principales entidades del dominio, sus atributos destacados y las asociaciones más relevantes. Incluye los tipos enumerados utilizados por las entidades para representar clasificaciones de negocio.

```mermaid
classDiagram
    class Persona {
        +int Id
        +string Nombre
        +string SegundoNombre
        +string PrimerApellido
        +string SergundoApellido
    }

    class Cuenta {
        +int Id
        +string Nombre
        +TipoCuenta Tipo
        +int PersonaId
        +decimal Saldo
        +Moneda Moneda
        +Guid IdEntdadFinanciera
        +DateTime FechaCorte
        +string Observacion
    }

    class Nota {
        +int Id
        +float Valor
        +TipoNota Tipo
        +string Comentario
        +int CuentaId
    }

    class Usuario {
        +int Id
        +string Nombre
        +string NombreUsuario
        +string Contrasenia
        +bool EsActivo
    }

    class TipoNota {
        <<enumeration>>
        Debito
        Credito
    }

    class TipoCuenta {
        <<enumeration>>
        Debito
        Credito
        Deuda
        Inversion
    }

    class Moneda {
        <<enumeration>>
        USD
        COP
    }

    Persona "1" --> "*" Cuenta : posee
    Cuenta "1" --> "*" Nota : registra
    Nota "1" --> "1" TipoNota : clasifica
    Cuenta "1" --> "1" TipoCuenta : tipifica
    Cuenta "1" --> "1" Moneda : denomina
    Usuario "0..1" --> "1" Persona : referencia
```

**Notas:**

* Las clases `Persona` y `Usuario` heredan de `DomainEntity<int>` provisto por `Clean.Sdk`, lo cual agrega el identificador primario y comportamiento de entidad de dominio.
* `CuentaEntity` (en `Entites/CuentaEntity.cs`) extiende el modelo `Cuenta` para añadir capacidades de auditoría sin afectar la lógica pura del dominio.

