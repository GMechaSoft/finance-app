using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Cuenta financiera de una persona: débito, crédito, deuda o inversión.
	/// </summary>
	public class CuentaContable : IDomainModel
	{
		/// <summary>Longitud mínima del nombre.</summary>
		public const int NombreLongitudMinima = 4;
		/// <summary>Longitud máxima del nombre.</summary>
		public const int NombreLongitudMaxima = 50;
		/// <summary>Longitud máxima de la observación.</summary>
		public const int ObservacionLongitudMaxima = 250;
		/// <summary>Saldo mínimo permitido.</summary>
		public const decimal SaldoMinimo = 0m;

		/// <summary>Identificador. Vacío hasta que la persistencia lo asigna.</summary>
		public Guid Id { get; private set; }
		/// <summary>Nombre de la cuenta.</summary>
		public string Nombre { get; private set; }
		/// <summary>Tipo de cuenta.</summary>
		public TipoCuenta Tipo { get; private set; }
		/// <summary>Persona dueña de la cuenta. No cambia después de crearla.</summary>
		public Guid PersonaId { get; private set; }
		/// <summary>Notas contables de la cuenta.</summary>
		public List<NotaContable> NotasContables { get; private set; }
		/// <summary>Saldo actual.</summary>
		public decimal Saldo { get; private set; }
		/// <summary>Moneda de la cuenta.</summary>
		public Moneda Moneda { get; private set; }
		/// <summary>Entidad financiera de la cuenta.</summary>
		public Guid IdEntidadFinanciera { get; private set; }
		/// <summary>Fecha de corte.</summary>
		public DateTime FechaCorte { get; private set; }
		/// <summary>Observación libre; vacía si no hay.</summary>
		public string Observacion { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Crea una cuenta nueva. Valida todos los datos como creación.
		/// </summary>
		public CuentaContable(string nombre, TipoCuenta tipo, Guid personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
		{
			nombre = Normalizar(nombre);
			observacion = Normalizar(observacion);

			ValidarCreacion(nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion).ValidateAndThrow();

			Nombre = nombre;
			Tipo = tipo;
			PersonaId = personaId;
			NotasContables = new List<NotaContable>();
			Saldo = saldo;
			Moneda = moneda;
			IdEntidadFinanciera = idEntidadFinanciera;
			FechaCorte = fechaCorte;
			Observacion = observacion;
		}

		/// <summary>
		/// Rehidrata una cuenta ya guardada. No valida: los datos se validaron al entrar.
		/// Solo para los mappers de la capa de datos.
		/// </summary>
		public CuentaContable(Guid id, string nombre, TipoCuenta tipo, Guid personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
		{
			Id = id;
			Nombre = nombre;
			Tipo = tipo;
			PersonaId = personaId;
			NotasContables = new List<NotaContable>();
			Saldo = saldo;
			Moneda = moneda;
			IdEntidadFinanciera = idEntidadFinanciera;
			FechaCorte = fechaCorte;
			Observacion = observacion;
		}

		/// <summary>
		/// Actualiza los datos editables (todos salvo la persona dueña). Valida como actualización
		/// y solo los datos que cambian. Si algo no es válido no cambia nada.
		/// </summary>
		public void Actualizar(string nombre, TipoCuenta tipo, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
		{
			nombre = Normalizar(nombre);
			observacion = Normalizar(observacion);

			ValidarActualizacion(this, nombre, tipo, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion).ValidateAndThrow();

			Nombre = nombre;
			Tipo = tipo;
			Saldo = saldo;
			Moneda = moneda;
			IdEntidadFinanciera = idEntidadFinanciera;
			FechaCorte = fechaCorte;
			Observacion = observacion;
		}

		private static ValidationSet ValidarCreacion(string nombre, TipoCuenta tipo, Guid personaId, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);
			ValidarNombre(set, nombre);
			ValidarTipo(set, tipo);
			ValidarPersona(set, personaId);
			ValidarSaldo(set, saldo);
			ValidarMoneda(set, moneda);
			ValidarEntidadFinanciera(set, idEntidadFinanciera);
			ValidarFechaCorte(set, fechaCorte);
			ValidarObservacion(set, observacion);
			return set;
		}

		private static ValidationSet ValidarActualizacion(CuentaContable actual, string nombre, TipoCuenta tipo, decimal saldo, Moneda moneda, Guid idEntidadFinanciera, DateTime fechaCorte, string observacion)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Nombre, nombre, set => ValidarNombre(set, nombre))
				.IfChanged(actual.Tipo, tipo, set => ValidarTipo(set, tipo))
				.IfChanged(actual.Saldo, saldo, set => ValidarSaldo(set, saldo))
				.IfChanged(actual.Moneda, moneda, set => ValidarMoneda(set, moneda))
				.IfChanged(actual.IdEntidadFinanciera, idEntidadFinanciera, set => ValidarEntidadFinanciera(set, idEntidadFinanciera))
				.IfChanged(actual.FechaCorte, fechaCorte, set => ValidarFechaCorte(set, fechaCorte))
				.IfChanged(actual.Observacion, observacion, set => ValidarObservacion(set, observacion));
		}

		private static ValidationSet ValidarNombre(ValidationSet set, string nombre)
		{
			if (nombre.Length == 0) return set.AddValidation(false, MensajesDeValidacion.DatoRequerido, nameof(Nombre));
			return set.AddLengthBetweenValidation(nombre, NombreLongitudMinima, NombreLongitudMaxima,
				MensajesDeValidacion.RangoCaracteres, nameof(Nombre), NombreLongitudMinima, NombreLongitudMaxima);
		}

		private static ValidationSet ValidarTipo(ValidationSet set, TipoCuenta tipo)
			=> set.AddValidation(Enum.IsDefined(tipo), MensajesDeValidacion.ValorNoValido, nameof(Tipo));

		private static ValidationSet ValidarPersona(ValidationSet set, Guid personaId)
			=> set.AddValidation(personaId != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(PersonaId));

		private static ValidationSet ValidarSaldo(ValidationSet set, decimal saldo)
			=> set.AddValidation(saldo >= SaldoMinimo, MensajesDeValidacion.MayorOIgualQue, nameof(Saldo), SaldoMinimo);

		private static ValidationSet ValidarMoneda(ValidationSet set, Moneda moneda)
			=> set.AddValidation(Enum.IsDefined(moneda), MensajesDeValidacion.ValorNoValido, nameof(Moneda));

		private static ValidationSet ValidarEntidadFinanciera(ValidationSet set, Guid idEntidadFinanciera)
			=> set.AddValidation(idEntidadFinanciera != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(IdEntidadFinanciera));

		private static ValidationSet ValidarFechaCorte(ValidationSet set, DateTime fechaCorte)
			=> set.AddValidation(fechaCorte > DateTime.MinValue, MensajesDeValidacion.DatoRequerido, nameof(FechaCorte));

		private static ValidationSet ValidarObservacion(ValidationSet set, string observacion)
			=> set.AddValidation(observacion.Length <= ObservacionLongitudMaxima,
				MensajesDeValidacion.LongitudMaxima, nameof(Observacion), ObservacionLongitudMaxima);

		private static string Normalizar(string? valor) => valor?.Trim() ?? string.Empty;
	}
}
