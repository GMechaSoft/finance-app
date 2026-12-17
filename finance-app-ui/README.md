# FinanceAppWebUi

*[Versión en español](../docs/es/finance-app-ui/README.md)*

This project was generated using [Angular CLI](https://github.com/angular/angular-cli) version 22.0.6.

## Development server

To start a local development server, run:

```bash
ng serve
```

Once the server is running, open your browser and navigate to `http://localhost:4200/`. The application will automatically reload whenever you modify any of the source files.

Calls to `/api` go to the API on `http://localhost:8080` (`proxy.conf.json`), for example the one of `docker compose up -d`.

## Structure

| Folder (`src/app/`) | Content |
|---------------------|---------|
| `core/` | API contracts (`models.ts`), session, interceptor and guards, formatting, error messages, URL segments of the accounts (`slugs.ts`) |
| `services/` | One HTTP service per API resource |
| `features/` | Screens: `login`, `register`, `holders` (account holders), `accounts` (list, detail with movements, forms), `card` (credit card data, purchases, statements), `categories` |
| `testing/` | Data and DOM helpers of the specs; not part of the build |

The code is in English; the texts and the URLs that the user sees are in Spanish. Ids are never shown, not even in the address bar: an account is addressed by its name (`/cuentas/ahorros-nomina`). Business rules are not repeated here: the API applies them and the screens show its messages.

## Building

To build the project run:

```bash
ng build
```

This will compile your project and store the build artifacts in the `dist/` directory. By default, the production build optimizes your application for performance and speed.

## Running unit tests

To execute unit tests with the [Vitest](https://vitest.dev/) test runner, use the following command:

```bash
ng test
```

## Running end-to-end tests

For end-to-end (e2e) testing, run:

```bash
ng e2e
```

Angular CLI does not come with an end-to-end testing framework by default. You can choose one that suits your needs.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
