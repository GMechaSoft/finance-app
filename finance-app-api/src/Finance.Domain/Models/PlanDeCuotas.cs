using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>Instalment plan as the client sent it: any field may be missing.</summary>
	public sealed record PlanIngresado(int? NumeroCuotas, decimal? TasaMensual, bool? EsAvance, string? Radicado);

	/// <summary>
	/// How a card purchase is paid: instalments and interest. It is part of the debit note of the purchase, which holds
	/// its value, date and description (see docs/adr/0017).
	/// </summary>
	public sealed record PlanDeCuotas
	{
		/// <summary>Highest number of instalments.</summary>
		public const int NumeroCuotasMaximo = 120;
		/// <summary>Longest filing number.</summary>
		public const int RadicadoLongitudMaxima = 50;

		/// <summary>Rehydrates a stored plan without validating. Only for the data-layer mappers.</summary>
		public PlanDeCuotas(int numeroCuotas, decimal tasaMensual, bool esAvance, string? radicado)
		{
			NumeroCuotas = numeroCuotas;
			TasaMensual = tasaMensual;
			EsAvance = esAvance;
			Radicado = radicado;
		}

		/// <summary>Creates a plan that <see cref="Validar"/> already accepted.</summary>
		internal PlanDeCuotas(PlanIngresado plan)
			: this(Validated.Required(plan.NumeroCuotas), Validated.Required(plan.TasaMensual), Validated.Required(plan.EsAvance), plan.Radicado.TrimToNull())
		{
		}

		/// <summary>Number of instalments, from 1.</summary>
		public int NumeroCuotas { get; }
		/// <summary>Monthly rate, as a percentage. Copied from the card when the purchase is made: a later change of the card does not affect it.</summary>
		public decimal TasaMensual { get; }
		/// <summary>It is a cash advance, so it generates interest even with one instalment.</summary>
		public bool EsAvance { get; }
		/// <summary>Filing number of a deferral or a claim; <see langword="null"/> if there is none.</summary>
		public string? Radicado { get; }

		/// <summary>Adds the errors of a plan typed by the user.</summary>
		internal static ValidationSet Validar(ValidationSet set, PlanIngresado plan)
		{
			decimal tasaMaxima = TasaInteres.Maxima(TipoTasa.MensualVencida);
			return set
				.AddRequiredValidation(plan.NumeroCuotas, MensajesDeValidacion.DatoRequerido, nameof(NumeroCuotas),
					(s, valor) => s.AddBetweenValidation(valor, 1, NumeroCuotasMaximo, MensajesDeValidacion.RangoValor, nameof(NumeroCuotas), 1, NumeroCuotasMaximo))
				.AddRequiredValidation(plan.TasaMensual, MensajesDeValidacion.DatoRequerido, nameof(TasaMensual), (s, valor) => s
					.AddBetweenValidation(valor, 0m, tasaMaxima, MensajesDeValidacion.RangoValor, nameof(TasaMensual), 0, tasaMaxima)
					.AddValidation(decimal.Round(valor, TasaInteres.DecimalesMaximos) == valor, MensajesDeValidacion.DecimalesMaximos, nameof(TasaMensual), TasaInteres.DecimalesMaximos))
				.AddRequiredValidation(plan.EsAvance, MensajesDeValidacion.DatoRequerido, nameof(EsAvance))
				.IfPresent(plan.Radicado.TrimToNull(), (s, valor) => s
					.AddValidation(valor.Length <= RadicadoLongitudMaxima, MensajesDeValidacion.LongitudMaxima, nameof(Radicado), RadicadoLongitudMaxima));
		}
	}
}
