using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Cuenta financiera de una persona. El <see cref="Tipo"/> decide la regla del saldo
	/// (ver <see cref="TipoCuentaReglas.AdmiteSaldoNegativo"/>): en una cuenta de activo
	/// (débito, inversión, billetera) el saldo nunca baja de <see cref="SaldoMinimo"/>; en una de pasivo
	/// (crédito, deuda) un saldo negativo es lo que se debe.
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
		/// <remarks>Solo para los tipos que no admiten saldo negativo.</remarks>
		public const decimal SaldoMinimo = 0m;
		/// <summary>Decimal places allowed in the balance (and in the value of the notes that move it).</summary>
		public const int SaldoDecimalesMaximos = 2;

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
		/// <summary>
		/// Current balance. It is set when the account is created and afterwards only changes through its notes
		/// (<see cref="RegistrarMovimiento"/>, <see cref="CorregirMovimiento"/>, <see cref="AnularMovimiento"/>).
		/// </summary>
		public decimal Saldo { get; private set; }
		/// <summary>What is owed on a liability: its negative balance as a positive amount, or 0.</summary>
		public decimal SaldoAdeudado => Math.Max(0m, -Saldo);
		/// <summary>
		/// Saldo de apertura, fijado al crear la cuenta. No cambia: junto con las notas permite recalcular
		/// <see cref="Saldo"/> (ver <see cref="RecalcularSaldo"/>).
		/// </summary>
		public decimal SaldoInicial { get; private set; }
		/// <summary>Moneda de la cuenta.</summary>
		public Moneda Moneda { get; private set; }
		/// <summary>Id de la <see cref="EntidadFinanciera"/> donde está la cuenta.</summary>
		public Guid IdEntidadFinanciera { get; private set; }
		/// <summary>Fecha de corte.</summary>
		public DateOnly FechaCorte { get; private set; }
		/// <summary>Observación libre; <see langword="null"/> si no hay.</summary>
		public string? Observacion { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Crea una cuenta nueva. Valida todos los datos como creación: un dato obligatorio ausente
		/// (<see langword="null"/>, o texto en blanco) es un error de validación.
		/// </summary>
		public CuentaContable(string? nombre, TipoCuenta? tipo, Guid? personaId, decimal? saldo, Moneda? moneda, Guid? idEntidadFinanciera, DateOnly? fechaCorte, string? observacion)
		{
			nombre = nombre.TrimToNull();
			observacion = observacion.TrimToNull();

			ValidarCreacion(nombre, tipo, personaId, saldo, moneda, idEntidadFinanciera, fechaCorte, observacion).ValidateAndThrow();

			Nombre = Validated.Required(nombre);
			Tipo = Validated.Required(tipo);
			PersonaId = Validated.Required(personaId);
			NotasContables = new List<NotaContable>();
			Saldo = Validated.Required(saldo);
			SaldoInicial = Saldo;
			Moneda = Validated.Required(moneda);
			IdEntidadFinanciera = Validated.Required(idEntidadFinanciera);
			FechaCorte = Validated.Required(fechaCorte);
			Observacion = observacion;
		}

		/// <summary>
		/// Rehidrata una cuenta ya guardada. No valida: los datos se validaron al entrar.
		/// Solo para los mappers de la capa de datos.
		/// </summary>
		public CuentaContable(Guid id, string nombre, TipoCuenta tipo, Guid personaId, decimal saldo, decimal saldoInicial, Moneda moneda, Guid idEntidadFinanciera, DateOnly fechaCorte, string? observacion)
		{
			Id = id;
			Nombre = nombre;
			Tipo = tipo;
			PersonaId = personaId;
			NotasContables = new List<NotaContable>();
			Saldo = saldo;
			SaldoInicial = saldoInicial;
			Moneda = moneda;
			IdEntidadFinanciera = idEntidadFinanciera;
			FechaCorte = fechaCorte;
			Observacion = observacion;
		}

		/// <summary>
		/// Updates the editable data: everything except the owner and the balance, which only changes through
		/// the notes. Validates as an update and only the fields that change. If anything is invalid nothing changes.
		/// </summary>
		public void Actualizar(string? nombre, TipoCuenta? tipo, Moneda? moneda, Guid? idEntidadFinanciera, DateOnly? fechaCorte, string? observacion)
		{
			nombre = nombre.TrimToNull();
			observacion = observacion.TrimToNull();

			ValidarActualizacion(this, nombre, tipo, moneda, idEntidadFinanciera, fechaCorte, observacion).ValidateAndThrow();

			Nombre = Validated.Required(nombre);
			Tipo = Validated.Required(tipo);
			Moneda = Validated.Required(moneda);
			IdEntidadFinanciera = Validated.Required(idEntidadFinanciera);
			FechaCorte = Validated.Required(fechaCorte);
			Observacion = observacion;
		}

		/// <summary>
		/// Applies a new note of this account to the balance.
		/// </summary>
		/// <exception cref="ArgumentException">The note belongs to another account.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below <see cref="SaldoMinimo"/>; nothing changes.</exception>
		public void RegistrarMovimiento(NotaContable nota)
		{
			ValidarPropiedad(nota);
			AjustarSaldo(nota.ValorConSigno);
		}

		/// <summary>
		/// Replaces the effect of a corrected note on the balance: removes the old one and applies the new one in a single step.
		/// </summary>
		/// <param name="valorConSignoAnterior"><see cref="NotaContable.ValorConSigno"/> of the note before the correction.</param>
		/// <param name="notaCorregida">The corrected note.</param>
		/// <exception cref="ArgumentException">The note belongs to another account.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below <see cref="SaldoMinimo"/>; nothing changes.</exception>
		public void CorregirMovimiento(decimal valorConSignoAnterior, NotaContable notaCorregida)
		{
			ValidarPropiedad(notaCorregida);
			AjustarSaldo(notaCorregida.ValorConSigno - valorConSignoAnterior);
		}

		/// <summary>
		/// Removes from the balance the effect of a note of this account that is about to be deleted.
		/// </summary>
		/// <exception cref="ArgumentException">The note belongs to another account.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below <see cref="SaldoMinimo"/>; nothing changes.</exception>
		public void AnularMovimiento(NotaContable nota)
		{
			ValidarPropiedad(nota);
			AjustarSaldo(-nota.ValorConSigno);
		}

		/// <summary>
		/// Recomputes the balance from scratch: <see cref="SaldoInicial"/> plus the signed value of every note
		/// of the account. It repairs a balance that drifted, for example when two movements were stored at the
		/// same time and one update was lost. The notes are the source of truth, so the result is applied even if
		/// it breaks the balance rule of the type: that would reveal an overdraft that already happened.
		/// </summary>
		/// <param name="sumaDeMovimientos">Sum of <see cref="NotaContable.ValorConSigno"/> of every note of the account.</param>
		/// <returns><see langword="true"/> if the balance changed.</returns>
		public bool RecalcularSaldo(decimal sumaDeMovimientos)
		{
			decimal recalculado = SaldoInicial + sumaDeMovimientos;
			bool cambio = recalculado != Saldo;
			Saldo = recalculado;
			return cambio;
		}

		private void ValidarPropiedad(NotaContable nota)
		{
			ArgumentNullException.ThrowIfNull(nota);
			if (Id == Guid.Empty || nota.CuentaId != Id)
				throw new ArgumentException($"The note belongs to account {nota.CuentaId}, not to {Id}.", nameof(nota));
		}

		private void AjustarSaldo(decimal variacion)
		{
			decimal nuevoSaldo = Saldo + variacion;
			new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(Tipo.AdmiteSaldoNegativo() || nuevoSaldo >= SaldoMinimo,
					MensajesDeValidacion.SaldoInsuficiente, nameof(Saldo), SaldoMinimo)
				.ValidateAndThrow();
			Saldo = nuevoSaldo;
		}

		private static ValidationSet ValidarCreacion(string? nombre, TipoCuenta? tipo, Guid? personaId, decimal? saldo, Moneda? moneda, Guid? idEntidadFinanciera, DateOnly? fechaCorte, string? observacion)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);
			ValidarNombre(set, nombre);
			ValidarTipo(set, tipo);
			ValidarPersona(set, personaId);
			ValidarSaldo(set, saldo, tipo);
			ValidarMoneda(set, moneda);
			ValidarEntidadFinanciera(set, idEntidadFinanciera);
			ValidarFechaCorte(set, fechaCorte);
			ValidarObservacion(set, observacion);
			return set;
		}

		private static ValidationSet ValidarActualizacion(CuentaContable actual, string? nombre, TipoCuenta? tipo, Moneda? moneda, Guid? idEntidadFinanciera, DateOnly? fechaCorte, string? observacion)
		{
			return new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(actual.Id != Guid.Empty, MensajesDeValidacion.DatoRequerido, nameof(Id))
				.IfChanged(actual.Nombre, nombre, set => ValidarNombre(set, nombre))
				.IfChanged(actual.Tipo, tipo, set => ValidarCambioDeTipo(set, tipo, actual.Saldo))
				.IfChanged(actual.Moneda, moneda, set => ValidarMoneda(set, moneda))
				.IfChanged(actual.IdEntidadFinanciera, idEntidadFinanciera, set => ValidarEntidadFinanciera(set, idEntidadFinanciera))
				.IfChanged(actual.FechaCorte, fechaCorte, set => ValidarFechaCorte(set, fechaCorte))
				.IfChanged(actual.Observacion, observacion, set => ValidarObservacion(set, observacion));
		}

		private static ValidationSet ValidarNombre(ValidationSet set, string? nombre)
			=> set.AddRequiredValidation(nombre, MensajesDeValidacion.DatoRequerido, nameof(Nombre), (s, valor) => s.AddLengthBetweenValidation(
				valor, NombreLongitudMinima, NombreLongitudMaxima, MensajesDeValidacion.RangoCaracteres, nameof(Nombre), NombreLongitudMinima, NombreLongitudMaxima));

		private static ValidationSet ValidarTipo(ValidationSet set, TipoCuenta? tipo)
			=> set.AddRequiredValidation(tipo, MensajesDeValidacion.DatoRequerido, nameof(Tipo),
				(s, valor) => s.AddValidation(Enum.IsDefined(valor), MensajesDeValidacion.ValorNoValido, nameof(Tipo)));

		/// <summary>El tipo nuevo debe ser válido y admitir el saldo que la cuenta ya tiene.</summary>
		private static ValidationSet ValidarCambioDeTipo(ValidationSet set, TipoCuenta? tipo, decimal saldo)
		{
			ValidarTipo(set, tipo);
			if (tipo is not { } nuevo || !Enum.IsDefined(nuevo)) return set;
			return set.AddValidation(nuevo.AdmiteSaldoNegativo() || saldo >= SaldoMinimo,
				MensajesDeValidacion.SaldoNegativoNoPermitido, nameof(Tipo), nuevo);
		}

		private static ValidationSet ValidarPersona(ValidationSet set, Guid? personaId)
			=> set.AddRequiredValidation(personaId, MensajesDeValidacion.DatoRequerido, nameof(PersonaId),
				(s, valor) => s.AddValidation(valor != Guid.Empty, MensajesDeValidacion.ValorNoValido, nameof(PersonaId)));

		/// <summary>
		/// The sign rule needs a known type: when the type is missing or invalid that error is reported on its own
		/// and the balance is only checked for its decimals.
		/// </summary>
		private static ValidationSet ValidarSaldo(ValidationSet set, decimal? saldo, TipoCuenta? tipo)
			=> set.AddRequiredValidation(saldo, MensajesDeValidacion.DatoRequerido, nameof(Saldo), (s, valor) => s
				.AddValidation(tipo is not { } conocido || !Enum.IsDefined(conocido) || conocido.AdmiteSaldoNegativo() || valor >= SaldoMinimo,
					MensajesDeValidacion.MayorOIgualQue, nameof(Saldo), SaldoMinimo)
				.AddValidation(decimal.Round(valor, SaldoDecimalesMaximos) == valor,
					MensajesDeValidacion.DecimalesMaximos, nameof(Saldo), SaldoDecimalesMaximos));

		private static ValidationSet ValidarMoneda(ValidationSet set, Moneda? moneda)
			=> set.AddRequiredValidation(moneda, MensajesDeValidacion.DatoRequerido, nameof(Moneda),
				(s, valor) => s.AddValidation(Enum.IsDefined(valor), MensajesDeValidacion.ValorNoValido, nameof(Moneda)));

		private static ValidationSet ValidarEntidadFinanciera(ValidationSet set, Guid? idEntidadFinanciera)
			=> set.AddRequiredValidation(idEntidadFinanciera, MensajesDeValidacion.DatoRequerido, nameof(IdEntidadFinanciera),
				(s, valor) => s.AddValidation(valor != Guid.Empty, MensajesDeValidacion.ValorNoValido, nameof(IdEntidadFinanciera)));

		private static ValidationSet ValidarFechaCorte(ValidationSet set, DateOnly? fechaCorte)
			=> set.AddRequiredValidation(fechaCorte, MensajesDeValidacion.DatoRequerido, nameof(FechaCorte),
				(s, valor) => s.AddValidation(valor > DateOnly.MinValue, MensajesDeValidacion.ValorNoValido, nameof(FechaCorte)));

		private static ValidationSet ValidarObservacion(ValidationSet set, string? observacion)
			=> set.IfPresent(observacion, (s, valor) => s.AddValidation(valor.Length <= ObservacionLongitudMaxima,
				MensajesDeValidacion.LongitudMaxima, nameof(Observacion), ObservacionLongitudMaxima));
	}
}
