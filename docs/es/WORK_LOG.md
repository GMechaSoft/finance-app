# Bitácora del proyecto

> Traducción de la versión original en [inglés](../WORK_LOG.md).

Registro cronológico de avances, decisiones y pendientes. Las entradas más recientes van arriba.

Las entradas anteriores al paso al inglés (2026-12-17) conservan los nombres que tenía el código en su fecha. El [ADR-0019](adr/0019-english-code-spanish-texts.md) los relaciona con los actuales.

---

## 2026-12-28 — API en .NET 10

**Estado:** fusionada (#66, 2026-12-28).

- Los proyectos, las pruebas y las imágenes de Docker pasan de `net8.0` a `net10.0`.
- Paquetes en su última versión estable, excepto: la familia de Microsoft, EF Core y Npgsql siguen en 10.0 (la 11 exige .NET 11); `Microsoft.Data.SqlClient` sigue en 6.1.8, la versión con la que se construye EF Core 10; `xunit` sigue en v2 (v3 es otro paquete y una migración de las pruebas).
- Saltos de versión mayor: AutoMapper 17, MediatR 15, Swashbuckle 11 con Microsoft.OpenApi 3 (`Program.cs` adaptado), coverlet 10, Test SDK 18 y el ejecutor de xUnit 4.
- La actualización también elimina los cuatro avisos de gravedad alta que reportaba `dotnet list package --vulnerable`.
- `docker-compose.yml` desactiva el cifrado GSS en la conexión a PostgreSQL: Npgsql 10 lo intenta por defecto y la imagen de .NET 10 no trae la librería de Kerberos.
- Comprobado con la imagen nueva sobre una copia desechable de la base de pruebas: 28 consultas responden igual que la API en .NET 8, y funcionan las escrituras, el registro, las migraciones en una base vacía y Swagger. SQL Server y Dapper no se ejecutaron.
- Antes de fusionar: pasan 510 pruebas de la API y 114 de la web, y 18 recorridos en el navegador con un usuario nuevo en la instancia de pruebas construida desde la rama.

---

## 2026-12-28 — HU-0008, HU-0055 y HU-0059 terminadas

El autor revisó las tres historias en la instancia de pruebas (:4201), las aprobó y se cerraron sus issues.

### Cambios pedidos en la revisión

- #64 (HU-0008): desde la página de una cuenta se programa con esa cuenta ya elegida y bloqueada; la página de movimientos programados y la edición de un plan dejan libres las dos cuentas.
- #65 (HU-0055): cuando hay abonos a capital, la nota bajo la tabla de amortización dice que la última cuota difiere por ellos.
- #62: una rama se borra en GitHub y en el equipo cuando ya está integrada.

### Verificación

- Pasan 114 pruebas de la web y las de la API.
- Pruebas de interfaz en :4201: 34 casos desde las páginas de las cuentas, 30 desde la página de movimientos programados, y una compra a cuotas con la tarjeta abonada por adelantado, con los extractos de los meses siguientes.
- HU-0059, visto en la revisión: sin la casilla, un navegador que restaura sus pestañas al reabrirse restaura también `sessionStorage`, así que la sesión sigue; una pestaña nueva sí pide iniciar sesión.

### Pendiente

- La instancia personal todavía no tiene #64 ni #65.

---

## 2026-12-27 — Integración de lo pendiente, pruebas de la sesión recordada en el navegador y reconstrucción de la instancia personal

### Integrado en `main`

- En este orden, con *merge commit*: #58 (subir cada commit), #54 ([guía para reconstruir el historial](HISTORY_RECONSTRUCTION.md)), #60 (duración de la sesión en la instancia real), #53 (HU-0008), #56 (HU-0055) y #61 (HU-0059).
- #8, #55 y #59 pasaron a "In review"; sus issues siguen abiertos hasta que el autor los pruebe en :4201.

### Pruebas de interfaz de la HU-0059

En la instancia de pruebas con un navegador sin ventana, antes de integrar; pasaron 17 casos:

- La casilla está y viene sin marcar; el registro funciona. Sin marcarla: recargar mantiene la sesión; una pestaña nueva o un token vencido piden iniciar sesión.
- Marcándola: cookie `HttpOnly` que los scripts no leen; cerrar la pestaña o el navegador conserva la sesión; el token vencido se renueva, también con dos pestañas a la vez; `/login` lleva a las cuentas.
- "Salir" borra la cookie y el servidor rechaza la anterior; sin servidor avisa y no cierra; otra pestaña sale cuando vence su token.
- La sesión termina al cumplirse el tiempo máximo, y una cuenta desactivada no la renueva.

Los vencimientos se probaron con tiempos acortados, restaurados después; la cuenta se desactivó directamente en la base de pruebas. Sin probar: HTTPS y un navegador de teléfono. HU-0008 y HU-0055 no tuvieron pruebas de interfaz ese día.

### Instancias

- El autor ahora llama "personal" (:4200) a la instancia con datos reales y "de pruebas" (:4201) a la otra.
- La instancia personal se reconstruyó desde `main` tras un respaldo. Se aplicó `RememberedSessions`; el número de movimientos y los saldos de las cuentas no cambiaron.
- Pendiente: `AUTH_EXPIRE_TIMESPAN` en `.env.real` sigue en 7 días; con las sesiones recordadas puede volver a 1 h.

---

## 2026-12-26 — HU-0059: sesiones que guarda el navegador (ADR-0024), API y web

**Rama:** `feat/hu-0059-remember-session` (sobre `feat/prepayments`) · **Estado:** terminada (#61 fusionado el 2026-12-27, aprobada el 2026-12-28) · **Issue:** #59

### Decisiones

- El autor eligió una cookie segura con renovación en lugar de guardar el token en el almacenamiento local del navegador.
- La casilla viene sin marcar y la sesión guardada dura 7 días desde el inicio de sesión, el tiempo que el autor había pedido para el token.
- Las instancias de pruebas y real van por HTTP, así que allí la cookie no es `Secure`. Riesgo conocido, anotado en el ADR.

### Cambios

- `POST api/Auth/refresh` y `logout`, `rememberMe` en `login`. Migración `RememberedSessions` (PostgreSQL, una tabla).
- Web: "Mantener sesión iniciada" en la página de inicio de sesión, renovación en el interceptor y los guards; "Salir" termina la sesión en el servidor.
- nginx envía una `Content-Security-Policy`; el CSS crítico en línea queda desactivado para que la página no tenga manejadores en línea.
- Compose: nombre de la cookie por instancia, `AUTH_REMEMBERED_SESSION`, `AUTH_SECURE_COOKIE`.

### Verificación

- Pasan 510 tests de la API y 109 de la web.
- En la instancia de pruebas por su dirección de red: atributos de la cookie, rotación, la ventana de 30 s, la reutilización termina la sesión, cierre de sesión y, en un navegador: cerrarlo y volverlo a abrir conserva la sesión.
- Aprobada por el autor en :4201 (2026-12-28).

## 2026-12-22 — HU-0055: abonos a capital (ADR-0023), API y web

**Rama:** `feat/prepayments` (sobre `feat/hu-0008-scheduled-movements`) · **Estado:** terminada (#56 fusionado el 2026-12-27, aprobada el 2026-12-28) · **Issue:** #55

### Decisiones

- Una primera versión dejaba elegir la compra de tarjeta y qué reducir. El autor la corrigió: en la tarjeta no hay nada que elegir, lo que sobra de un pago siempre acorta las compras más antiguas; solo en créditos se elige. La historia se reescribió.

### Cambios

- Tarjeta: `CardLedger` aplica cada pago a lo facturado y luego a capital. Sin datos nuevos.
- Crédito: una nota crédito puede ser un abono extraordinario a capital, reduciendo el plazo o la cuota. Migración `Prepayments` (PostgreSQL, una columna).
- `GET api/Account/{id}/loan/prepayment/preview` y `POST api/Account/{id}/loan/prepayment`.
- Web: «Abonar a capital» en la página del crédito, comparando las dos opciones antes de guardar. Las compras de tarjeta muestran lo abonado y las cuotas que les quedan.
- `PurchaseDto.instalmentCount` conserva las cuotas del plan aunque los pagos lo acorten.
- Un extracto con interés registrado cobra ese valor en lugar del calculado (ADR-0018): se puede conservar la cifra del banco sin que quede nada pendiente en falso. La página del extracto muestra las dos cuando difieren.

### Verificación

- Pasan 489 tests de la API y 107 de la web. Prueba en la instancia de pruebas (PostgreSQL, migración aplicada): pago de tarjeta por encima de lo facturado, abono a crédito con menor cuota, conflictos.
- Aprobada por el autor en :4201 (2026-12-28).

---

## 2026-12-21 — HU-0008: movimientos programados (ADR-0022), API y web

**Rama:** `feat/hu-0008-scheduled-movements` · **Estado:** terminada (#53 fusionado el 2026-12-27, aprobada el 2026-12-28) · **Issue:** #8

### Decisiones

[ADR-0022](adr/0022-scheduled-and-done-movements.md) aceptado tras revisarlo con el usuario:

- Los movimientos programados viven en su propia tabla (`ScheduledMovement`), no en `Note`. Los movimientos siguen siendo "lo que pasó" y ADR-0021 no cambia: ningún saldo, recálculo, extracto ni cuota tiene que filtrar planes.
- La acción define el estado: "Nuevo movimiento" guarda un movimiento efectuado, como hoy, y "Programar movimiento" guarda un plan. Los formularios y endpoints actuales de movimientos no cambian. Un plan se crea desde la página de una cuenta (con esa cuenta ya puesta) o desde la página de movimientos programados.
- Las cuentas de un plan son opcionales y pueden cambiar hasta que se efectúa; marcarlo como efectuado las exige. Borrar una cuenta deja sin ella a un plan pendiente.
- Marcar un plan como efectuado crea el movimiento (o la transferencia) y marca el plan como efectuado con `NoteId`. El plan conserva su valor planeado y sus marcas para el resumen del mes (#12); el movimiento no sabe nada de planes. Un plan efectuado no se edita; borrar su movimiento lo reabre.
- Un plan es una ocurrencia de un mes. Lo que se repite (el arriendo) son movimientos recurrentes de #9, que generan un plan por mes.
- El total del extracto de una tarjeta se puede programar como transferencia hacia la tarjeta, sin origen.

### Cambios en el backlog

- #8 reescrita con estas decisiones (CA-01 a CA-12; las notas técnicas apuntan al ADR-0022).

### API

- Modelo, repositorio y servicio `ScheduledMovement`; `api/ScheduledMovement` (lista por mes, cuenta y estado; crear, cambiar, borrar, `POST {id}/done`). `NoteService.RegisterScheduledAsync` guarda el movimiento o la transferencia y marca el programado como efectuado en una sola unidad de trabajo; borrar el movimiento reabre el programado.
- `POST api/Account/{id}/statement/payment` programa una transferencia hacia la tarjeta por lo pendiente del extracto, sin origen.
- Migración `ScheduledMovements` (PostgreSQL): solo la tabla nueva. Sus llaves foráneas hacia cuentas son `NO ACTION` y `AccountService` las limpia antes de borrar una cuenta, porque SQL Server rechaza dos caminos `SET NULL` hacia `Accounts`.
- Una categoría o un concepto que usa un programado no se puede borrar (409).

### Web

- Página "Programados" (`/programados?mes=AAAA-MM`, en el menú): los programados del mes, pendientes y efectuados, con navegación por meses.
- Página de una cuenta: "Programar movimiento" junto a "Nuevo movimiento" y una sección "Programados" con los pendientes de la cuenta. Desde una tarjeta o un préstamo, el programado empieza como transferencia hacia ella sin origen.
- Formulario para efectuar: valor, fecha y cuentas reales (obligatorias). Un programado efectuado solo se puede borrar, y su movimiento se conserva.
- Página del extracto: "Programar pago".

### Verificación

- API: pasan 471 pruebas. Web: pasan 103 pruebas y el build sale limpio.
- Prueba manual contra una API en memoria: programado desde una tarjeta sin origen, efectuado desde ahorros con otro valor (se movió el saldo de la tarjeta), la página del mes lo muestra efectuado y borrar la transferencia lo reabre.
- Escrita la [HU-0008](stories/HU-0008.md).

### Siguiente

Hecho: el autor la aprobó en la instancia de pruebas (2026-12-28).

---

## 2026-12-21 — Decisiones del presupuesto mensual, limpieza del backlog y resultados de pruebas

**Estado:** solo registro, sin código. Lo siguiente: #8, empezando por su ADR.

### Revisión de lo que falta frente a la hoja personal

El usuario quiere pasar a la app lo que lleva en su hoja de cálculo, empezando por los movimientos de ingresos y egresos. Solo se usó su estructura, sin datos. Cada mes tiene una tabla de entradas y otra de salidas con fecha, categoría, marca de "mes vencido", método de pago (una cuenta, "deducido" o "mix"), observación, valor, marca de "estimar", valor estimado, marca de pagado y valor efectuado, más los totales del mes (movimiento, estimado, pagado).

- Se puede pasar hoy: cuentas (ahorros, billeteras digitales, efectivo, tarjetas), movimientos ya hechos con categoría y concepto, compras con tarjeta, y pagos de tarjeta o préstamo como transferencias.
- Falta: movimientos planeados que aún no se pagan (estimado contra pagado, #8), las deducciones de nómina, el resumen del mes y la importación en bloque (#18).

### Decisiones

- Un movimiento puede estar **programado** o **efectuado**. Lo programado no mueve ningún saldo. El valor real y la cuenta se ponen al marcarlo efectuado.
- **Estimado** es una marca aparte sobre el valor, no un estado.
- No hay objeto de nómina ni cuenta puente. El sueldo es un ingreso fijo programado que puede entrar en cualquier cuenta de ahorros. Cada deducción (salud, pensión, retención, aportes) es un gasto fijo normal en una cuenta, con la categoría "Deducciones".
- Los pagos de tarjeta y de préstamo pueden ser **transferencias programadas**: al efectuarse se guardan las dos notas juntas.
- No hay método de pago "mix": una compra pagada con varios medios son dos o más movimientos, uno por cada medio.
- Corrección de la decisión del 2026-12-20: lo que la app no tiene son informes hechos para la IA (esos los arma el agente por MCP, #39). Los resúmenes dentro de la app, como el del mes (#12), sí están permitidos.

### Cambios en el backlog

| Issue | Cambio |
|-------|--------|
| #8 | Reescrita: estados programado y efectuado, marca de estimado, transferencias programadas, extracto de la tarjeta como pago programado, "mes vencido", sin mix. Lo programado queda fuera del saldo, de "Recalcular saldo", de los extractos y de las cuotas. El resumen del mes pasó a #12 |
| #9 | Absorbe #17: sueldo, deducciones, prima y cesantías como recurrentes que generan movimientos programados |
| #17 | Cerrada, unida a #9 |
| #12 | Recibe el resumen del mes (real, programado, efectuado) y deja las transferencias fuera de entradas y salidas |
| #22 | Reescrita sobre los movimientos programados, las cuotas de la tarjeta y las tablas de los créditos |
| #39 | Ya no dice que la app no tiene informes; cada movimiento dice si está programado o efectuado |

### Bugs y pruebas manuales

- Bugs encontrados en la instancia de pruebas, todos en Backlog: #44 (una compra de una cuota recién registrada muestra saldo 0; el contenedor del API corre en UTC) y #45 ("notas contables" en un mensaje), prioridad media; #46 (nombre de campo crudo "FechaPrimeraCuota"), #47 (tono de "usted" en textos del crédito), #48 (punto decimal en los puntos de la tasa variable), #49 (la tasa del crédito aparece convertida a EA al editar), #50 (los puntos de la tasa variable no se validan en el formulario), #51 (un pago el día del corte aparece como "Saldo a favor"), sin prioridad todavía.
- Pasaron las pruebas manuales en :4201: HU-0025 (nombre de la opción de la tarjeta), HU-0029 (pagar o aumentar la deuda), HU-0014 (caso normal 94.560, centavos, primer periodo irregular 95.548, tasa variable, validaciones, cambio de tipo rechazado, quitar condiciones, eliminar un crédito, ruta equivocada, vista de teléfono y escritorio, persistencia) y el recorrido básico (inicio con usuario y con correo, salir, sin ids en las URL, tamaño de teléfono).

### Lo siguiente

La #8 necesita primero un ADR. Cambia "el saldo es la suma de las notas" (ADR-0021) por "la suma de las notas efectuadas", y debe decir cómo lo programado queda fuera de los extractos de la tarjeta (ADR-0018), de las cuotas (ADR-0017) y del recálculo del saldo, y cómo se guarda una transferencia programada.

---

## 2026-12-20 — Estado del backlog y decisiones del día

**Estado:** solo registro, sin código

### Historias

- #27 (HU-0027, sin saldo inicial) se mergeó en la PR #37, el autor la probó a mano en la instancia de pruebas (:4201), se cerró y pasó a "Done".
- Historias nuevas, todas en "Backlog":
  - #38 cuenta de origen o destino opcional en préstamos y tarjetas (prioridad media, épica "Créditos y deudas").
  - #39 servidor MCP de la app para asistentes de IA (media, "Integraciones").
  - #40 app móvil local con su propio servidor MCP (baja, épica nueva "App móvil").
  - #41 papelera para restaurar lo borrado (baja, "Integraciones").
  - #43 pruebas de integración del API en agentes de Azure DevOps (baja, "Herramientas").
- La PR #42 quita la app móvil conectada y los paquetes compartidos; mergeada en `main` el 2026-12-21.

### Decisiones

- Sin informes hechos para la IA en la app: el agente del usuario consulta los datos por MCP (#39) y arma su propio informe. Los resúmenes dentro de la app, como el resumen del mes (#12), sí están permitidos (corregido el 2026-12-21).
- Sin cliente móvil conectado: en el teléfono se usa la web desde el navegador (ADR-0012, sección 4).
- Sin paquetes TypeScript compartidos.
- La única app prevista es la local (#40): sin autenticación, con su propia base de datos local, las reglas de negocio en el dispositivo y nada compartido con el servidor.
- Las pruebas de integración se ejecutan en agentes de Azure DevOps (#43).

---

## 2026-12-20 — Se quitan la app móvil conectada y los paquetes compartidos

**Rama:** `chore/remove-connected-mobile-app` · **Estado:** mergeada en `main` (PR #42)

### Qué se hizo

- Se quitó `finance-app-clients/apps/mobile` (cliente Expo del API): la web ya funciona desde el navegador del teléfono, así que un cliente dedicado no compensa. Se modifica el ADR-0012 (sección 4): la única app móvil prevista es la local de #40.
- Después se quitó también el resto de `finance-app-clients/` (`packages/core`, `packages/api-client`, la prueba de límites): los paquetes existían para compartirse entre apps, y ninguna los va a compartir. La web nunca los usó.
- Los primeros commits de la rama corrigieron los errores de lint de la prueba en vivo (HU-0027) y quitaron `apps/mobile` de la prueba de límites y del lockfile; el último quita la carpeta.
- El README, CLAUDE.md, la skill `commit` y BASIC_TESTS ya no describen una app móvil ni paquetes compartidos.

### Verificación

- Antes de quitar la carpeta pasaban `npm run typecheck`, `npm test` y `npm run lint`, y la prueba en vivo pasaba contra el API con base de datos en memoria. No cambia nada del API ni de la web.

### Pendiente

- Ya ninguna prueba automática llama al API por HTTP (la prueba en vivo era la única). Conviene añadir pruebas de integración en `Finance.Api.XUnit` con `WebApplicationFactory` y base de datos en memoria.

---

## 2026-12-20 — HU-0027 reabierta: ninguna cuenta tiene saldo inicial

**Rama:** `fix/hu-0027-no-initial-balance` · **Estado:** mergeada en `main` (PR #37), cerrada tras la prueba manual · **Issue:** #27

### Qué se hizo

- Se reabrió la HU-0027: su primera versión solo cambió el nombre del saldo inicial a "Deuda actual". El problema de fondo era el saldo inicial suelto ([ADR-0021](adr/0021-balance-is-the-sum-of-notes.md)).
- API: desaparece `Account.InitialBalance`. Una cuenta nueva empieza en 0 y su saldo es siempre la suma de sus movimientos; `RecalculateBalance` deja esa suma. `CardStatement` ya no recibe la cuenta. La migración `DropInitialBalance` borra la columna sin convertirla en movimientos (su `Down` la reconstruye como saldo menos movimientos). Se quitan los mensajes `GreaterThanOrEqualTo` que quedaron sin uso.
- Web: el formulario de cuenta no pide saldo en ningún tipo y dice que la cuenta empieza en 0; el detalle ya no muestra "Saldo inicial".
- Móvil: sin el campo "Opening balance"; se quita `initialBalance` de `@finance/core`.
- El flujo de revisión queda escrito en la skill `commit` y en `CLAUDE.md`: una historia mergeada pasa a "In review" y solo se cierra tras la prueba manual del autor.

### Verificación

- Pasan 440 tests del API, 90 de la web y 22 del móvil; el build de producción web y el typecheck de los clientes están bien; sin warnings nuevos. La prueba en vivo del `api-client` pasa contra el API con base de datos en memoria. No se ejecutó nada sobre la base real.

### Pendiente

- Revisión manual de la historia en la instancia de pruebas (:4201).
- El "monto invertido" de una cuenta de inversión, como historia aparte.

---

## 2026-12-20 — HU-0014 (parte 1): condiciones del crédito y tabla de amortización

**Rama:** `feat/hu-0014-loan-schedule` · **Estado:** fusionada en `main` (PR #34) · **Issue:** #14

### Qué se hizo

- API: `Loan` (tabla 1:1 `Loans`, migración `Loans`) y `AmortizationSchedule`, calculada a partir de las condiciones (ADR-0020). Endpoints `api/Account/{id}/loan` (GET, PUT, DELETE) y `GET api/Account/{id}/loan/schedule`.
- Las tasas se pueden escribir como NMV (`RateType.NominalAnnual`) en todas partes, y cada `RateDto` devuelve EA, MV y NMV.
- Web: "Condiciones y cuotas" en una cuenta de préstamo, con el formulario, el resumen y la tabla.
- Historia: [HU-0014](stories/HU-0014.md).

### Verificación

- Pasan 446 pruebas del API (37 nuevas) y 94 de la web (5 nuevas); el build de producción está bien y la recompilación completa no tiene warnings nuevos. La cuota francesa y el primer periodo irregular se comprobaron con un cálculo aparte. Comprobado en un navegador contra el API con una base en memoria, a 600 y 1280 px: el error del día de pago, un primer periodo de 46 días por días reales y su tabla.

### Pendiente

- Siguientes partes de HU-0014: seguros y cargos (CA-10), pagos reales contra la tabla (CA-02), abonos extraordinarios (CA-03, CA-04), un crédito en curso (CA-11).

---

## 2026-12-17 — HU-0029: tipo de movimiento claro en los préstamos

**Rama:** `feat/hu-0029-loan-movements` · **Estado:** fusionada en `main` · **Issue:** #29

### Qué se hizo

- Solo la web. En un préstamo, "Nuevo movimiento" pregunta si es un pago (una transferencia desde una cuenta propia) o un aumento de la deuda, y dice qué hace cada uno. La lista nombra cada movimiento (pago, aumento de la deuda, desembolso), y al corregir uno no se ofrece débito o crédito.
- El formulario de pago de la tarjeta ahora paga cualquier deuda.
- Historia: [HU-0029](stories/HU-0029.md).

### Verificación

- Pasan 89 pruebas de la web (5 nuevas) y el build de producción está bien. Comprobado en un navegador contra la API con una base en memoria: un pago, un aumento y un desembolso anterior, con los dos saldos correctos.

---

## 2026-12-17 — Historias de créditos revisadas con un crédito real de cuota fija

**Estado:** issues actualizadas · **Issues:** #14 (reescrita y renombrada "Crédito con tabla de amortización"), #31 mora, #32 cambios de condiciones, #33 conciliación con el extracto del banco

### Qué se hizo

- Se revisó un crédito real de cuota fija (sistema francés) con sus extractos, solo para encontrar lo que les falta a las historias de créditos. Ninguno de sus datos va al repositorio ni a las issues: el repositorio es público.
- Faltantes en la #14: elegir el método de amortización; tasas escritas como NMV (nominal anual mes vencido); fecha de desembolso y primer periodo irregular; interés por días con la base pactada (30/360, días reales sobre la tasa mensual, días reales sobre la efectiva anual); seguros y otros cargos aparte de la cuota, fijos o por mil sobre el saldo, que cambian por fecha; un crédito que ya va en curso al registrarlo; tipo de crédito; tasa fija o variable; redondeo al peso.
- Historias que faltan: mora (tasa, días de atraso, cuotas vencidas, tope de usura), cambios de condiciones (tasa, plazo, cuota o saldo nuevos desde una fecha, con historial) y conciliación de cada extracto del banco con lo esperado.

### Notas de cálculo para la #14

- Cuota francesa: `C = P · i(1+i)^n / ((1+i)^n − 1)`, con `i` la tasa mensual. Una tasa NMV es la tasa mensual × 12.
- Primer periodo de `d` días cuyo interés se cobra en la primera cuota: `C = P · (1 + i·d/30) · (1+i)^(n−1) · i / ((1+i)^n − 1)`. Explica por qué la cuota de un banco queda por encima de la fórmula simple.
- Pagar antes o después de la fecha límite cambia cuánto de una cuota fija va a interés y cuánto a capital.
- Una cuota saltada por acuerdo cuyo interés se suma al capital sube las cuotas siguientes; no puede bajarlas. Una cuota menor después de un acuerdo así necesita otra explicación, que la historia de conciliación debe mostrar.

### Decisiones

- El método francés es el primero, no el único: el modelo debe admitir otros métodos sin cambiar los créditos guardados.
- No se incorpora ninguna regla de un banco en particular. Un acuerdo como pasar una cuota no pagada al final se registra como un cambio de condiciones, con las cifras que da el banco.
- Un abono extraordinario a capital deja elegir entre menos cuotas y una cuota menor, y muestra el interés total de las dos opciones antes de guardar (en Colombia, la Ley 1555 de 2012 da esa elección). Se distingue de pagar por adelantado las próximas cuotas, que no cambia el plan.
- Todavía no hay créditos en uso, así que el modelo de los préstamos puede cambiar sin migrar datos.

### Pendiente

- Cada una de #14, #31, #32 y #33 tiene una lista "para profundizar más adelante": métodos distintos del francés, un crédito en curso sin todo su historial, cómo cobra la mora cada banco, refinanciación, importar extractos. Se precisan cuando se construya la historia.

---

## 2026-12-17 — HU-0025: opción «Tarjeta de crédito» fácil de entender

**Rama:** `feat/hu-0025-card-option` · **Estado:** fusionada en `main` y con push · **Issue:** #25

### Qué se hizo

- Solo la web. La opción ahora es "Cupo, fechas y tasas", junto a un botón nuevo "Extractos" en el detalle de la cuenta. Una tarjeta sin datos muestra un aviso que dice para qué sirven, con "Completar datos de la tarjeta", en lugar de esos dos botones.
- Historia: [HU-0025](stories/HU-0025.md).

### Verificación

- Pasan 84 pruebas de la web (1 nueva) y el build de producción está bien. Comprobado en un navegador contra la API con una base en memoria: una tarjeta con datos y otra sin ellos.

---

## 2026-12-17 — HU-0006: tasa anual en las compras y cuotas junto a su movimiento

**Rama:** `feat/hu-0006-annual-rate-and-inline-instalments` · **Estado:** fusionada en `main` y con push · **Issue:** #6

### Qué se hizo

- La tasa de una compra o de un avance se puede escribir como anual o mensual. La API calcula la mensual y la guarda, como ya hacía con los datos de la tarjeta. `api/Purchase` recibe y devuelve `rate` en lugar de `monthlyRate`. Sin migración.
- Al cambiar el tipo en el formulario, una tasa que puso el formulario cambia a su equivalente; una que escribió el usuario se queda como está.
- "Cuotas" abre las cuotas debajo de su movimiento. Antes se abrían al final de toda la lista, fuera de la vista, y parecía que el botón no hacía nada. Un movimiento de una sola cuota ya no tiene el botón.

### Verificación

- Pasan 409 pruebas de la API (9 nuevas) y 83 de la web (3 nuevas), y el build de producción está bien.

---

## 2026-12-17 — HU-0027: diferencia entre saldo inicial y cupo al crear una tarjeta

**Rama:** `feat/hu-0027-initial-balance-vs-limit` · **Estado:** fusionada en `main` y con push · **Issue:** #27

### Qué se hizo

- Solo la web. Una tarjeta nueva pide la "Deuda actual", que se escribe en positivo y se guarda como saldo negativo, y dice que el cupo no va ahí. El saldo a favor necesita su propia casilla. Al crearla, la app abre los datos de la tarjeta. Un préstamo pide su deuda de la misma forma, sin esa casilla. Los demás tipos de cuenta conservan "Saldo inicial".
- Historia: [HU-0027](stories/HU-0027.md).

### Verificación

- Pasan 80 pruebas de la web (6 nuevas) y el build de producción no tiene advertencias. Comprobado en un navegador contra la API con una base temporal vacía: deuda, saldo a favor, cero, dos tarjetas con el mismo nombre y un préstamo.

### Pendiente

- Decidir si el saldo inicial se puede corregir después de crear la cuenta.

---

## 2026-12-17 — HU-0023: tipo de movimiento claro en la tarjeta de crédito

**Rama:** `feat/hu-0023-card-movements` · **Estado:** fusionada en `main` y con push · **Issue:** #23

### Qué se hizo

- Solo la web. En una tarjeta, "Nuevo movimiento" pregunta qué es (compra, avance, pago o devolución) y dice qué hace cada uno a la deuda. Una compra y un avance abren el formulario de compra; un pago, la transferencia desde una cuenta propia; una devolución, un crédito sin elegir el tipo.
- Una lista por tarjeta. La lista "Compras y avances" de la página de la tarjeta desaparece; los movimientos de la cuenta muestran el tipo de cada uno, y las cuotas, el saldo y el interés de cada compra. Un solo "Corregir": cambia cuotas y tasa en compras y avances.
- En pantallas estrechas toda tabla de movimientos apila sus filas, así que los botones nunca quedan cortados; el formulario se abre a la vista y nombra el movimiento que corrige.
- Historia: [HU-0023](stories/HU-0023.md).

### Decisiones

| Tema | Decisión |
|-------|----------|
| Tipo de un movimiento | No se guarda. Se deduce: un débito fuera de las compras es interés, un crédito fuera de una transferencia es una devolución. Una devolución sigue contando como pago en el extracto (ADR-0018) |
| Filas apiladas | En las tablas de todas las cuentas, no solo las tarjetas: los botones cortados pasaban también ahí |

### Verificación

- Pasan 74 pruebas de la web (las 3 de la lista de compras pasaron al detalle de la cuenta, con 10 nuevas) y el build de producción no tiene advertencias. Comprobado en un navegador sobre una copia de los datos reales a 800 y 1280 px: nada queda cortado, el formulario se abre a la vista, la compra toma su tasa y sus cuotas. La base real no se tocó.

### Pendiente

- La #27 (deuda actual frente al cupo al crear una tarjeta), la #25 y la #28 parten de esta lista.
- Una devolución como tipo propio, si el extracto debe distinguirla de un pago.

---

## 2026-12-17 — Instancia separada para los datos reales

**Rama:** `refactor/english-codebase` · **Estado:** con commit

- `docker-compose.real.yml` ejecuta una segunda instancia (proyecto `finance-real`) con su propia base, secretos, etiquetas de imagen y el volumen externo `finance-real-pgdata`. Solo publica la web (4200). La instancia de pruebas conserva su volumen y pasa al 4201.
- Dos instancias a la vez en lugar de una base que se intercambia: con un cambio, la misma dirección mostraría datos reales o de prueba según el día. Los comandos `docker compose` sin más, incluido `down -v`, solo llegan a la de pruebas.
- `scripts/real-db.sh` hace y restaura copias. Comprobado: los datos sobreviven a un contenedor detenido a la fuerza y a `down -v`, y una copia se restaura.

---

## 2026-12-17 — Código, contrato y base de datos en inglés

**Rama:** `refactor/english-codebase` (desde `feat/cuentas-web-y-catalogo`) · **Estado:** terminado, fusionado a `main` · **ADR:** [0019](adr/0019-english-code-spanish-texts.md)

### Qué se hizo

- API: identificadores, archivos, comentarios, rutas y JSON en inglés. Los mensajes para el usuario siguen en español.
- Base de datos: la migración `RenameToEnglish` renombra 8 tablas con sus columnas, claves, restricciones e índices. Conserva los datos y se puede revertir.
- Web y móvil: código, archivos, selectores y clases CSS en inglés, sobre el contrato nuevo. Los textos no cambian.
- Documentación: esta bitácora era `BITACORA.md`. Originales en inglés y traducciones al español en `docs/es/`. Las historias que solo eran issues de GitHub y ya están construidas (HU-0003 a HU-0007, HU-0010 y HU-0011) están ahora en `docs/stories/`.
- El README, la referencia de la API y la guía de desarrollo describían un estado anterior del proyecto. Se corrigieron.

### Decisiones

| Tema | Decisión |
|-------|----------|
| Migración | Escrita a mano. EF Core interpretó los cambios de nombre como borrar y crear, lo que habría eliminado los datos |
| `EntidadFinanciera` | `FinancialInstitution`: "entity" ya designa las clases de persistencia |
| URL de la web | En español (`/cuentas/ahorros-nomina/tarjeta`): el usuario las ve |
| Nombres de los campos en los mensajes | Del recurso nuevo `FieldLabels`. Los mensajes usaban `nameof`, así que habrían dicho "Name" o "Balance" en medio de una frase en español |
| Nombres sembrados ("Otra entidad", "Hogar") | En español: los lee el usuario |

### Qué se rompe

- Cualquier cliente del contrato anterior: cambiaron las rutas, los parámetros, los campos y `Mensaje` (ahora `Message`).
- Cualquier SQL escrito a mano con los nombres de tabla anteriores.

### Verificación

- Pasan 400 pruebas de la API, 66 de la web y 61 de los clientes.
- Migración en PostgreSQL 17: el esquema migrado es igual al del modelo, al revertirla se recupera el original, y la API nueva sirve los datos creados con la vieja.
- La API vieja y la nueva, sobre copias de la misma base, dieron las mismas 48 respuestas (de 200 a 409) una vez traducidos los nombres. Los mensajes solo cambian en dos campos del registro, que ahora dicen "Nombre" y "NombreUsuario" en lugar de "Name" y "UserName", y en el texto del 404, que la web no muestra.
- Web: se compararon los textos visibles antes y después (345, todos iguales), y los flujos principales se recorrieron con Playwright contra la API nueva. Prueba en vivo del cliente.

### Defectos encontrados y corregidos por el camino

- El output `cambio` de las compras de la tarjeta pasó a `change`, el nombre de un evento nativo que se propaga, así que la tarjeta se leía dos veces. Ahora es `changed`.

### Pendiente

- La app móvil tiene sus textos en inglés; la web los tiene en español.
- SQL Server sigue sin migraciones.

---

## 2026-12-17 — HU-0007: extracto y pago de la tarjeta

**Rama:** `feat/cuentas-web-y-catalogo` · **Estado:** con commit · **Issue:** #7 · **ADR:** [0018](adr/0018-card-statements.md)

### Qué se hizo

- API: `GET api/Cuenta/{id}/extracto?fecha=` y `POST api/Cuenta/{id}/extracto/intereses`. Migración `InteresesDelExtracto` (una columna anulable y un índice único).
- Web: `/cuentas/:name/extracto`, con el extracto anterior y el siguiente, el pago (una transferencia a la tarjeta) y los intereses.

### Puntos ambiguos

| Punto | Se tomó |
|-------|-------|
| "Al cerrar un corte… pasan al siguiente" | No hay proceso de cierre: cada cuota tiene su fecha |
| "Pago registrado" | Cualquier crédito de la tarjeta después del día de corte, primero la deuda más antigua |
| Deuda de extractos anteriores y deuda inicial | Se muestran aparte; cuentan en lo que queda por pagar, pero no en el total del mes |
| Intereses y saldo de la tarjeta | Se cargan con un botón, como un débito por extracto |
| Presupuesto (CA-03) | La HU-0008 todavía no existe. El extracto ya da el importe y la fecha que necesitará |

### Defecto encontrado y corregido

Un extracto pagado tarde, después de cerrar el siguiente, quedaba vencido para siempre, porque solo contaban los pagos de su propio periodo. Ahora un pago salda primero el extracto más antiguo (`Pagado_WhenPaidLateInTheNextPeriod…`).

### Verificación

- Pasan 400 pruebas de la API, 66 de la web y 61 de los clientes. Comprobación en vivo sobre PostgreSQL, prueba en vivo del cliente y las pantallas con Playwright (`BASIC_TESTS.md`, sección 2).

### Dónde se detuvo el trabajo

La épica de tarjeta de crédito (HU-0005, HU-0006, HU-0007) está completa y con commit en `feat/cuentas-web-y-catalogo`, sin push. Los issues siguen abiertos.

### Pendiente

- El enlace entre extracto y presupuesto, con la HU-0008.
- Móvil: datos de la tarjeta, compras y extractos.
- SQL Server sigue sin migraciones.

---

## 2026-12-17 — HU-0006: compras a cuotas y avances

**Rama:** `feat/cuentas-web-y-catalogo` · **Estado:** con commit · **Issue:** #6 · **ADR:** [0017](adr/0017-card-purchases-and-instalments.md)

### Qué se hizo

- API: `GET api/Cuenta/{id}/compras`, `POST` y `PUT api/Compra`. Una compra es una nota débito con un plan de cuotas. Migración `ComprasACuotas` (columnas anulables, no toca las notas existentes). `NotaContableDto` tiene `numeroCuotas`.
- Web: las compras en la página de la tarjeta, con las cuotas de cada una; los campos de categoría y concepto son ahora un componente que comparten los dos formularios.
- Móvil: una compra se marca como tal y su tipo no se puede cambiar.

### Puntos ambiguos

| Punto | Se tomó |
|-------|-------|
| Días del mes para el interés proporcional | 30 (mes comercial) |
| Saldo al que se aplica la tasa mensual | Lo que estaba pendiente antes de la cuota que se factura |
| Valor no divisible entre las cuotas | Se redondea hacia abajo; la última se lleva el resto |
| Compra el día de corte | Se factura ese mismo día, sin interés en la primera cuota |
| Débitos ya registrados en una tarjeta | Una cuota sin interés; se pueden diferir después |
| "Cuotas ya facturadas" | Las de los cortes que cerraron antes de hoy |

### Verificación

- Pasan 380 pruebas de la API, 56 de la web y 61 de los clientes. Comprobación en vivo sobre PostgreSQL y las pantallas con Playwright (`BASIC_TESTS.md`, sección 2).

### Pendiente

- Móvil: registrar compras. Sus pantallas solo se han comprobado con el compilador, no en un dispositivo.

---

## 2026-12-17 — HU-0005: datos de la tarjeta de crédito

**Rama:** `feat/cuentas-web-y-catalogo` · **Estado:** con commit · **Issue:** #5 · **ADR:** [0016](adr/0016-credit-card-data.md)

### Qué se hizo

- API: `GET`/`PUT`/`DELETE api/Cuenta/{id}/tarjeta`. Migración `TarjetasDeCredito` (solo una tabla nueva).
- Web: `/cuentas/:name/tarjeta` con los datos, las dos formas de cada tasa y el cupo disponible; el detalle de la cuenta también muestra el cupo.

### Puntos ambiguos

| Punto | Se tomó |
|-------|-------|
| ¿Son obligatorios los datos en una tarjeta? | No: las tarjetas que ya existen dejarían de ser válidas |
| Días 29 a 31 en un mes corto | El último día del mes |
| "Límite de pago" | Un día del mes, como el de corte: el primero después de cerrar el corte |
| Saldo a favor | No aumenta el cupo disponible |
| `CuentaContable.FechaCorte` | Se conserva; una tarjeta con datos usa `DiaCorte` |

### Verificación

- Pasan 352 pruebas de la API y 53 de la web. Comprobación en vivo sobre PostgreSQL y la pantalla con Playwright (`BASIC_TESTS.md`, sección 2).

### Pendiente

- El móvil no muestra los datos de la tarjeta. Tampoco los pierde: tienen su propio endpoint.

---

## 2026-12-17 — HU-0004: transferencias entre cuentas propias

**Rama:** `feat/cuentas-web-y-catalogo` · **Estado:** con commit · **Issue:** #4 · **ADR:** [0015](adr/0015-transfers-between-accounts.md)

### Qué se hizo

- API: `POST api/Transferencia` crea las dos notas enlazadas; corregir o eliminar cualquiera de ellas (`api/Nota/{id}`) cambia las dos y los dos saldos. Migración `Transferencias`.
- Web: "Transferir" en el detalle de la cuenta; la lista nombra la otra cuenta.
- Móvil: pantalla de transferencia, y las notas de una transferencia marcadas como tales.

### Puntos ambiguos

| Punto | Se tomó |
|-------|-------|
| Qué abarca "corregir una afecta a ambas" | Valor, fecha y comentario. La categoría y el concepto son de cada nota |
| Cambiar el tipo de un lado | Se rechaza: dejaría de ser una transferencia. Se elimina y se hace la contraria |
| Cuentas en monedas distintas | Se rechaza: el CA-01 pide el mismo valor |
| Categoría de una transferencia | Ninguna al crearla; se puede añadir corrigiendo una nota |

### Verificación

- Pasan 322 pruebas de la API, 48 de la web y 61 de los clientes.
- Migración aplicada en una base PostgreSQL con notas. Prueba en vivo del cliente, con el pago de una tarjeta y su eliminación.
- Pantallas web con Playwright (`BASIC_TESTS.md`, sección 2).

### Dónde se detuvo el trabajo

Las cuatro historias de la sesión (HU-0011, HU-0010, HU-0003, HU-0004) están completas y con commit en `feat/cuentas-web-y-catalogo`, sin push. Los issues siguen abiertos.

### Pendiente

- Ejecutar las pantallas móviles en un emulador o dispositivo.
- SQL Server sigue sin migraciones.

---

## 2026-12-17 — HU-0003: categorías y conceptos

**Rama:** `feat/cuentas-web-y-catalogo` · **Estado:** con commit · **Issue:** #3 · **ADR:** [0014](adr/0014-categories-and-concepts.md)

### Qué se hizo

- API: `api/Categoria` y `api/Concepto` (listar, crear, renombrar, `activar`/`desactivar`, eliminar); `categoriaId` y `conceptoId` opcionales en las notas; seis categorías iniciales al registrarse. Migración `CategoriasYConceptos` (las columnas nuevas son anulables, no toca las notas existentes).
- Web: pantalla `/categorias`; categoría y concepto en el formulario de movimiento y en la lista de movimientos.
- Móvil: categoría y concepto en el formulario de nota y en el detalle de la cuenta. Tenía que enviarlos: un `PUT` sin ellos habría borrado lo elegido en la web.

### Puntos ambiguos

| Punto | Se tomó |
|-------|-------|
| ¿Puede una nota tener categoría sin concepto? | Sí. Los dos son opcionales, y las categorías iniciales no tienen conceptos |
| El CA-03 habla de categorías; ¿y los conceptos? | La misma regla: con notas, solo se desactivan |
| Eliminar una categoría sin notas que tiene conceptos | Sus conceptos se eliminan con ella |
| Usuarios registrados antes | No reciben el conjunto inicial (el CA-04 dice "al registrarme") |

### Verificación

- Pasan 311 pruebas de la API, 46 de la web y 60 de los clientes.
- Migración aplicada en una base PostgreSQL con notas: se conservan, sin categoría. Prueba en vivo del cliente contra esa API.
- Pantallas web con Playwright (`BASIC_TESTS.md`, sección 2).

### Pendiente

- Móvil: una pantalla para manejar las categorías. Las pantallas móviles solo se han comprobado con el compilador, no en un dispositivo.

---

## 2026-12-17 — HU-0010: pantallas web de cuentas y movimientos

**Rama:** `feat/cuentas-web-y-catalogo` · **Estado:** con commit · **Issue:** #10

### Decisiones

| Tema | Decisión |
|-------|----------|
| Pantallas | `/login`, `/register`, `/cuentas` (cuentas con saldo, por titular), `/cuentas/:name` (detalle, movimientos del más reciente al más antiguo, formularios, recalcular), `/nueva-cuenta`, `/titulares`. La página inicial de Angular desapareció |
| Ids (CA-03) | Tampoco aparecen en la barra de direcciones, que el usuario ve: una cuenta se señala por su nombre (`slugsDeCuentas`). Los nombres iguales llevan un sufijo en orden de creación. El coste: el detalle lee primero la lista de cuentas, y renombrar una cuenta cambia su dirección |
| Sesión | Token en `sessionStorage`: sobrevive a una recarga y termina con la pestaña. Un 401 en una llamada con token, o un token caducado, lleva al inicio de sesión y después vuelve a la página |
| Movimientos | Se corrigen y se crean en la página de detalle, sin dirección propia |
| Entidad financiera | `<select>` agrupado por tipo, obligatorio, sin nada preseleccionado. Completa el CA-03 de la HU-0011 |
| Errores | Se muestran los mensajes de la API (`Mensaje`, `Validations`), salvo el 404, cuyo texto lleva el id |
| Importes | Siempre con dos decimales: `Intl` redondea el COP a pesos enteros por defecto |
| Registro | Ahora muestra los mensajes de la API (carencia conocida en `BASIC_TESTS.md`), pide una contraseña de 10–20 caracteres como la API (decía 8) y termina en el inicio de sesión |

### Verificación

- Pasan 38 pruebas unitarias (`npx ng test --watch=false`); build de producción sin advertencias.
- Playwright contra la API sobre PostgreSQL: ver `BASIC_TESTS.md`, sección 2.

### Pendiente

- La lista no suma los saldos: las cuentas pueden tener monedas distintas.
- Los movimientos no se paginan (la API tampoco lo hace).

---

## 2026-12-17 — HU-0011: catálogo de entidades financieras

**Rama:** `feat/cuentas-web-y-catalogo` · **Estado:** con commit · **Issue:** #11

### Decisiones

Ver [ADR-0013](adr/0013-financial-institutions-catalog.md).

| Tema | Decisión |
|-------|----------|
| Catálogo | Global y de solo lectura: 16 bancos, 5 billeteras digitales, efectivo y "Otra entidad", sembrados con ids fijos. `GET api/EntidadFinanciera` |
| Cuentas | `IdEntidadFinanciera` es ahora una clave foránea. Un id que no está en el catálogo responde 404 (al crear, o al actualizar cuando cambia) |
| Migración | `CatalogoDeEntidadesFinancieras`: las cuentas con un id desconocido pasan a "Otra entidad", que conserva el id que enviaba la app móvil |
| Nombre | Los clientes lo sacan del catálogo; el DTO de la cuenta no cambia |
| InMemory | El arranque llama a `EnsureCreated`; si no, el catálogo estaría vacío |

### Construido

- API: modelo, puerto y repositorio de solo lectura, servicio, consulta, controlador, migración. Clientes: `EntidadFinanciera` en `core`, su repositorio en `api-client` y, en la app móvil, la lista en el formulario de cuenta (obligatoria, sin nada preseleccionado) y el nombre en el detalle de la cuenta.

### Verificación

- Pasan 285 pruebas .NET (Domain 133, Data.EfCore 68, Application 32, Api 52). Clientes: typecheck, lint y 59 pruebas correctas.
- Migración ejecutada en un PostgreSQL 17 desechable con dos cuentas antiguas (el id de relleno y uno inventado): las dos terminan como "Otra entidad".
- `smoke.live.spec.ts`, que ahora usa el catálogo, pasa contra la API sobre PostgreSQL y sobre InMemory.

### Pendiente

- ~~CA-03, web: el formulario de cuenta de Angular llega con la HU-0010.~~ → hecho, entrada de arriba.
- Las pantallas móviles se comprobaron con el compilador, no en un dispositivo.

---

## 2026-12-11 — CORS solo permite los orígenes configurados

**Rama:** `main` · **Estado:** con commit

### Contexto

`AddPosBuildWebApiCorsPolicies` llamaba a `UseCors` con `AllowAnyOrigin` y después a un `UseCors(name)` por política. El primer middleware de CORS responde a todos los preflight, así que cualquier sitio podía llamar a la API desde un navegador (`Access-Control-Allow-Origin: *`) y las políticas configuradas nunca se aplicaban.

### Decisiones

| Tema | Decisión |
|-------|----------|
| Pipeline | Un solo `UseCors()`; `OriginCorsPolicyProvider` elige la política cuyo origen coincide con el `Origin` de la petición. Otro origen no recibe cabeceras CORS y el navegador lo bloquea. Sin `AllowCors` no se permite ninguna llamada de otro origen (la web pasa por el proxy de su nginx o de su servidor de desarrollo, mismo origen) |
| Política | Origen exacto (un `*` en `AllowCors:{i}:Origin` detiene el arranque con `ConfigurationException`), los métodos configurados o cualquiera, cualquier cabecera. Sin `AllowCredentials`: los clientes envían el JWT en `Authorization`, no en cookies |
| Arranque | Las políticas se construyen al registrar los servicios, así que una entrada incorrecta falla al arrancar |
| Nombres | `Sdk/Settings/CorsOptions` pasa a `CorsPolicySettings`: ASP.NET Core tiene su propio `CorsOptions` en `Microsoft.AspNetCore.Cors.Infrastructure`, y el choque obligaba a usar un alias. Las claves de configuración no cambian (el enlace usa la propiedad `AllowCors`) |

### Verificación

- Pasan 277 pruebas; `CorsPolicyTests` ejecuta el middleware real: origen permitido → 204 con sus cabeceras, origen desconocido o sin política → sin `Access-Control-Allow-Origin`, solo se listan los métodos configurados, comodín u origen ausente → `ConfigurationException`.
- Docker: preflight desde `http://localhost:4200` → 204 con `Access-Control-Allow-Origin: http://localhost:4200`; desde `https://evil.example` → sin cabeceras CORS (401 de la política de respaldo).

---

## 2026-12-10 — La configuración deja en `null` las claves sin configurar

**Rama:** `main` · **Estado:** con commit

### Decisiones

| Tema | Decisión |
|-------|----------|
| Clases | `AppSettings`, `AuthOptions`, `CorsOptions` y `DbConnection` no tienen valores por defecto en el constructor: una clave sin configurar queda en `null` (la misma regla que la entrada sobre `null` del 2026-12-10) |
| Lectura | El código que necesita un ajuste lo lee con `RequiredSetting.Get` (un texto en blanco cuenta como ausente), `AppSettings.GetMainConnection` o `GetAuthOptions`, que lanzan `ConfigurationException` con el nombre de la clave: `Setting 'AuthOptions:Issuer' is required.` |
| JWT | `JwtTokenProvider` valida una vez el emisor, la audiencia, la duración y la clave de firma, y guarda los valores validados; desaparece `SigningKey ?? string.Empty` |
| CORS | Las políticas se comprueban al arrancar, fuera del callback perezoso de `AddCors` (que solo se ejecuta en la primera petición), y se registran por `Name`: se registraban por `Origin` y se aplicaban por `Name`, así que nunca se encontraba la política. Sin sección `AllowCors` no hay políticas |
| Migraciones | Se ejecutan en la conexión principal (`MainDbConnectionName`) y no en la primera entrada de `DbConnections` |

### Verificación

- `dotnet test`: pasan 270 (nuevas `AppSettingsTests`, `JwtTokenProviderTests` con opciones nulas).
- Docker: la API arranca con la configuración de compose y el preflight de CORS responde 204; `docker compose run` con `AuthOptions__Issuer` o `MainDbConnectionName` vacíos se detiene con una `ConfigurationException` que nombra la clave.

### Pendiente

- ~~`AddPosBuildWebApiCorsPolicies` llama primero a `UseCors` con `AllowAnyOrigin`~~: corregido, ver la entrada de CORS de arriba.
- `AuthOptions.Roles` no se usa (no hay roles, ADR-0008); se podría quitar.

---

## 2026-12-10 — `null` significa "sin valor"

**Rama:** `main` · **Estado:** con commit

### Decisiones

| Tema | Decisión |
|-------|----------|
| Ausencia | `null` es la única forma de decir "sin valor", en peticiones, modelos, base de datos y respuestas. Sin `""`/`Guid.Empty`/`0` por defecto para silenciar `CS8618` |
| Entrada | Los records `Datos<Model>` (que heredan los comandos de crear y actualizar), `UsuarioDto` e `IniciarSesionCommand` tienen todos los campos anulables. Los validadores informan de los campos que faltan; el dominio los valida otra vez (`DatoRequerido`) |
| Salida | Los `<Model>Dto` son records sellados aparte: `required` para lo que siempre está, `T?` para lo opcional |
| Dominio | Los constructores de creación y `Actualizar` reciben parámetros anulables. El texto opcional se guarda como `null`; una entrada en blanco pasa a `null` (`TrimToNull`). `Validated.Required` lee los valores validados sin `!` |
| Base de datos | Migración `OpcionalesComoNull`: `Personas.SegundoNombre`/`SegundoApellido` y `CuentasContables.Observacion` pasan a ser anulables, y los `''` existentes pasan a NULL |

### Por qué

Un enum o un número que faltaba en una petición se convertía en silencio en un valor válido: una cuenta sin `moneda` se creaba en USD (valor 0 del enum), y `saldo` quedaba en 0. Ahora cada campo que falta es un 400 que lo nombra.

### Verificación

- `dotnet test`: pasan 261. Una recompilación completa ya no muestra `CS8618`.
- Contra Docker: la migración convirtió las filas existentes; una persona sin nombres opcionales devuelve `null` en ellos; una cuenta sin `tipo`/`moneda`/`saldo` devuelve 400 con los tres.
- `finance-app-clients`: `typecheck` y `test` correctos. Los modelos usan `string | null`; los formularios envían `null` en los campos opcionales en blanco (`textoOpcional`).

### Pendiente

- `Guid.Empty` sigue significando "todavía sin asignar" en los ids de los modelos antes de guardarse.

---

## 2026-12-10 — Documentación XML obligatoria en `src/`

**Rama:** `main` · **Estado:** con commit

### Decisiones

| Tema | Decisión |
|-------|----------|
| Regla | Todo tipo y miembro público de `src/` tiene un `/// <summary>` (en inglés, qué significa o qué garantiza), o `/// <inheritdoc />` cuando implementa o sobrescribe un miembro documentado |
| Aplicación | `Directory.Build.props` convierte `CS1591` en error en todos los proyectos salvo `*.XUnit`, que lo suprimen (siguen generando el archivo XML, ReferenceTrimmer lo necesita) |
| Código muerto | Eliminado en lugar de documentado: `Infrastructure/Constants.cs`, `Sdk/Settings/AuthResponse.cs` y `Sdk/Settings/Environments.cs` (nada los usaba). Las constantes de `MSSQLDbContextFactory` pasaron a ser privadas |

### Verificación

- Una recompilación completa no deja ningún `CS1591` (antes mostraba unas 290 advertencias); pasan 257 pruebas.

---

## 2026-12-10 — Pruebas de `ExceptionMiddleware`

**Rama:** `main` · **Estado:** con commit

### Construido

- `ExceptionMiddlewareTests` (10 pruebas en `Finance.Api.XUnit/Infrastructure`): cada tipo de excepción se traduce a su código de estado (validación → 400, `NotFoundException` → 404 aunque derive de `ValidationException`, `ConflictException` → 409, `UnauthorizedException` → 401, cualquier otra → 500), y un 500 nunca devuelve el mensaje de la excepción.
- `Finance.Infrastructure` expone sus miembros internos a `Finance.Api.XUnit` (`InternalsVisibleTo`); el proyecto de pruebas referencia él mismo el framework de ASP.NET Core, FluentValidation y `Logging.Abstractions`.

### Verificación

- Pasan 257 pruebas (Api 36).

---

## 2026-12-10 — pgAdmin en el archivo de compose

**Rama:** `main` · **Estado:** con commit

### Decisiones

| Tema | Decisión |
|-------|----------|
| Servicio | `finance.pgadmin` (`dpage/pgadmin4:9`) junto a PostgreSQL, en <http://localhost:5050>, publicado solo en `127.0.0.1` |
| Acceso | Modo escritorio: sin inicio de sesión en pgAdmin, por eso el puerto no se expone a la red |
| Servidor | "Finance (compose)" viene de `docker/pgadmin/servers.json`; el entrypoint rellena el usuario y escribe un pgpass con `POSTGRES_*` en cada arranque, así que se conecta sin pedir la contraseña |
| SQL Server | `docker-compose.mssql.yml` pone pgAdmin bajo un perfil que nadie activa, así que no arranca con SQL Server |

### Verificación

- `docker compose up -d`: pgAdmin arranca cuando la base está sana y abre la base `Finance` sin pedir contraseña.

---

## 2026-12-06 — Cliente móvil con React Native + Expo

**Rama:** `main` · **Estado:** con commit (`48de3d5`, `aab9e09`)

### Decisiones

Ver [ADR-0012](adr/0012-mobile-clients-react-native-expo.md).

| Tema | Decisión |
|-------|----------|
| Tecnología | React Native + Expo (Expo Router), Android primero, como `gafete-system` |
| Dos sistemas | App conectada (`apps/mobile`, API + autenticación, más adelante también una web en React) y una futura app todo en uno (`apps/mobile-local`: un usuario, sin autenticación, base y lógica locales). Apps separadas, no un modo |
| Paquetes | `core` (modelos, errores; sin autenticación/RN/DOM), `api-client` (HTTP, token, interfaces de repositorio). Las reglas no se reimplementan en TypeScript en esta fase |

### Construido

- `packages/core` (modelos, errores), `packages/api-client` (cliente HTTP, interfaces de repositorio, adaptadores), `packages/architecture` (pruebas de los límites entre paquetes) y `apps/mobile` (Expo SDK 58, Expo Router, TanStack Query, `expo-secure-store`): inicio de sesión y registro, personas, cuentas, notas, recalcular saldo. No hizo falta configurar Metro: Expo resuelve por sí mismo los npm workspaces.
- TypeScript pasa a `~6.0.3` (lo que usa Expo 58). ESLint + Prettier (tabuladores) en la raíz del workspace.

### Verificación

- `npm run typecheck`, `npm run lint`, `npm test` (core 5, api-client 20, architecture 11, mobile 19) y `npm run format:check` pasan desde `finance-app-clients/`; `npx expo export --platform android` genera el paquete. Todavía no se ha ejecutado en un dispositivo o emulador contra la API.

### Pendiente

- Ejecutar la app en Android (Expo Go) contra `docker compose up -d --build` y recorrer el flujo de la sección de verificación del plan.
- ~~La API exige `idEntidadFinanciera`, pero no hay catálogo de entidades financieras: la app envía un id fijo de relleno. Hace falta un endpoint de entidades.~~ → hecho el 2026-12-17 (ADR-0013).
- `npm audit` informa de 3 hallazgos moderados (`minimatch`, por las herramientas de build de Expo); el único arreglo que ofrece es bajar `expo` a una versión incompatible, así que se deja como está.
- App todo en uno: `expo-sqlite`, reglas de negocio locales en TypeScript, aritmética con dinero segura con decimales.
- Generar los tipos de la API desde Swagger (`openapi-typescript`).

---

## 2026-12-03 — Recálculo del saldo y Docker para toda la app

**Rama:** `feat/cuentas-notas-crud` · **Estado:** con commit (`e0e2cb5`, `5f891e8`)

### Decisiones

| Tema | Decisión |
|-------|----------|
| Concurrencia del saldo | Por ahora sin token de concurrencia. En su lugar, una acción "recalcular saldo" que se puede repetir: `POST api/Cuenta/{id}/recalcular-saldo` fija `Saldo = SaldoInicial + Σ notas` y lo guarda. Nuevo `CuentaContable.SaldoInicial` (saldo de apertura, se fija al crear y nunca cambia); la suma la calcula la base (`SumarMovimientosAsync`). El resultado se aplica aunque incumpla la regla de los activos: las notas son la verdad |
| Migración | `SaldoInicialDeCuenta` añade la columna y rellena las cuentas existentes con `Saldo − Σ notas`, así que recalcular no las cambia |
| Docker | `docker-compose.yml` y `docker-compose.mssql.yml` pasan a la raíz del repositorio; el override se fusiona en el archivo base. Contenedor nuevo para la web (`finance-app-ui/Dockerfile`: build con Node 24 + nginx sin privilegios que redirige `/api/` a la API). Ver ADR-0011 |
| Visual Studio | Se quitan `docker-compose.dcproj` (y su entrada en la solución), el `launchSettings.json` de compose, el perfil de arranque "Docker", `DockerComposeProjectPath`/`DockerfileContext`, el paquete Containers.Tools y el bloque `.dcproj` de `Directory.Build.props` |
| Documentación | `README_DOCKER.md` pasa a la raíz y se traduce al inglés; `.env` se añade a `.gitignore` |

### Verificación

- Pasan 247 pruebas (nuevas: se conserva el saldo inicial, recálculo en el modelo, recálculo sobre EF con un saldo desviado a propósito, cuenta de otro usuario → 404).
- `docker compose up -d --build` desde la raíz: arrancan los tres contenedores con las migraciones aplicadas; de extremo a extremo por el proxy del contenedor de la web (ver la entrada siguiente del 2026-12-03 para el escenario de la API).

### Pendiente

- ~~Un botón en la web para "recalcular saldo" (la web todavía no tiene pantallas de cuentas).~~ → hecho el 2026-12-17 (HU-0010).
- Si las actualizaciones perdidas se vuelven frecuentes, añadir el token de concurrencia (`xmin` en PostgreSQL) además del recálculo.

---

## 2026-12-03 — Autenticación, autorización y HU-0002 (cuentas y movimientos)

**Rama:** `feat/cuentas-notas-crud` · **Estado:** con commit (`c638d39`, junto con el trabajo del 2026-11-30)

### Contexto

El entregable mínimo necesita inicio de sesión, datos por usuario y movimientos con fecha. No había inicio de sesión, ningún endpoint pedía token (faltaba `UseAuthentication`), `Usuario` no estaba ligado a los datos, las contraseñas eran un SHA-256 sin salt y todos los tipos de cuenta usaban la regla de saldo de los activos. El alcance se fijó en `docs/stories/HU-0002.md`.

### Decisiones

| Tema | Decisión |
|-------|----------|
| Autenticación | `POST api/Auth/login` → JWT HS256 (`sub` = id del usuario). Política de respaldo: todos los endpoints necesitan token salvo el registro y el inicio de sesión. Sin roles. `GET api/User/me`. Ver ADR-0008 |
| Propiedad | `Persona.UsuarioId` (FK `Restrict`). Los servicios reciben el id del usuario de `ICurrentUserProvider` a través de los handlers; los repositorios filtran por dueño (`IRepositorioPorUsuario<T>`). Los datos de otro usuario responden 404 |
| Contraseñas | PBKDF2-HMAC-SHA256, salt aleatorio, 600.000 iteraciones, formato que se describe a sí mismo en `varchar(128)`. El mismo mensaje 401 para todo inicio de sesión fallido; tiempo igualado para usuarios desconocidos |
| Nombres de usuario | No pueden contener `@`, así que un identificador es sin ambigüedad un email o un nombre de usuario |
| Tipos de cuenta | Se evaluó etiqueta frente a clase/tabla por tipo: se mantiene **una clase + etiqueta de tipo**, con las reglas en `TipoCuentaReglas`. Los pasivos (`Credito`, `Deuda`) pueden quedar en negativo; los activos (`Debito`, `Inversion`, el nuevo `Billetera`) no. Ver ADR-0009 |
| Notas | `Fecha` obligatoria (`DateOnly`); listas de la más reciente a la más antigua; índice `(CuentaId, Fecha)` |
| Ids | UUID ordenados por tiempo generados en el backend (UUIDv7 con Npgsql 9), sin autoincrementales; nunca se muestran en la interfaz. Ver ADR-0010 |
| Paquetes | `Microsoft.IdentityModel.*` fijado en 8.14.0; `Finance.Api` referencia `Microsoft.OpenApi` para el esquema bearer de Swagger |
| Migración | `AutenticacionPropiedadYFechaDeNota` (PostgreSQL). SQL Server y Dapper quedan como opciones abiertas sin migraciones |

### Verificación

- Build sin advertencias nuevas. Pasan 240 pruebas (Domain 126, Data.EfCore 59, Application 29, Api 26). Nuevas: reglas por tipo de cuenta, fecha de la nota, aislamiento por dueño en los repositorios EF, servicio de autenticación, handler de inicio de sesión, hasher PBKDF2, emisión y validación del JWT (caducado, clave incorrecta, opciones incorrectas).
- API por HTTP, con InMemory y con un PostgreSQL 17 desechable (las tres migraciones aplicadas desde cero): 401 sin token o con uno incorrecto, registro 201/409, inicio de sesión 200/401/400, `me`, CRUD de cuentas y notas, tarjeta de crédito que baja a −150, activo que rechaza el sobregiro (400), cambio de tipo con deuda rechazado (400), otro usuario recibe 404 en toda lectura o escritura y una lista vacía, eliminar 409/204. Hashes guardados `pbkdf2-sha256.600000…` (90 caracteres); los ids son UUIDv7.

### Pendiente

- Hay que recrear las bases de desarrollo existentes (`docker compose down -v`): las personas antiguas no tienen dueño y los usuarios antiguos tienen un hash SHA-256.
- ~~Web: pantalla de inicio de sesión, guardado del token e interceptor, pantallas de cuentas y notas (sin ids).~~ → hecho el 2026-12-17 (HU-0010).
- Concurrencia en el saldo de la cuenta: cubierta por la acción de recálculo (entrada de arriba).
- Sin token de refresco ni revocación; un token vive hasta `ExpireTimeSpan`. Sin límite de intentos de inicio de sesión.
- ~~`IdEntidadFinanciera` sigue siendo un Guid libre~~ (hecho el 2026-12-17, ADR-0013); los datos de la tarjeta de crédito (cupo, fecha de pago) esperan a una historia posterior (el ADR-0009 describe cómo añadirlos).
- `assets/api-assets/appsettings*.json` sigue teniendo una forma incorrecta para `dotnet run` (ver CLAUDE.md).

---

## 2026-11-30 — CRUD de personas, cuentas y notas

**Rama:** `feat/cuentas-notas-crud` (desde `docs/readme`) · **Estado:** con commit (`c638d39`)

### Contexto

Solo funcionaba `POST api/User`. `CuentaController`, `NotaController` y `PersonaController` estaban comentados, los handlers de cuenta y nota solo existían para crear, y una nota no tocaba el saldo de la cuenta.

### Decisiones

| Tema | Decisión |
|-------|----------|
| Saldo | Se fija al crear la cuenta; después solo cambia con las notas. El crédito suma y el débito resta (convención de extracto bancario). `Saldo` sale de `CuentaContable.Actualizar` y de `PARA_MODIFICAR` |
| Nota ↔ saldo | `NotaContableService` cambia la nota y el saldo en un solo `SaveChangesAsync`. Se rechaza un movimiento que deja el saldo por debajo de 0 (400) |
| Importes | `NotaContable.Valor` pasa de `float` a `decimal(18,2)` (migración `NotaContableValorDecimal`). El dominio rechaza más de 2 decimales |
| Eliminaciones | Cuenta con notas o persona con cuentas → `ConflictException` (409). Sin cascada: el historial debe eliminarse de forma explícita |
| Servicios | `PersonaService`, `CuentaContableService`, `NotaContableService` detrás de puertos `I…Service` (sustituyen a `RegistrarCuentaContableService`/`RegistrarNotaService`). Cargan, llaman a `Actualizar` y guardan |
| Errores HTTP | `ExceptionMiddleware`: `NotFoundException` → 404, `ConflictException` → 409, tipo de contenido JSON. Un usuario o email duplicado es ahora 409 en lugar de 500 |
| `Observacion` | Opcional en `CuentaContableDto` (`string?`): el string no anulable hacía que ASP.NET rechazara las cuentas sin ella |

### Verificación

- Build sin advertencias nuevas. Pasan 188 pruebas (Domain 110, Data.EfCore 45, Application 22, Api 11). Nuevas: movimientos del saldo, pruebas de integración de los servicios sobre los repositorios EF (InMemory), reglas de validación, handler de actualización.
- API con InMemory: flujo completo por HTTPS (crear persona/cuenta/notas, corregir y eliminar notas, saldo 100 → 150 → 80 → 100, casos 400/404/409, usuario duplicado 409).

### Pendiente

- ~~Concurrencia: dos notas simultáneas en la misma cuenta pueden perder una actualización del saldo. Hace falta un token de concurrencia (`xmin` en PostgreSQL, `rowversion` en SQL Server).~~ → superado, el recálculo repara un saldo desviado; el token queda como opción en la entrada del 2026-12-03.
- ~~Autorización: los endpoints no tienen `[Authorize]` y `Usuario` no está ligado a `Persona`, así que cualquiera puede leer o cambiar cualquier cuenta.~~ → hecho el 2026-12-03 (ADR-0008).
- ~~Significado del tipo de cuenta: las cuentas `Credito`/`Deuda` usan la misma regla que `Debito` (saldo ≥ 0). Si su saldo debe representar deuda, la regla del signo debe depender de `TipoCuenta`.~~ → hecho, `TipoCuentaReglas.AdmiteSaldoNegativo` (ADR-0009).
- ~~Las notas no tienen fecha; un extracto o un informe por periodo la necesita.~~ → hecho, `NotaContable.Fecha` es obligatoria.
- ~~`IdEntidadFinanciera` es un Guid libre: todavía no hay modelo de entidad financiera.~~ → hecho el 2026-12-17 (ADR-0013).
- Siguen faltando las migraciones de SQL Server (también el cambio de `Valor`).

---

## 2026-11-29 — Proveedor PostgreSQL

**Rama:** `feat/postgresql` (desde `refactor/refactor`) · **Estado:** sin commit

### Contexto

`DbType.PostgreSql` existía, pero lanzaba una excepción al arrancar. La capa EF ya tenía todo el modelo en `ContextoPrincialEf`, y las configuraciones no tenían SQL propio de SQL Server. Bloqueaban dos cosas del modelo: `FechaCorte` (`DateTime`, que Npgsql rechaza si no es UTC) y la unicidad de usuario y email, que en PostgreSQL distingue mayúsculas.

### Decisiones

| Tema | Decisión |
|------|----------|
| Capa | Nuevo proyecto `Finance.Data.EfCore.PostgreSql` (→ `Finance.Data.EfCore`), igual que MSSQL e InMemory. Usa Npgsql 9.0.4. Ver ADR-0007 |
| `FechaCorte` | Pasa a `DateOnly` en todas las capas: es solo una fecha. Se guarda como `date` en ambos motores |
| Usuario y email | El dominio los normaliza a minúsculas (`Usuario.NormalizarIdentificador`), así la unicidad no depende de la intercalación |
| Migraciones | `InitialCreate` en el proyecto PostgreSQL. `PostgreSqlModelTests` falla si falta una migración |
| Docker | PostgreSQL 17 por defecto. SQL Server pasa a `docker-compose.mssql.yml`. Ver `finance-app-api/README_DOCKER.md` |

### Verificación

- Build sin errores ni advertencias nuevas. 157 tests correctos (Domain 98, Data.EfCore 33, Application 15, Api 11).
- `docker compose up --build`: la API aplicó `InitialCreate`. `POST /api/User` con `AnaPerez` / `Ana@Example.COM` guardó `anaperez` / `ana@example.com`, y un segundo registro con `anaperez` fue rechazado.

### Pendiente

- Migraciones de SQL Server (y Dapper): su base sigue vacía.
- ~~El registro duplicado responde 500 en lugar de 4xx (`InvalidOperationException` en `UsuarioService`).~~ → resuelto, `ConflictException` (409).
- ~~`NotaContable.Valor` es `float` (`real` en PostgreSQL). Para montos convendría `decimal`.~~ → resuelto, ahora es `decimal`.

---

## 2026-11-29 — Integración de la refactorización vieja (`refactor/refactor-old`)

**Rama:** `refactor/refactor` (antes `refactor/inline-sdk`) · **Estado:** sin commit

### Contexto

Las ramas `refactor/refactor` y `refactor/refactor-old` solo comparten el primer commit, porque se reescribió el historial. De los 33 commits de la vieja, 22 tienen un equivalente exacto. Los 11 restantes se compararon por contenido. El código (DI, puertos de infraestructura, AutoMapper parcheado, quitar `Gbso`) ya estaba integrado o superado. Faltaban Docker, las ADR y el diagrama del modelo.

### Decisiones

| Tema | Decisión |
|------|----------|
| Docker | Se rehace sobre la estructura actual: imágenes .NET 8, contexto `finance-app-api/`, SQL Server 2022 en lugar de PostgreSQL (que no está soportado) y configuración por variables de entorno. Ver ADR-0003 y `finance-app-api/README_DOCKER.md` |
| Host de Docker | Docker Engine en WSL (Ubuntu), no Docker Desktop |
| ADR | Las de Docker (0001–0005 viejas) se condensan en 0003. Las viejas 0006–0008 pasan a 0004–0006, reescritas según el código actual, porque describían clases que ya no existen |
| Diagrama | Se recupera `docs/diagrams/domain/DomainModel.mmd`, actualizado (ids Guid, `Email`, `Actualizar`, `Activar`/`Desactivar`). No se trae el `.drawio` desactualizado |
| No se traen | `AGENTS.md`, `GEMINI.md`, `.opencode/skills`, `README_DOCKER.md`/`DOCKER_UPGRADE_SUMMARY.md` viejos y el feed NuGet local (solo servía para Clean.Sdk) |

### Pendiente

- ~~Crear la primera migración de EF: sin ella, la base de Docker queda vacía.~~ → resuelto, `InitialCreate` (PostgreSQL).

---

## 2026-11-26 — Integración de Clean.Sdk en Finance API

**Rama:** `refactor/inline-sdk` (repo `finance-app`) · **Estado:** sin commit

### Contexto

El SDK `Clean.Sdk` nació para compartir código y buenas prácticas entre proyectos. Mantenerlo centralizado y actualizado resultó demasiado costoso. Además, con las herramientas de IA actuales ya no hace falta centralizar. Se decidió mover a `finance-app-api` todo el código del SDK que la API usa y dejar de consumirlo como paquete NuGet.

### Decisiones

| Tema | Decisión |
|------|----------|
| Namespaces | `Clean.Sdk.*` → `Finance.*`, aprovechando para corregir errores de escritura |
| Alcance | Solo se trae lo que la API usa; lo obsoleto o sin uso se descarta |
| Tests del SDK | Se migran los que cubren código que sigue existiendo |
| AutoMapper | Se elimina `[MapperProfile]`; los perfiles se registran escaneando el ensamblado (`cfg.AddMaps`) |
| Registro de servicios | Un `[Service]` se registra como clase concreta, y también como `I{Clase}` si esa interfaz existe. Un `[Repository]` sigue exigiendo interfaz |

### Avances

**Código movido** (cada proyecto del SDK a su equivalente)

| SDK | Destino | Contenido |
|-----|---------|-----------|
| `Clean.Sdk.Domain` | `Finance.Domain` | Excepciones (`AppException`, `NotFoundException`, `ValidationException`, `InvalidArgumentException`), `ValidationSet` y extensiones, puertos (`IRepository<T>`, `ILoggerService`, `IDateTimeProvider`), `Service`, atributos, helpers, `Messages.resx` |
| `Clean.Sdk.Data` | `Finance.Data` | `IDomainEntity`, `IAuditableEntity` |
| `Clean.Sdk.Data.EfCore` | `Finance.Data.EfCore` | `EfRepository<TModel, TEntity, TContext>`, `IEfDbContext` |
| `Clean.Sdk.Infrastructure` | `Finance.Infrastructure` | `AppSettingExtension` (fusionado con el de Finance), `ServiceExtension`, `LazyLoadingExtension`, `AssemblyTypeHelper`, `ConfigurationException` |

**Descartado por no tener uso:** `CrudService`, `SaveService`, `UpdateService`, `DeleteService`, `ActionService` y sus interfaces, `IService`, `NullException`, `NullOrEmptyException`, `NotAuthorizeException`, `EfDbContext`, `EntityHelper`, `EnumHelper`, `StringEnumConverter`, `StringNullableEnumConverter`, `SdkDomanAssemblyHelper`. Siguen disponibles en el historial del repo `Clean.Sdk`.

**Renombrados:** `AppExeption` → `AppException`, `SdkInfrastructureAssembly` → `AssemblyTypeHelper`, `dbConecction` → `dbConnection`, `secctionName` → `sectionName`, `AddConfiguratonSources` → `AddConfigurationSources`, `NotFoundExcepton` → `NotFoundException` (clave del recurso), `localTimeZone` → `LocalTimeZone`, `NotaRepository` → `NotaContableRepository`. El namespace `Viaje.PostVenta.Infrastructure.Extensions`, copiado de otro proyecto, pasó a `Finance.Infrastructure.Extensions`.

**Build y paquetes**
- Se eliminaron las `PackageReference` a `Clean.Sdk.*`, la configuración `DebugWithCore`, `Directory.Build.targets` y el feed `LocalFeed` de `nuget.config`.
- Se quitó `PrivateAssets="all"` de los paquetes de runtime en `src/`. Antes, EF Core, JwtBearer, Dapper, etc. no llegaban a la salida de `Finance.Api`. Solo siguen privados EF Design/Tools y las herramientas de contenedores.
- Se agregaron `Moq` y `Moq.EntityFrameworkCore` a `Directory.Packages.props`.

**Correcciones de problemas previos**
- `Finance.Application` no compilaba (21 errores): `using Finance.Domain.Recursos` apuntaba a una carpeta ya renombrada, se usaba un recurso `internal` de Domain y faltaba `using FluentValidation`. Ahora Application usa su propio `RecursosDeReglasDeValidacionDeAplicacion`.
- La ruta a `assets/api-assets` en `Finance.Infrastructure.csproj` estaba rota desde que el código se movió a `src/`.
- `CuentaContableMapProfile` y `NotaContableMapProfile` nunca se registraban porque no tenían el atributo. Además, `NotaContableMapProfile` tenía el constructor `protected`.
- `CuentaContableRepository` y `PersonaRepository` no tenían `[Repository]`.
- Nadie implementaba `ILoggerService` ni `IDateTimeProvider`. Se crearon `LoggerService` y `DateTimeProvider` en `Finance.Infrastructure/Providers/`, y `ProviderExtension.AddProviders()` (que también registra `IHasherProvider`).

**Tests**
- Proyectos nuevos: `tests/Finance.Domain.XUnit` (validaciones y modelo, 67 tests) y `tests/Finance.Data.EfCore.XUnit` (`EfRepository`, 6 tests). Ambos se agregaron a `finance-app-api.sln`.
- No se migraron los tests de servicios ni de conversores de enums, porque ese código se descartó.

**Documentación:** se actualizaron el `README.md` de la API y el `CLAUDE.md` del workspace.

### Verificación

- `dotnet build finance-app-api.sln` en Debug y Release: 0 errores.
- `dotnet test finance-app-api.sln`: 75 tests pasan (Domain 67, Data.EfCore 6, Application 2). `Finance.Api.XUnit` no tiene tests.
- Arranque de la API con InMemory, pasando la configuración por variables de entorno: Swagger responde 200. La DI por atributos, MediatR, FluentValidation con los mensajes del `.resx` y AutoMapper resuelven correctamente.

### Pendientes

1. **Configuración de arranque.** `AppSettings` espera `MainDbConnectionName`, `DbConnections:{nombre}:{DbType,ConnectionString}`, `AuthOptions` y `AllowCors`. Pero los `assets/api-assets/appsettings*.json` usan otra forma (`DbType`, `ConnectionStrings`) y nadie los carga (las constantes `FILE_CONFIGURATION_PATH` no se usan). Por eso `dotnet run` falla con `Connection "" not found`.
2. ~~**`POST /api/User` falla.** `UsuarioMProfile` no puede construir `Usuario`, que no tiene constructor sin parámetros.~~ → resuelto, `RegistrarUsuarioCommandHandler` construye el modelo.
3. ~~**Los errores de validación devuelven 500 en lugar de 400.** `ExceptionMiddleware` no está registrado en `Program.cs`.~~ → resuelto, se registra en `WebApiPosBuild`.
4. ~~**La validación de cuentas no aplica ninguna regla.** `RegistrarCuentaContableCommandHandler` usa el rule set `PARA_CREAR`, pero `CuentaContableValidationRules` no define ninguno.~~ → resuelto, el rule set ya está definido.
5. ~~**`finance-app-api.slnx` está vacía.** Hay que usar `finance-app-api.sln`.~~ → resuelto, es la única solución (se eliminó la `.sln`).
6. ~~**El workspace raíz sigue apuntando al SDK.** `finance-app-with-sdk.slnx`, `build.ps1`/`build.sh` y `.vscode/tasks.json` todavía referencian `Clean.Sdk` o rutas antiguas.~~ → ya no aplica, ese workspace está abandonado.
7. **Decidir qué hacer con el repo `Clean.Sdk`** (archivar o eliminar). La API ya no depende de él.
8. ~~**Hacer commit de la rama `refactor/inline-sdk`.**~~ → resuelto, integrado en `main`.
