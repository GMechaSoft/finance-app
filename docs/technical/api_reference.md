# API Reference - Gbso.Finance

## 1. Endpoints
The API provides RESTful endpoints to manage personal finance data. 

### 1.1 Accounts (`CuentaController`)
Manage accounting accounts.
- **POST `/api/cuentas`**: Registers a new accounting account.
    - **Request Body**: `CuentaDto`
    - **Response**: `CuentaDto` (Created)

### 1.2 Notes (`NotaController`)
Manage accounting notes.
- **POST `/api/notas`**: Registers a new accounting note.
    - **Request Body**: `NotaDto`
    - **Response**: `NotaDto` (Created)

### 1.3 Users & Persons (`UserController`, `PersonaController`)
Manage user profiles and personal information.

## 2. Request/Response Cycle
1. **Request**: A JSON payload is sent to a controller endpoint.
2. **Mapping**: The controller passes the DTO to the corresponding Application Handler.
3. **Validation**: The Handler validates the DTO using `FluentValidation`.
4. **Domain Logic**: The Handler invokes a Domain Service (via `Lazy<T>`).
5. **Persistence**: The Domain Service uses a Repository to save the entity.
6. **Response**: The resulting entity is mapped back to a DTO and returned to the client.

## 3. Error Handling
The API implements a global `ExceptionMiddleware` to catch and format errors.
- **Validation Errors**: Return 400 Bad Request with a detailed list of validation failures.
- **Not Found**: Return 404 when a resource is not found.
- **Unauthorized**: Return 401/403 for authentication/authorization failures.
