# ADR-0019: Código en inglés, textos en español y documentación bilingüe

> Traducción de la versión original en [inglés](../../adr/0019-english-code-spanish-texts.md).

**Estado:** Aceptado
**Fecha:** 2026-12-17
**Relacionado:** [ADR-0007](0007-postgresql-provider.md), [ADR-0010](0010-identifiers.md)

## 1. Contexto

El dominio, el contrato de la API y la base de datos estaban en español, y la infraestructura y los comentarios en inglés. Nombres como `CuentaContableMapProfile` u `ObtenerDelUsuarioAsync` mezclaban los dos. Los usuarios de la aplicación hablan español.

## 2. Decisión

| Tema | Decisión |
|-------|----------|
| Código | Todo en inglés: identificadores, archivos, comentarios, pruebas, clases CSS, selectores |
| Contrato | También las rutas, los parámetros y los campos JSON (`POST api/Cuenta` → `POST api/Account`, `Mensaje` → `Message`). Rompe el contrato anterior, sin capa de compatibilidad: sus únicos clientes son la web y la app móvil de este repositorio, y cambian a la vez |
| Base de datos | También las tablas, columnas, claves e índices. La migración `RenameToEnglish` solo renombra, así que los datos se conservan, y se puede revertir. Está escrita a mano: EF Core generaba un borrado y creación de las tablas |
| Migraciones anteriores | No se tocan: sus nombres están guardados en el historial de cada base |
| Enums | Solo cambian sus nombres. Viajan y se guardan como números |
| Lo que lee el usuario | En español: textos, títulos y URL de la web, mensajes de la API, nombres sembrados. La app móvil conserva sus textos, que están en inglés |
| Nombres de campos en los mensajes | De `FieldLabels.resx`, no de `nameof`, que ahora mostraría el identificador en inglés |
| Documentación | El original está en inglés. Cada documento tiene su traducción al español en `docs/es/`, con la misma ruta y nombre de archivo, y los dos cambian en el mismo commit. `CLAUDE.md` y el desactualizado `ARCHITECTURE.md` no tienen traducción |
| Bitácora | Las entradas antiguas conservan los nombres que tenía el código en su fecha. La tabla de abajo los relaciona con los actuales |

## 3. Vocabulario

| Español (hasta el 2026-12-17) | Inglés | Nota |
|----------------------------|---------|------|
| `Usuario`, `NombreUsuario`, `Contrasenia` | `User`, `UserName`, `Password` | |
| `Persona` (titular) | `Person` (holder) | `PrimerApellido` → `FirstSurname` |
| `CuentaContable`, `Cuenta` | `Account` | |
| `Saldo`, `SaldoInicial`, `FechaCorte` | `Balance`, `InitialBalance`, `CutoffDate` | |
| `Observacion` | `Remarks` | |
| `NotaContable`, `Nota` (movimiento) | `Note` (movement) | `Valor` → `Amount` |
| `Debito`, `Credito`, `Deuda`, `Inversion`, `Billetera` | `Debit`, `Credit`, `Debt`, `Investment`, `Wallet` | |
| `Moneda` | `Currency` | |
| `EntidadFinanciera` | `FinancialInstitution` | No "entity", que aquí es una clase de persistencia |
| `Categoria`, `Concepto` | `Category`, `Concept` | |
| `Transferencia`, `CuentaContraparteId` | `Transfer`, `CounterpartAccountId` | |
| `TarjetaCredito`, `Cupo`, `CupoDisponible` | `CreditCard`, `CreditLimit`, `AvailableCredit` | |
| `DiaCorte`, `DiaLimitePago` | `ClosingDay`, `PaymentDueDay` | |
| `TasaInteres` (`EfectivaAnual`, `MensualVencida`) | `InterestRate` (`EffectiveAnnual`, `Monthly`) | |
| `CompraTarjeta`, `PlanDeCuotas`, `Cuota` | `CardPurchase`, `InstalmentPlan`, `Instalment` | `Radicado` → `FilingNumber`, `Avance` → `Advance` |
| `ExtractoTarjeta`, `Corte`, `InteresesDelCorte` | `CardStatement`, `ClosingDate`, `InterestClosingDate` | |
| `Datos<Model>` | `<Model>Input` | |
| `PARA_CREAR`, `PARA_MODIFICAR`, `SOLO_ID` | `FOR_CREATE`, `FOR_UPDATE`, `ID_ONLY` | |
| `Registrar…`, `Actualizar`, `Obtener…`, `Listar…`, `Eliminar…` | `Create…`, `Update`, `Get…`, `List…`, `Delete…` | `RegistrarUsuario` → `RegisterUser` |

## 4. Consecuencias

- La API, la web y la app móvil deben desplegarse juntas, y la base se migra al arrancar la API.
- El SQL escrito a mano y cualquier consulta externa deben usar los nombres nuevos.
- El trabajo que empezó antes del cambio y toca el código hay que pasarlo a los nombres nuevos.
- Cada documento se escribe dos veces. La versión en español es para uso personal: si se queda atrás, vale la inglesa.
