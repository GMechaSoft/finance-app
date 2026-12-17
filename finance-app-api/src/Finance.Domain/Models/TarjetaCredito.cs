using Finance.Domain.Resources;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Data that only a credit card has: statement and payment days, credit limit and rates. It extends one
	/// <see cref="CuentaContable"/> of type <see cref="TipoCuenta.Credito"/> and shares its id (see docs/adr/0016).
	/// The account keeps the balance.
	/// </summary>
	public class TarjetaCredito : IDomainModel
	{
		/// <summary>First day of a month.</summary>
		public const int DiaMinimo = 1;
		/// <summary>Last day of a month. In a shorter month it means its last day.</summary>
		public const int DiaMaximo = 31;
		/// <summary>Decimal places allowed in the credit limit.</summary>
		public const int CupoDecimalesMaximos = CuentaContable.SaldoDecimalesMaximos;

		/// <summary>Id of the account it extends.</summary>
		public Guid Id { get; private set; }
		/// <summary>Day of the month in which the statement closes.</summary>
		public int DiaCorte { get; private set; }
		/// <summary>Day of the month in which the payment is due.</summary>
		public int DiaLimitePago { get; private set; }
		/// <summary>Credit limit.</summary>
		public decimal Cupo { get; private set; }
		/// <summary>Rate of purchases.</summary>
		public TasaInteres TasaCompras { get; private set; }
		/// <summary>Rate of cash advances.</summary>
		public TasaInteres TasaAvances { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates the data of a card. A missing value is a validation error. The id is not empty, unlike in other
		/// models, because it is the one of the account.
		/// </summary>
		public TarjetaCredito(Guid? cuentaId, int? diaCorte, int? diaLimitePago, decimal? cupo, TasaIngresada? tasaCompras, TasaIngresada? tasaAvances)
		{
			var set = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear)
				.AddRequiredValidation(cuentaId, MensajesDeValidacion.DatoRequerido, nameof(Id),
					(s, valor) => s.AddValidation(valor != Guid.Empty, MensajesDeValidacion.ValorNoValido, nameof(Id)));
			Validar(set, diaCorte, diaLimitePago, cupo, tasaCompras, tasaAvances).ValidateAndThrow();

			Id = Validated.Required(cuentaId);
			Asignar(diaCorte, diaLimitePago, cupo, tasaCompras, tasaAvances);
		}

		/// <summary>Rehydrates the stored data without validating. Only for the data-layer mappers.</summary>
		public TarjetaCredito(Guid id, int diaCorte, int diaLimitePago, decimal cupo, TasaInteres tasaCompras, TasaInteres tasaAvances)
		{
			Id = id;
			DiaCorte = diaCorte;
			DiaLimitePago = diaLimitePago;
			Cupo = cupo;
			TasaCompras = tasaCompras;
			TasaAvances = tasaAvances;
		}

		/// <summary>Replaces every value. If anything is invalid nothing changes.</summary>
		public void Actualizar(int? diaCorte, int? diaLimitePago, decimal? cupo, TasaIngresada? tasaCompras, TasaIngresada? tasaAvances)
		{
			Validar(new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaActualizar), diaCorte, diaLimitePago, cupo, tasaCompras, tasaAvances)
				.ValidateAndThrow();
			Asignar(diaCorte, diaLimitePago, cupo, tasaCompras, tasaAvances);
		}

		/// <summary>
		/// Limit that can still be spent: the limit minus what is owed. It is negative when the card is overdrawn. A
		/// balance in favour of the user does not raise the limit.
		/// </summary>
		public decimal CupoDisponible(CuentaContable cuenta) => Cupo - cuenta.SaldoAdeudado;

		/// <summary>Monthly rate that a new purchase or advance takes.</summary>
		public decimal TasaMensual(bool esAvance) => (esAvance ? TasaAvances : TasaCompras).MensualVencida;

		/// <summary>First statement date on or after a date: the one that bills what happens that day.</summary>
		public DateOnly CorteDe(DateOnly fecha)
		{
			DateOnly corte = DiaDelMes(fecha, DiaCorte);
			return corte >= fecha ? corte : CorteSiguiente(corte);
		}

		/// <summary>Statement date of the month after the given one.</summary>
		public DateOnly CorteSiguiente(DateOnly corte) => DiaDelMes(corte.AddMonths(1), DiaCorte);

		/// <summary>Statement date of the month before the given one.</summary>
		public DateOnly CorteAnterior(DateOnly corte) => DiaDelMes(corte.AddMonths(-1), DiaCorte);

		/// <summary>Last statement that has closed by that day, which is not over yet.</summary>
		public DateOnly UltimoCorteCerrado(DateOnly hoy) => CorteAnterior(CorteDe(hoy));

		/// <summary>Date by which the statement must be paid: the first payment day after it closes.</summary>
		public DateOnly LimiteDePago(DateOnly corte)
		{
			DateOnly limite = DiaDelMes(corte, DiaLimitePago);
			return limite > corte ? limite : DiaDelMes(corte.AddMonths(1), DiaLimitePago);
		}

		private static DateOnly DiaDelMes(DateOnly mes, int dia)
			=> new(mes.Year, mes.Month, Math.Min(dia, DateTime.DaysInMonth(mes.Year, mes.Month)));

		private void Asignar(int? diaCorte, int? diaLimitePago, decimal? cupo, TasaIngresada? tasaCompras, TasaIngresada? tasaAvances)
		{
			DiaCorte = Validated.Required(diaCorte);
			DiaLimitePago = Validated.Required(diaLimitePago);
			Cupo = Validated.Required(cupo);
			TasaCompras = TasaInteres.Desde(tasaCompras);
			TasaAvances = TasaInteres.Desde(tasaAvances);
		}

		private static ValidationSet Validar(ValidationSet set, int? diaCorte, int? diaLimitePago, decimal? cupo, TasaIngresada? tasaCompras, TasaIngresada? tasaAvances)
		{
			ValidarDia(set, diaCorte, nameof(DiaCorte));
			ValidarDia(set, diaLimitePago, nameof(DiaLimitePago));
			set.AddRequiredValidation(cupo, MensajesDeValidacion.DatoRequerido, nameof(Cupo), (s, valor) => s
				.AddValidation(valor > 0, MensajesDeValidacion.MayorQue, nameof(Cupo), 0)
				.AddValidation(decimal.Round(valor, CupoDecimalesMaximos) == valor, MensajesDeValidacion.DecimalesMaximos, nameof(Cupo), CupoDecimalesMaximos));
			TasaInteres.Validar(set, tasaCompras, nameof(TasaCompras));
			return TasaInteres.Validar(set, tasaAvances, nameof(TasaAvances));
		}

		private static ValidationSet ValidarDia(ValidationSet set, int? dia, string nombre)
			=> set.AddRequiredValidation(dia, MensajesDeValidacion.DatoRequerido, nombre,
				(s, valor) => s.AddBetweenValidation(valor, DiaMinimo, DiaMaximo, MensajesDeValidacion.RangoValor, nombre, DiaMinimo, DiaMaximo));
	}
}
