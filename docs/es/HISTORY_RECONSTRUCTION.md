# Reconstruir el historial financiero a partir de extractos, comprobantes y una hoja de cálculo personal

Esta guía describe cómo reconstruir los movimientos pasados de las cuentas de una persona (ahorros, billeteras, tarjetas de crédito, créditos) a partir de los documentos que ya tiene, y cómo cargarlos en Finance App. Se escribió después de hacerlo una vez con un asistente de IA, para que otro usuario pueda repetir el proceso, u otro parecido, con el asistente en el que confíe.

Es una guía de proceso, no una funcionalidad de la aplicación: nada de esto se ejecuta dentro de la API ni de la UI. La aplicación solo recibe el resultado por sus endpoints normales.

## 1. Principios

1. **Fuentes de verdad, en orden:** extractos bancarios > comprobantes de pago > la hoja de cálculo de la persona > la memoria de la persona. Una fuente inferior llena los vacíos de una superior; nunca la contradice.
2. **Dentro de la aplicación, las notas son la verdad.** El saldo de una cuenta es la suma de sus notas (ADR-0021), así que la reconstrucción es una lista de notas. No hay saldos iniciales: el dinero o la deuda que existía antes del primer extracto es una nota llamada "Saldo inicial".
3. **Revisar antes de cargar.** Todo se genera primero como archivos (CSV + un libro de revisión). Nada llega a la aplicación hasta que la persona lo revisa y lo autoriza.
4. **Nunca adivinar un enlace.** Una transferencia entre dos cuentas propias se enlaza solo cuando ambos lados aparecen en las fuentes (mismo valor, fechas cercanas). Si no, cada lado es una nota suelta con un comentario. No todo movimiento tiene un origen o un destino claro, y eso es aceptable.
5. **Todo valor inferido lleva marca.** Lo que no se lee directamente de un extracto (valores de la hoja, diferencias residuales, entradas inferidas) lleva una marca y un comentario que dice de dónde salió.
6. **La instancia real está protegida.** El desarrollo y las pruebas usan la instancia de pruebas. La real se respalda (basta una exportación de datos) justo antes de cargar, y solo cuando la persona pide la carga.
7. **Privacidad.** Los extractos tienen cédulas, nombres y números de cuenta. Se quedan en el equipo de la persona; nada se envía a servicios externos, y la documentación (como esta guía) se escribe sin datos personales.

## 2. Insumos

Pedir a la persona, e inventariar:

| Insumo | Qué aporta | Problemas típicos |
|--------|------------|-------------------|
| Extractos de cuentas de ahorro y billeteras | Cada movimiento con fecha, valor, texto de la contraparte, y el saldo final de cada mes | Algunas entradas no aparecen en la lista pero sí en el saldo final (por ejemplo avances de tarjeta abonados a la cuenta) |
| Extractos de tarjetas de crédito | Compras, cuotas, intereses, comisiones, pagos, y un resumen (saldo anterior, cargos, pagos, saldo nuevo) | Compras que llegan tarde, compras diferidas que se repiten cada mes, ajustes del banco que vienen en pares, varias tarjetas (principal y adicional) en un mismo extracto |
| Extractos de créditos | Capital después de cada corte, cuota pagada, intereses, seguros | Meses faltantes; pagos sin detalle |
| Comprobantes de pago (PSE, Aval Pay, ePayco, apps de bancos) | El beneficiario real detrás de una pasarela, la cuenta de origen del dinero, fecha y valor exactos | Imágenes escaneadas sin texto; comprobantes duplicados; comprobantes guardados en la carpeta de otro mes |
| La hoja de cálculo de la persona | Su propio seguimiento mes a mes: extractos esperados por tarjeta, pagos, avances, quién pagó qué | Los valores son estimados (por ejemplo intereses calculados por la persona), las etiquetas pueden estar desactualizadas |
| Respuestas de la persona | Contexto que ningún documento tiene: préstamos entre familiares, ventas en efectivo, qué cuenta se usó para qué | Hay que dejarlas por escrito, porque deciden cómo se comentan y enlazan las notas |

Antes de empezar, acordar con la persona:
- qué cuentas entran y desde qué fecha (por ejemplo: ahorros y billeteras de todo el año en curso; tarjetas y créditos desde el primer extracto disponible);
- qué tan detallado debe ser el resultado (cada movimiento, o totales mensuales);
- cómo tratar a terceros (familiares que pagan parte de una deuda, dinero que se "cruza" entre personas): normalmente un comentario en la nota, no una cuenta;
- las cuentas que se dejan fuera a propósito (tarjetas cerradas, inversiones viejas, el lado en otra moneda de una tarjeta que se pagó en moneda local).

## 3. Proceso

### 3.1 Extraer el texto

- PDF: `pdftotext -layout` conserva las columnas. Los extractos con contraseña suelen usar la cédula del titular (`-upw`). Nunca escribir la contraseña en un archivo que salga del equipo.
- Los escaneos e imágenes no tienen texto: listarlos y pasarlos por OCR o dejarlos para que la persona los lea. No descartarlos en silencio.
- Guardar un archivo de texto por documento, con el nombre de su carpeta y archivo, para que cada nota pueda señalar su fuente.

### 3.2 Convertir cada entidad en filas

Escribir un analizador pequeño por formato de extracto (cada banco, cada producto). Todos producen las mismas columnas: `account, date, type (Debit/Credit), amount, description, instalments, rate, source`.

Validar cada extracto antes de usarlo:
- **Filas vs. resumen:** la suma de los cargos y abonos leídos es igual al resumen del propio extracto. Si no, el analizador está mal (un formato de línea que no se leyó, una descripción partida, un formato de número).
- **Cadena:** el saldo final de un extracto es igual al saldo inicial del siguiente. Un corte en la cadena indica un extracto faltante o duplicado (los archivos se nombran mal o se guardan dos veces).
- **Formatos de número:** una misma carpeta puede mezclar `1.234,56` y `1,234.56`. Normalizar de forma explícita.

### 3.3 Quitar duplicados entre extractos

Los extractos de tarjeta repiten cosas: las compras diferidas aparecen cada mes con la cuota siguiente, las compras del último día de un corte aparecen en el siguiente, y algunos bancos listan el mismo movimiento en dos secciones. Reglas que funcionaron:
- una compra es nueva cuando es la primera cuota (`1/N`) o no tiene cuotas, y no estaba en el extracto anterior (clave: fecha, valor original, primer valor);
- comparar extractos consecutivos como multiconjuntos (fecha, valor, tipo), para conservar dos compras iguales del mismo día;
- los pares de ajustes del banco que se anulan entre sí (rediferidos: un débito y un crédito por el mismo capital) se convierten en una nota neta por fecha.

### 3.4 Construir las notas según el tipo de cuenta

| Situación | Nota(s) en la aplicación |
|-----------|--------------------------|
| Saldo antes del primer extracto | Una nota "Saldo inicial" el día antes del primer periodo (crédito si es dinero, débito si es deuda) |
| Compra con tarjeta a una cuota | Nota débito en la tarjeta |
| Compra con tarjeta a cuotas | Compra con tarjeta (`POST api/Purchase`) con cuotas y tasa mensual (ADR-0017) |
| Intereses de un corte de tarjeta | Una nota débito por corte con el interés que realmente cobró el banco (ADR-0018); comisiones y seguros como débitos aparte |
| Avance de tarjeta a una cuenta de ahorros | Compra con `IsAdvance` en la tarjeta, más un crédito en la cuenta de ahorros. No pueden ser una sola transferencia (una transferencia no tiene plan de cuotas), así que se enlazan con comentarios |
| Pago desde una cuenta propia a una tarjeta o crédito | Transferencia (`POST api/Transfer`) cuando ambos lados están en las fuentes; si no, un crédito en la tarjeta/crédito con "origen no identificado" |
| Deuda trasladada de un banco a otro (venta de cartera, consolidación) | Transferencia de la tarjeta vieja a la nueva por el valor que recibió el banco nuevo; la tarjeta vieja termina en 0 |
| Compra de cartera | Débito en la tarjeta que la compra, enlazado al pago de la deuda que paga |
| Crédito | Desembolso (débito), cada pago (crédito), y por corte un débito "intereses, seguros y mora" = pagado − abono a capital. Si ese número es negativo, falta un pago: registrarlo como "pago no identificado (abono a capital)" en vez de intereses negativos |
| Pago hecho por un tercero (familiar) | Crédito en el crédito/tarjeta con un comentario que nombra el acuerdo; ninguna cuenta para el tercero |

### 3.5 Enlazar transferencias

Emparejar una salida de una cuenta propia con una entrada de otra por valor exacto y una ventana de fechas (pocos días para billeteras, hasta una semana para pagos de tarjeta). Usar el texto de la contraparte como filtro ("Pagaste tu tarjeta", el nombre del banco). Enlazar solo emparejamientos uno a uno; el resto queda como notas sueltas con un comentario.

### 3.6 Llenar huecos

Cuando la cadena de extractos se rompe (un mes faltante):
1. tomar de la hoja todo lo que dice de ese periodo (compras, avances, pagos, intereses);
2. agregarlo como notas marcadas "desde la hoja";
3. agregar una nota residual con la diferencia entre los saldos encadenados y lo que explica la hoja, marcada "extracto faltante".

El residual mantiene la cuenta cuadrada con el siguiente extracto real y le muestra a la persona cuánto queda sin explicar.

### 3.7 Entradas inferidas

Algunos extractos incluyen en su saldo final entradas que no listan. Calcular el hueco mensual (saldo final − suma de los movimientos listados) y buscar su explicación en otras cuentas: en la práctica el hueco coincidió, al peso, con un subconjunto de avances de tarjeta del mismo mes o del siguiente. Buscar subconjuntos de hasta tres candidatos con suma exacta; si uno coincide, registrar la entrada con esa explicación; si ninguno coincide, registrarla marcada "inferida del saldo del extracto".

### 3.8 Cruzar con los comprobantes

Convertir cada comprobante en `fecha, valor, beneficiario, banco de origen`. Luego cruzar cada uno con las notas (mismo valor ±1, fecha ±12 días). Los comprobantes son los que revelan:
- el beneficiario real detrás de una pasarela (el nombre de una pasarela en el extracto puede ser un servicio público, un pago de tarjeta o una entidad del Estado);
- la cuenta de origen de un pago que el extracto de destino muestra sin origen (por ejemplo una cuota de crédito pagada desde una cuenta que no se está reconstruyendo);
- pagos hechos desde una billetera que nunca llegaron a un extracto;
- quién pagó realmente (comprobantes guardados con el nombre de un familiar).

Los comprobantes sin nota correspondiente van a la lista de dudas.

### 3.9 Categorizar

Clasificar con expresiones regulares ordenadas sobre el texto del extracto (gana la primera que coincide), sin distinguir mayúsculas, con categoría, concepto y un comentario por defecto. Empezar por los destinatarios recurrentes (mercado, el proveedor de la comida de la mascota, servicios públicos, arriendo, nómina) y por las pasarelas resueltas con comprobantes. Dejar el resto como "sin categoría" para la persona: adivinar la categoría de envíos a personas es peor que preguntar.

Los conceptos que no existen en la aplicación de la persona se proponen en el libro de revisión y se crean antes de cargar; la persona los edita o elimina después.

### 3.10 Verificar saldos

Para cada corte de cada cuenta, comparar el saldo que reporta el extracto con la suma de las notas reconstruidas hasta esa fecha. Explicar por escrito cada diferencia. En la práctica las diferencias que quedaron fueron:
- compras hechas el día del corte que el banco cobró en el corte siguiente (se compensan en la verificación siguiente);
- redondeos de un peso;
- pagos que el banco aplicó pero no listó.

Una diferencia que no se explique así es un error del análisis o del enlace.

### 3.11 Libro de revisión

Generar para la persona un libro con:
- **Resumen:** por cuenta, si ya existe en la aplicación, tipo, entidad, cobertura, número de notas, saldo final reconstruido;
- **Cuadre:** cada corte, esperado vs. calculado, diferencia y explicación;
- **Dudas:** preguntas abiertas, con una columna para la respuesta;
- **Conceptos:** categorías y conceptos usados, marcados como existentes o nuevos;
- **una hoja por cuenta:** fecha, tipo, valor, texto del extracto, categoría, concepto, comentario, cuotas, tasa, avance, cuenta enlazada, marca, fuente y una columna "¿cargar? (S/N)". Las filas con marca van resaltadas.

Iterar: la persona responde, las reglas cambian y todo se regenera desde las fuentes (nunca editar a mano los archivos generados).

### 3.12 Cargar

Solo después de que la persona lo apruebe:
1. respaldar la instancia real (basta una exportación de datos);
2. iniciar sesión como la persona (el token lo da ella, no se saca de la base de datos);
3. crear las cuentas que faltan, los datos de las tarjetas (`PUT api/Account/{id}/card`), las condiciones de los créditos (`PUT api/Account/{id}/loan`), las categorías y los conceptos;
4. cargar las notas en orden de fecha. Las cuentas de activo rechazan un saldo menor que cero, así que dentro de un mismo día se cargan los créditos antes que los débitos. Usar `POST api/Transfer` para los pares enlazados, `POST api/Purchase` para compras a cuotas y avances, `POST api/Note` para el resto;
5. comparar los saldos de la aplicación con las verificaciones de 3.10;
6. nunca escribir directamente en la base de datos: la API aplica las reglas de negocio.

## 4. Mantener el estado por escrito

El proceso es largo y se extiende por varias sesiones (el contexto del asistente se llena y se resume). Mantener un archivo de estado junto a los scripts con: las solicitudes y respuestas de la persona textuales, las decisiones tomadas, las cuentas y sus ids en la aplicación, los archivos producidos, las preguntas pendientes y el siguiente paso. Actualizarlo en cada hito. Sin él, las decisiones se pierden y se vuelven a preguntar.

## 5. Lecciones

- Las carpetas no son confiables: extractos de un producto guardados en la carpeta de otro, un mes guardado dos veces con dos nombres. La verificación de cadena los encuentra.
- Un extracto de ahorros puede omitir entradas que su saldo final sí incluye.
- Una tarjeta puede cerrarse y su deuda pasar a otro banco; modelarlo como transferencia, no como pago.
- Las pasarelas (procesadores PSE, agregadores de pago) ocultan al beneficiario; los comprobantes lo revelan.
- La hoja de la persona es la mejor fuente para los meses faltantes, pero sus intereses son estimados: marcarlos.
- Es común que terceros paguen parte de una deuda; un comentario en cada nota basta y mantiene los saldos correctos.
- Preguntar a la persona en vez de adivinar: la mayoría de los puntos abiertos se resolvieron con una frase suya.

## 6. Instrucción para empezar con otro asistente

> Quiero reconstruir los movimientos de mis cuentas a partir de mis extractos y comprobantes, que están en `<carpeta>`, y cargarlos en mi instancia de Finance App en `<url>`. Sigue `docs/es/HISTORY_RECONSTRUCTION.md`. Las cuentas son: `<lista, con tipo y entidad>`. Las contraseñas de los extractos son `<cómo obtenerlas>`. Mi hoja `<archivo>` lleva mes a mes lo que cobró cada tarjeta y lo que pagué. Los extractos y los comprobantes son la fuente de verdad. Antes de cargar nada, dame un libro de revisión y tus preguntas, y mantén actualizado un archivo de estado para que el trabajo pueda continuar en otra sesión. No envíes mis documentos ni mis datos personales a ningún servicio externo.
