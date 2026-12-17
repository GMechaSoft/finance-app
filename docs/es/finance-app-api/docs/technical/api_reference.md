# Referencia de la API - Finance

> Traducción de la versión original en [inglés](../../../../../finance-app-api/docs/technical/api_reference.md).

Todos los endpoints necesitan `Authorization: Bearer {token}` salvo el registro y el inicio de sesión. Swagger (`/swagger`, solo en Development) tiene la forma exacta de cada petición y respuesta.

## 1. Endpoints

| Recurso | Endpoints |
|----------|-----------|
| Sesión | `POST api/Auth/login` |
| Usuario | `POST api/User` (registro), `GET api/User/me` |
| Personas | `GET`, `POST api/Person` · `GET`, `PUT`, `DELETE api/Person/{id}` · `GET api/Person/{id}/accounts` |
| Cuentas | `GET` (`?personId=`), `POST api/Account` · `GET`, `PUT`, `DELETE api/Account/{id}` · `GET api/Account/{id}/notes` · `POST api/Account/{id}/recalculate-balance` |
| Notas (movimientos) | `GET` (`?accountId=`), `POST api/Note` · `GET`, `PUT`, `DELETE api/Note/{id}` |
| Transferencias | `POST api/Transfer`. Se corrigen y eliminan con cualquiera de sus notas |
| Categorías | `GET`, `POST api/Category` · `PUT`, `DELETE api/Category/{id}` · `POST api/Category/{id}/activate`, `/deactivate` |
| Conceptos | `GET` (`?categoryId=`), `POST api/Concept` · `PUT`, `DELETE api/Concept/{id}` · `POST api/Concept/{id}/activate`, `/deactivate` |
| Entidades financieras | `GET api/FinancialInstitution` |
| Tarjeta de crédito | `GET`, `PUT`, `DELETE api/Account/{id}/card` |
| Compras con tarjeta | `GET api/Account/{id}/purchases` · `POST api/Purchase` · `PUT api/Purchase/{id}`. Se eliminan como una nota |
| Extractos de la tarjeta | `GET api/Account/{id}/statement` (`?date=`) · `POST api/Account/{id}/statement/interest` |

## 2. Convenciones

- Los nombres de los campos están en inglés, en camelCase. Las fechas son `YYYY-MM-DD`, los importes tienen 2 decimales y los enums viajan como números.
- `null` significa que no hay valor. Un campo obligatorio que falta responde 400 y el mensaje lo nombra.
- Un `POST` que crea responde 201 y un `DELETE` responde 204. En un `PUT`, el id de la ruta prevalece sobre el del cuerpo.

## 3. Errores

`ExceptionMiddleware` responde `{ "Message": "…", "Validations": ["…"] }`, en PascalCase. `Validations` solo viene con los errores de validación. Los mensajes están en español, porque los clientes se los muestran al usuario.

| Estado | Cuándo |
|--------|------|
| 400 | Los datos incumplen una regla |
| 401 | El token falta, caducó o no es válido, o falló el inicio de sesión |
| 404 | El registro no existe o es de otro usuario |
| 409 | El registro está en uso, el nombre ya existe o la operación no corresponde al tipo de la cuenta |
| 500 | Cualquier otra cosa, sin detalles |
