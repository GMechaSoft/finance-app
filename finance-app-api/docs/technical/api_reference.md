# API Reference - Finance

Every endpoint needs `Authorization: Bearer {token}` except registration and sign in. Swagger (`/swagger`, Development only) has the exact shape of each request and response.

## 1. Endpoints

| Resource | Endpoints |
|----------|-----------|
| Session | `POST api/Auth/login` |
| User | `POST api/User` (register), `GET api/User/me` |
| Persons | `GET`, `POST api/Person` · `GET`, `PUT`, `DELETE api/Person/{id}` · `GET api/Person/{id}/accounts` |
| Accounts | `GET` (`?personId=`), `POST api/Account` · `GET`, `PUT`, `DELETE api/Account/{id}` · `GET api/Account/{id}/notes` · `POST api/Account/{id}/recalculate-balance` |
| Notes (movements) | `GET` (`?accountId=`), `POST api/Note` · `GET`, `PUT`, `DELETE api/Note/{id}` |
| Transfers | `POST api/Transfer`. Corrected and deleted through either of its notes |
| Categories | `GET`, `POST api/Category` · `PUT`, `DELETE api/Category/{id}` · `POST api/Category/{id}/activate`, `/deactivate` |
| Concepts | `GET` (`?categoryId=`), `POST api/Concept` · `PUT`, `DELETE api/Concept/{id}` · `POST api/Concept/{id}/activate`, `/deactivate` |
| Financial institutions | `GET api/FinancialInstitution` |
| Credit card | `GET`, `PUT`, `DELETE api/Account/{id}/card` |
| Card purchases | `GET api/Account/{id}/purchases` · `POST api/Purchase` · `PUT api/Purchase/{id}`. Deleted as a note |
| Card statements | `GET api/Account/{id}/statement` (`?date=`) · `POST api/Account/{id}/statement/interest` |

## 2. Conventions

- Field names are in English, in camelCase. Dates are `YYYY-MM-DD`, amounts have 2 decimals and enums travel as numbers.
- `null` means that there is no value. A missing required field answers 400 and is named in the message.
- `POST` that creates answers 201, `DELETE` answers 204. In a `PUT`, the id of the route wins over the one of the body.

## 3. Errors

`ExceptionMiddleware` answers `{ "Message": "…", "Validations": ["…"] }`, in PascalCase. `Validations` only comes with validation errors. The messages are in Spanish, because clients show them to the user.

| Status | When |
|--------|------|
| 400 | The data breaks a rule |
| 401 | The token is missing, expired or not valid, or the sign in failed |
| 404 | The record does not exist or belongs to another user |
| 409 | The record is in use, the name is taken, or the operation does not fit the type of the account |
| 500 | Anything else, without details |
