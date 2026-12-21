# Finance App

> Traducción de la versión original en [inglés](../../README.md).

Una aplicación de finanzas personales. El usuario se registra, da de alta a las personas cuyas finanzas lleva, les abre cuentas (ahorros, tarjeta de crédito, deuda, inversión o billetera, en USD o COP) y registra movimientos (débitos y créditos) en cada cuenta.

El repositorio contiene todo el producto:

| Parte | Ruta | Tecnología |
|------|------|------------|
| Backend (API REST) | [`finance-app-api/`](finance-app-api/README.md) | ASP.NET Core 8, EF Core, MediatR |
| Frontend (SPA) | [`finance-app-ui/`](finance-app-ui/README.md) | Angular 22 |
| Paquetes de clientes compartidos | `finance-app-clients/` | TypeScript (`core`, `api-client`); la futura app móvil local ([#40](https://github.com/GMechaSoft/finance-app/issues/40)) |
| Documentación | [`docs/`](..) | ADR, historias de usuario, bitácora y diagramas, en inglés y en [español](.) |

## Estado del proyecto

El proyecto está en desarrollo activo. Lo que funciona hoy, en la API y en la web:

- **Registro e inicio de sesión** ([HU-0001](stories/HU-0001.md), [HU-0002](stories/HU-0002.md)): JWT, y cada usuario solo ve sus propios datos.
- **Personas, cuentas y movimientos** ([HU-0002](stories/HU-0002.md), [HU-0010](stories/HU-0010.md)): el saldo sigue a los movimientos y se puede recalcular. Las cuentas toman su banco o billetera de un catálogo ([HU-0011](stories/HU-0011.md)).
- **Categorías, conceptos y transferencias** entre cuentas propias ([HU-0003](stories/HU-0003.md), [HU-0004](stories/HU-0004.md)).
- **Tarjetas de crédito** ([HU-0005](stories/HU-0005.md), [HU-0006](stories/HU-0006.md), [HU-0007](stories/HU-0007.md)): cupo y tasas, compras a cuotas, avances en efectivo, extractos y su pago.

En el teléfono se usa la web desde el navegador; no hay una app móvil dedicada ([ADR-0012](adr/0012-mobile-clients-react-native-expo.md), sección 4).

Limitaciones conocidas:

- Solo PostgreSQL tiene migraciones; SQL Server y Dapper arrancan con la base vacía.
- Una sesión no se puede renovar ni revocar: el token vale hasta que caduca.

Lo pendiente se lleva en la [bitácora](WORK_LOG.md).

## Visión general del sistema

En desarrollo, el servidor de Angular redirige todas las llamadas a `/api` a la API, así que el navegador ve un solo origen.

```mermaid
flowchart LR
	user([Usuario]) --> browser["Navegador<br/>SPA de Angular"]
	browser -- "HTTP :4200" --> ng["Servidor de desarrollo de Angular<br/>(ng serve)"]
	ng -- "proxy de /api → :8080" --> api["Finance API<br/>ASP.NET Core 8"]
	api -- "EF Core / Dapper" --> db[("PostgreSQL 17<br/>o SQL Server 2022")]

	subgraph docker ["Docker Compose"]
		api
		db
	end
```

## Arquitectura

### Backend: Clean Architecture

La API sigue Clean Architecture (hexagonal, puertos y adaptadores). El dominio está en el centro y no depende de nada. Las capas externas dependen hacia dentro, y la persistencia se conecta a los puertos que define el dominio.

```mermaid
flowchart TB
	api["<b>Finance.Api</b><br/>Controladores, host"]
	infra["<b>Finance.Infrastructure</b><br/>Raíz de composición: DI, configuración, JWT, CORS,<br/>middleware, implementación de los proveedores"]
	app["<b>Finance.Application</b><br/>Casos de uso: comandos, handlers,<br/>validadores, DTO, mapeo"]
	domain["<b>Finance.Domain</b><br/>Modelos, servicios de dominio,<br/>puertos (interfaces de repositorios y proveedores)"]
	data["<b>Finance.Data</b><br/>Entidades de persistencia, mappers"]
	ef["<b>Finance.Data.EfCore</b><br/>DbContext, configuraciones, repositorios"]
	providers["<b>Finance.Data.EfCore.PostgreSql / MSSQL / InMemory</b><br/>Proveedores de EF Core"]
	dapper["<b>Finance.Data.Dapper.MSSQL</b><br/>Repositorio Dapper"]

	api --> app
	api --> infra
	infra --> app
	infra --> ef
	infra --> providers
	infra --> dapper
	app --> domain
	data --> domain
	ef --> data
	ef --> domain
	providers --> ef
	dapper --> data
	dapper --> domain
```

| Capa | Responsabilidad | No debe |
|-------|----------------|----------|
| `Finance.Domain` | Reglas de negocio: modelos que protegen sus propios invariantes, servicios de dominio, puertos de repositorios y proveedores. | Referenciar ningún otro proyecto. |
| `Finance.Application` | Un slice vertical por caso de uso: comando, handler, reglas de validación, DTO, perfil de mapeo. | Tocar los repositorios; pasa por los servicios de dominio. |
| `Finance.Data*` | Adaptadores de los puertos de repositorio: entidades, mappers, repositorios EF Core y Dapper, migraciones. | Dejar salir entidades fuera de la persistencia. |
| `Finance.Infrastructure` | Raíz de composición y adaptadores técnicos (logger, reloj, hasher, middleware de excepciones). | Contener reglas de negocio. |
| `Finance.Api` | HTTP: los controladores envían comandos con MediatR. | Referenciar Domain o Data. |

Estos límites no son una convención sobre el papel: [`ArchitectureTests`](../../finance-app-api/tests/Finance.Api.XUnit/ArchitectureTests.cs) (NetArchTest) revisa el IL de cada ensamblado, y las pruebas fallan si una capa llega adonde no debe.

Cada proyecto divide su código en dos: una carpeta `Sdk/` con piezas genéricas (excepciones base, `ValidationSet`, `EfRepository<,,>`, extensiones de DI…) que no saben nada de finanzas y, junto a ella, el código específico de finanzas.

### Flujo de una petición

Registrar un usuario pasa por todas las capas:

```mermaid
sequenceDiagram
	autonumber
	actor U as Usuario
	participant UI as Angular<br/>Componente Register
	participant C as UserController
	participant M as MediatR
	participant H as RegisterUser<br/>CommandHandler
	participant S as UserService<br/>(dominio)
	participant R as UserRepository<br/>(EF Core / Dapper)
	participant DB as Base de datos

	U->>UI: rellena el formulario
	UI->>UI: validadores del formulario reactivo
	UI->>C: POST /api/User
	C->>M: Send(RegisterUserCommand)
	M->>H: Handle(command, ct)
	H->>H: FluentValidation (conjunto de reglas FOR_CREATE)
	H->>H: calcula el hash de la contraseña (IHasherProvider)
	H->>H: new User(...) valida los invariantes
	H->>S: RegisterUserAsync(user, ct)
	S->>R: UserNameExistsAsync / EmailExistsAsync
	S->>R: SaveAsync(user, ct)
	R-->>S: User rehidratado con Id
	S->>R: SaveChangesAsync(ct)
	R->>DB: INSERT (Guid secuencial)
	S-->>H: User
	H-->>C: UserProfileDto (AutoMapper)
	C-->>UI: 201 Created
```

Un fallo de validación en cualquier paso lanza una excepción. `ExceptionMiddleware` la convierte en `400 Bad Request` con los mensajes, así que los controladores y handlers no tienen try/catch.

### Modelo de dominio

El código está en inglés y los textos para el usuario en español ([ADR-0019](adr/0019-english-code-spanish-texts.md)). El diagrama muestra el núcleo; el completo está en [`docs/diagrams/domain/DomainModel.mmd`](../diagrams/domain/DomainModel.mmd).

```mermaid
classDiagram
	class User {
		Guid Id
		string Name
		string UserName
		string Email
		string Password «hash»
		bool IsActive
		Update(name, userName, email)
		Activate()
		Deactivate()
	}
	class Person {
		Guid Id
		string Name
		string FirstSurname
		Update(...)
	}
	class Account {
		Guid Id
		string Name
		AccountType Type
		decimal Balance
		Currency Currency
		DateOnly CutoffDate
		Update(...)
	}
	class Note {
		Guid Id
		decimal Amount
		NoteType Type
		DateOnly Date
		string? Comment
		Update(...)
	}
	class AccountType {
		<<enumeration>>
		Debit
		Credit
		Debt
		Investment
		Wallet
	}
	class Currency {
		<<enumeration>>
		USD
		COP
	}
	class NoteType {
		<<enumeration>>
		Debit
		Credit
	}
	User "1" --> "0..*" Person : maneja
	Person "1" --> "0..*" Account : tiene
	Account "1" --> "0..*" Note : contiene
	Account ..> AccountType
	Account ..> Currency
	Note ..> NoteType
```

### Frontend

La web es una aplicación de una sola página en Angular 22, con las prácticas actuales de Angular: componentes standalone, `inject()` en lugar de inyección por constructor, detección de cambios `OnPush`, formularios reactivos tipados y `HttpClient` con el backend Fetch. Las funcionalidades están en `src/app/features/` y el acceso HTTP se aísla en servicios de `src/app/services/`, así que los componentes nunca llaman a la API directamente.

## Prácticas y patrones

### Domain-Driven Design

- **Modelos de dominio ricos.** Cada modelo protege sus invariantes. Tiene exactamente dos constructores: uno de *creación*, que normaliza y valida la entrada, y uno de *rehidratación*, que solo usan los mappers de persistencia. Las ediciones pasan por un único método `Update(...)` que valida todos los campos cambiados antes de asignar ninguno, así que un modelo nunca queda a medio actualizar.
- **Los servicios de dominio** (`[Service] sealed class … : Service`) orquestan las operaciones que abarcan un modelo y su repositorio, como comprobar que un nombre de usuario es único.
- **Puertos y adaptadores.** El dominio declara `IRepository<T>`, `IUserRepository`, `IHasherProvider`, `IDateTimeProvider`, `ILoggerService`. Data e Infrastructure los implementan.
- **Ignorancia de la persistencia.** Los modelos de dominio y las entidades de persistencia son tipos distintos. Unos mappers sin estado convierten entre ellos, así que EF Core y Dapper comparten las mismas entidades y el dominio no tiene atributos de ORM.
- **Lenguaje ubicuo**: las mismas palabras en los modelos, el contrato de la API, la base de datos y los clientes. El [ADR-0019](adr/0019-english-code-spanish-texts.md) las relaciona con las españolas de las pantallas.

### CQRS con MediatR

Cada caso de uso es un comando explícito (`RegisterUserCommand`, `CreateAccountCommand`) o una consulta (`…Query`) que atiende un único `IRequestHandler`. Los controladores solo los envían, así que la capa HTTP queda fina y cada caso de uso es una clase pequeña y fácil de probar.

### Slices verticales

El código de la aplicación se agrupa por funcionalidad (`Features/Users`, `Features/Accounts`, `Features/Notes`), no por tipo técnico. Todo lo que necesita un caso de uso (comando, handler, reglas de validación, DTO, perfil de mapeo) está en una carpeta.

### Inyección de dependencias por convención

`Program.cs` hace dos llamadas. La raíz de composición, en `Finance.Infrastructure`, conecta todo lo demás:

- las clases marcadas con `[Service]` en Domain se registran como ellas mismas y como `I{ClassName}` cuando esa interfaz existe;
- las clases marcadas con `[Repository]` en Data.EfCore deben implementar `I{ClassName}`; si no, el arranque falla de inmediato;
- las clases de configuración marcadas con `[AppSettingProvider]` se enlazan desde la configuración;
- los perfiles de AutoMapper y los handlers de MediatR se descubren en el ensamblado de Application;
- `Lazy<T>` se resuelve desde el contenedor, para aplazar las dependencias costosas;
- el proveedor de persistencia se elige en ejecución con `DbConnections:{name}:DbType`.

Ver el [ADR-0004](adr/0004-service-and-repository-registration.md) y el [ADR-0005](adr/0005-infrastructure-port-implementations.md).

### Validación en profundidad

La misma regla se comprueba en tres niveles, y los límites vienen de una sola fuente (los campos `public const` de cada modelo):

1. Los validadores de los formularios reactivos de **Angular** dan una respuesta inmediata.
2. Los conjuntos de reglas de **FluentValidation** (`FOR_CREATE`, `FOR_UPDATE`, `ID_ONLY`…) rechazan los comandos incorrectos antes de que se ejecute código del dominio.
3. Los **modelos de dominio** validan otra vez y comprueban lo que solo ellos saben (nombres solo con letras, un hash de contraseña válido).

### SOLID y calidad del código

- **Responsabilidad única:** un handler por caso de uso, un repositorio por modelo, un mapper por entidad.
- **Abierto/cerrado:** una base de datos nueva es un proyecto de proveedor nuevo con su propia extensión `Add…`, no un cambio en el dominio.
- **Inversión de dependencias:** Application y Domain dependen de interfaces; las clases concretas se eligen en la raíz de composición.
- **Dependencias explícitas:** las referencias de paquetes y proyectos en compilación no se heredan (`Directory.Build.props`). Cada proyecto declara lo que usa, y [ReferenceTrimmer](https://github.com/dfederm/ReferenceTrimmer) avisa de las referencias sin uso.
- **Central Package Management:** todas las versiones de NuGet están en [`Directory.Packages.props`](../../finance-app-api/Directory.Packages.props).
- **Asíncrono de principio a fin:** todo método asíncrono recibe un `CancellationToken` y lo pasa hacia abajo.

### Pruebas

409 pruebas de xUnit en cuatro proyectos: dominio (214), mapeo, modelo, migraciones de EF Core y servicios sobre los repositorios (104), handlers y reglas de aplicación (39), y arquitectura e infraestructura (52). Las pruebas siguen `MethodName_WhenCondition_ShouldExpectedResult` con Arrange/Act/Assert. El proyecto de Angular usa Vitest.

### Seguridad

- El hash de las contraseñas (PBKDF2 con salt) se calcula en la capa de aplicación antes de construir el modelo de dominio; el dominio solo acepta un hash válido.
- Todos los endpoints necesitan un JWT salvo el registro y el inicio de sesión, y el registro de otro usuario responde 404. CORS solo permite los orígenes configurados ([ADR-0008](adr/0008-jwt-authentication.md)).
- Los secretos vienen de variables de entorno o de un archivo `.env` que no se sube; los valores por defecto son solo para desarrollo local.
- Las dependencias se corrigen cuando aparecen avisos de seguridad ([ADR-0006](adr/0006-automapper-upgrade-cve-2026-32933.md)).

### Decisiones documentadas

Las decisiones de arquitectura se registran como ADR en [`docs/es/adr/`](adr/), las historias de usuario en [`docs/es/stories/`](stories/) y la historia del trabajo en la [bitácora](WORK_LOG.md). Estas son las traducciones al español; el original de cada documento, en inglés, está en [`docs/`](..) con la misma ruta y el mismo nombre.

## Tecnologías

| Área | Tecnología |
|------|------------|
| API | .NET 8 (`net8.0`), ASP.NET Core, Swashbuckle (Swagger) |
| Aplicación | MediatR 14, FluentValidation 12, AutoMapper 16 |
| Persistencia | EF Core 9 (proveedores Npgsql, SQL Server, InMemory), Dapper 2, Microsoft.Data.SqlClient |
| Bases de datos | PostgreSQL 17 (por defecto), SQL Server 2022 |
| Seguridad | Autenticación JWT bearer, CORS |
| Pruebas del backend | xUnit, NetArchTest, coverlet |
| Frontend | Angular 22, TypeScript 6, RxJS 7.8 |
| Pruebas del frontend | Vitest, jsdom |
| Herramientas | .NET SDK 9.0.200+ (solución `.slnx`), Docker Compose, Central Package Management, ReferenceTrimmer, Prettier |

## Primeros pasos

Todo se ejecuta con Docker Engine y un archivo de compose, desde la raíz del repositorio:

```bash
docker compose up -d --build
```

| Contenedor | URL | Qué es |
|-----------|-----|------------|
| `finance.ui` | <http://localhost:4200> | Build de Angular servido por nginx, que redirige `/api` a la API |
| `finance.api` | <http://localhost:8080> (Swagger en `/swagger`) | API en ASP.NET Core; aplica las migraciones al arrancar |
| `finance.database` | `localhost:5432` | PostgreSQL 17 |

Para trabajar en el código sin contenedores necesitas el .NET SDK 9.0.200 o posterior y Node.js con npm: `npm start` en `finance-app-ui/` redirige `/api` a `localhost:8080`, así que funciona contra el contenedor de la API (`docker compose up -d finance.api`). Para ejecutar la API sin Docker, compilar, probar o añadir migraciones, ver [`finance-app-api/README.md`](finance-app-api/README.md). Los detalles de Docker (SQL Server, variables de entorno, reiniciar la base) están en [`README_DOCKER.md`](README_DOCKER.md).

## Estructura del repositorio

```text
finance-app/
├── finance-app-api/            API en ASP.NET Core
│   ├── src/                    Finance.{Api,Application,Domain,Data,Data.EfCore*,Data.Dapper.MSSQL,Infrastructure}
│   ├── tests/                  Finance.{Domain,Data.EfCore,Application,Api}.XUnit
│   ├── src/Finance.Api/Dockerfile
│   └── finance-app-api.slnx
├── finance-app-ui/             SPA de Angular
│   ├── Dockerfile, nginx.conf  Build de producción servido por nginx
│   └── src/app/{core,features,services}
├── finance-app-clients/        Paquetes TypeScript compartidos (core, api-client)
├── docker-compose.yml          Web + API + PostgreSQL + pgAdmin
├── docker-compose.mssql.yml    Override: SQL Server en lugar de PostgreSQL
├── README_DOCKER.md
└── docs/
    ├── adr/                    Decisiones de arquitectura (ADR)
    ├── stories/                Historias de usuario (HU-*)
    ├── diagrams/               Diagramas Mermaid
    ├── es/                     Traducciones al español
    ├── BASIC_TESTS.md          Pruebas manuales
    └── WORK_LOG.md             Bitácora: decisiones y pendientes
```
