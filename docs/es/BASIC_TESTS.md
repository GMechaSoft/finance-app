# Pruebas manuales básicas

> Traducción de la versión original en [inglés](../BASIC_TESTS.md).

Ejecutadas el 2026-12-06 contra la aplicación levantada con `docker compose up -d --build` (web :4200, API :8080, PostgreSQL :5432). No forman parte de las pruebas automáticas.

## 1. Flujo de la API con `api-client` (prueba en vivo)

Comando, desde `finance-app-clients/packages/api-client`:

```bash
LIVE_API_URL=http://localhost:8080 npx vitest run src/smoke.live.spec.ts
```

Sin `LIVE_API_URL` la prueba se salta, así que `npm test` funciona sin conexión.

| # | Paso | Esperado | Resultado |
|---|------|----------|--------|
| 1 | Registrar un usuario nuevo (`POST api/User`) | 201 | Pasa |
| 2 | Iniciar sesión con el nombre de usuario (`POST api/Auth/login`) | JWT + perfil | Pasa |
| 3 | `GET api/User/me` | El mismo nombre de usuario | Pasa |
| 4 | Crear una persona | Persona con id | Pasa |
| 5 | Crear una cuenta de activo con saldo inicial 100 | `initialBalance` = 100 | Pasa |
| 6 | Nota débito de 500 | 400 → `ValidationError` | Pasa |
| 7 | Nota crédito de 50 y recalcular el saldo | `balance` = 150 | Pasa |
| 8 | Listar las notas de la cuenta | 1 nota | Pasa |
| 9 | Eliminar la cuenta que tiene notas | 409 → `ConflictError` | Pasa |

Desde el 2026-12-17 la prueba toma `financialInstitutionId` del catálogo (`GET api/FinancialInstitution`).

Desde el 2026-12-20 (HU-0027, ADR-0021) una cuenta no tiene saldo inicial: el paso 5 espera `balance` = 0 y la prueba registra los 100 como una nota crédito, así que el paso 8 lista 2 notas. Se corrió de nuevo esa fecha contra el API con base de datos en memoria: Pasa.

Desde el 2026-12-20 (ADR-0012, sección 4) esta prueba ya no existe: se fue con `finance-app-clients/`.

## 2. Web Angular (`finance-app-ui`, Playwright)

La única ruta es `/register`; `/` redirige a ella. `app.html` todavía contiene la plantilla inicial de Angular y el `<router-outlet />` está al final, así que el formulario aparece **debajo** de ese contenido (hay que desplazarse).

| # | Paso | Esperado | Resultado |
|---|------|----------|--------|
| 1 | Abrir `http://localhost:4200` | Redirige a `/register`, se ve el formulario, envío deshabilitado | Pasa |
| 2 | Escribir valores no válidos (`A1`, `ab`, `noemail`, `abc` / `xyz`) y salir de cada campo | Mensajes en línea del patrón del nombre, la longitud del nombre de usuario, el formato del email, la longitud y el patrón de la contraseña, y la no coincidencia | Pasa |
| 3 | Escribir valores válidos y enviar | `POST /api/user` → 201, mensaje de éxito, el botón vuelve a "Registrarse" | Falla antes del arreglo, **pasa** después |
| 4 | Enviar otra vez el mismo usuario | 409, se muestra el mensaje de error, botón habilitado otra vez | Pasa (después del arreglo) |

### Defecto encontrado y corregido: el formulario de registro se quedaba en "Registrando..."

La petición devolvía `201 Created`, pero el botón seguía en "Registrando..." y el mensaje de éxito nunca aparecía. Causa: `Register` es `OnPush` y la app no tiene detección de cambios con zone, y `isSubmitting`, `serverError` y `successMessage` eran campos normales que cambiaban dentro de los callbacks de `subscribe`, así que nada se volvía a pintar. Arreglo: ahora son signals (`register.ts`, `register.html`). Comprobado después de reconstruir el contenedor `finance.ui`.

Carencia conocida: el mensaje 409 que se ve es el texto de reserva del componente, porque lee `err.error.message` mientras la API envía `Message` en PascalCase; en un 400 espera un array mientras la API envía `{Message, Validations}`. No se cambia aquí.

La prueba 3 creó el usuario `pwtest1206` en la base local, y las pruebas 3 y 4 después del arreglo, `pwtest1206b`.

### 2026-12-17: cuentas y movimientos (HU-0010)

Ejecutadas con Playwright contra `ng serve` y la API sobre un PostgreSQL 17 desechable. La plantilla inicial y la carencia conocida que se describen arriba ya no existen.

| # | Paso | Esperado | Resultado |
|---|------|----------|--------|
| 1 | Abrir `/cuentas` sin sesión | Página de inicio de sesión; después vuelve a `/cuentas` | Pasa |
| 2 | Registrarse e iniciar sesión con una contraseña incorrecta y con la correcta | Mensaje de la API y después las cuentas | Pasa |
| 3 | Crear un titular y tres cuentas, dos con el mismo nombre | Saldo, entidad y tipo por titular; direcciones `ahorros-nomina` y `ahorros-nomina-2` | Pasa |
| 4 | Registrar movimientos en desorden de fechas | Listados del más reciente al más antiguo, saldo actualizado con centavos | Pasa |
| 5 | Débito mayor que el saldo | Se muestra la regla de la API y no se guarda nada | Pasa |
| 6 | Corregir y eliminar un movimiento | El saldo lo sigue | Pasa |
| 7 | Recalcular con un saldo correcto y con uno cambiado a mano en la base | "Ya coincide" / saldo restaurado, se muestra el anterior | Pasa |
| 8 | Eliminar una cuenta con movimientos | Mensaje de conflicto | Pasa |
| 9 | Renombrar una cuenta y cambiar su entidad | La lista muestra los dos cambios | Pasa |
| 10 | Buscar UUID en el texto y la dirección de cada página | Ninguno | Pasa |
| 11 | Pantalla de 390 px de ancho | Sin desbordamiento horizontal | Pasa |
| 12 | Salir y abrir `/titulares` | Página de inicio de sesión | Pasa |

### 2026-12-17: categorías y conceptos (HU-0003)

La misma preparación; la migración se ejecutó sobre una base que ya tenía movimientos.

| # | Paso | Esperado | Resultado |
|---|------|----------|--------|
| 1 | Registrarse y abrir `/categorias` | Las seis categorías iniciales | Pasa |
| 2 | Crear, renombrar y eliminar una categoría sin movimientos | La lista lo refleja | Pasa |
| 3 | Crear una categoría con un nombre usado, con otras mayúsculas | "Ya existe una categoría con ese nombre" | Pasa |
| 4 | Registrar un movimiento con categoría y concepto, y otro sin ellos | Se guardan los dos; el primero muestra "Servicios · Internet" | Pasa |
| 5 | Eliminar una categoría con movimientos | Se rechaza, solo se permite desactivarla | Pasa |
| 6 | Desactivarla y registrar otro movimiento | No se ofrece | Pasa |
| 7 | Corregir el importe del movimiento que la tiene | Conserva su categoría y su concepto | Pasa |
| 8 | Buscar UUID; pantalla de 390 px de ancho | Ninguno; sin desbordamiento horizontal | Pasa |

### 2026-12-17: transferencias (HU-0004)

La misma preparación. Ahorros con 1.000 y una tarjeta con una deuda de 300.

| # | Paso | Esperado | Resultado |
|---|------|----------|--------|
| 1 | Abrir "Transferir" | Solo las otras cuentas de la misma moneda | Pasa |
| 2 | Transferir más que el saldo | Se muestra la regla de la API y no se guarda nada | Pasa |
| 3 | Pagar 120,50 a la tarjeta | Ahorros 879,50, deuda 179,50; cada lado nombra al otro | Pasa |
| 4 | Corregirla a 200 desde la tarjeta | Tipo fijo; deuda 100, ahorros 800, las dos notas 200 | Pasa |
| 5 | Recalcular el saldo de ahorros | "Ya coincide" | Pasa |
| 6 | Eliminarla desde ahorros | Desaparecen las dos notas, saldos 1.000 y -300 | Pasa |
| 7 | Buscar UUID; pantalla de 390 px de ancho | Ninguno; sin desbordamiento horizontal | Pasa |

### 2026-12-17: datos de la tarjeta de crédito (HU-0005)

| Paso | Esperado | Resultado |
|------|----------|--------|
| Abrir "Tarjeta de crédito" desde una tarjeta sin datos | Formulario, con el día de la fecha de corte de la cuenta | OK |
| Guardar con 28 % como tasa mensual | Se rechaza con el rango permitido; el formulario se queda | OK |
| Guardar con 2 % MV y 30 % EA | 26,8242 % EA · 2 % MV y 30 % EA · 2,2104 % MV; cupo disponible 700.000 de 1.000.000 con una deuda de 300.000 | OK |
| Volver a la cuenta | Muestra el cupo disponible y la fecha del próximo corte | OK |
| `PUT` en una cuenta de ahorros (API) | 409 | OK |

### 2026-12-17: compras a cuotas (HU-0006)

Tarjeta que cierra el 15, con 2 % para compras y 2,210445 % para avances.

| Paso | Esperado | Resultado |
|------|----------|--------|
| Compra nueva: 1.200 el 2026-12-05 en 3 cuotas | Cuotas de 400; interés 8, 16 y 8; "1 de 3" facturada, saldo 800; el cupo disponible baja 1.200 | OK |
| Marcar "Es un avance en efectivo" | La tasa cambia a la de avances, y vuelve | OK |
| Avance de 1.200 a una cuota, con número de radicado (API) | Interés 8,84 | OK |
| Corregirlo a 6 cuotas | "1 de 6", 200 cada una, interés 68 | OK |
| Eliminar una compra | Desaparece y el cupo disponible vuelve | OK |
| Corregirla como movimiento de la cuenta | Tipo bloqueado, con un aviso; la API también rechaza un crédito o un comentario vacío | OK |

### 2026-12-17: extractos y pago (HU-0007)

Tarjeta que cierra el 15 y se paga hasta el 5, al 2 % mensual, con tres compras: 600 a 2 cuotas (2026-11-10), 1.200 a 3 (2026-12-05) y 90 a una (2026-12-16). Ejecutadas el 2026-12-17.

| Paso | Esperado | Resultado |
|------|----------|--------|
| "Ver extractos" | Extracto del 2026-12-15: cuota 1 de 3 (400 + 8, nueva) y 2 de 2 (300 + 6); total 714, 302 sin pagar de noviembre, pago hasta el 2027-01-05 | OK |
| "Registrar intereses" | El aviso desaparece y el saldo tiene un débito de 14 | OK |
| "Pagar" con 500 de los 1.016 propuestos | Avisa de que el pago es menor que el total: faltan 516 | OK |
| Pagar el resto | No queda nada; el extracto de noviembre también queda pagado | OK |
| "Corte siguiente" | Abierto: 90 (nueva) y cuota 2 de 3 (400 + 16), 506 | OK |
| Saldo de la tarjeta | -890: exactamente las cuotas sin facturar | OK |
| Intereses de un extracto abierto, o extracto de una cuenta de ahorros (API) | 409 | OK |

## 3. Sin cubrir

- Ninguna prueba automática llama al API por HTTP desde que se quitó la prueba en vivo.
- La web en el navegador de un teléfono (el único acceso móvil desde que se quitó la app móvil conectada, ADR-0012 sección 4) no se ha probado a mano.
