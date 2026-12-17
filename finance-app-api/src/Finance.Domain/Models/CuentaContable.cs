using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Financial account of a person. Its <see cref="Tipo"/> decides the balance rule
	/// (see <see cref="TipoCuentaReglas.AdmiteSaldoNegativo"/>): in an asset account
	/// (debit, investment, wallet) the balance never goes below <see cref="SaldoMinimo"/>; in a liability one
	/// (credit, debt) a negative balance is what is owed.
	/// </summary>
	public class CuentaContable : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NombreLongitudMinima = 4;
		/// <summary>Maximum length of the name.</summary>
		public const int NombreLongitudMaxima = 50;
		/// <summary>Maximum length of the remarks.</summary>
		public const int ObservacionLongitudMaxima = 250;
		/// <summary>Minimum balance allowed.</summary>
		/// <remarks>Only for the types that do not allow a negative balance.</remarks>
		public const decimal SaldoMinimo = 0m;
		/// <summary>Decimal places allowed in the balance (and in the value of the notes that move it).</summary>
		public const int SaldoDecimalesMaximos = 2;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>Name of the account.</summary>
		public string Nombre { get; private set; }
		/// <summary>Type of account.</summary>
		public TipoCuenta Tipo { get; private set; }
		/// <summary>Person that owns the account. It never changes.</summary>
		public Guid PersonaId { get; private set; }
		/// <summary>Notes of the account.</summary>
		public List<NotaContable> NotasContables { get; private set; }
		/// <summary>
		/// Current balance. It is set when the account is created and afterwards only changes through its notes
		/// (<see cref="RegistrarMovimiento"/>, <see cref="CorregirMovimiento"/>, <see cref="AnularMovimiento"/>).
		/// </summary>
		public decimal Saldo { get; private set; }
		/// <summary>What is owed on a liability: its negative balance as a positive amount, or 0.</summary>
		public decimal SaldoAdeudado => Math.Max(0m, -Saldo);
		/// <summary>
		/// Opening balance, set when the account is created. It never changes: together with the notes it allows recalculating
		/// <see cref="Saldo"/> (ver <see cref="RecalcularSaldo"/>).
		/// </summary>
		public decimal SaldoInicial { get; private set; }
		/// <summary>Currency of the account.</summary>
		public Moneda Moneda { get; private set; }
		/// <summary>Id of the <see cref="EntidadFinanciera"/> where the account is.</summary>
		public Guid IdEntidadFinanciera { get; private set; }
		/// <summary>Cutoff date.</summary>
		public DateOnly FechaCorte { get; private set; }
		/// <summary>Free remarks; <see langword="null"/> if there are none.</summary>
		public string? Observacion { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a new account. Validates all the data as a creation: a missing required value
		/// (<see langword="null"/>, or blank text) is a validation error.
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
		/// Rehydrates a stored account. It does not validate: the data was validated on the way in.
		/// Only for the mappers of the data layer.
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

		/// <summary>The new type must be valid and allow the balance that the account already has.</summary>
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
