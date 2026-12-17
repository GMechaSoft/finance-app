using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>How an interest rate is expressed.</summary>
	public enum TipoTasa : short
	{
		/// <summary>Effective annual rate (EA): interest of a year, with monthly compounding.</summary>
		EfectivaAnual = 1,
		/// <summary>Monthly rate paid at the end of each month (MV, "mes vencido").</summary>
		MensualVencida = 2,
	}

	/// <summary>A rate as the user typed it: a percentage (28.5 means 28.5 %) and how it is expressed.</summary>
	public sealed record TasaIngresada(decimal? Valor, TipoTasa? Tipo);

	/// <summary>
	/// Interest rate, as a percentage. It is kept as an effective annual rate and the monthly one is derived from it:
	/// <c>1 + EA = (1 + MV)^12</c>.
	/// </summary>
	public readonly record struct TasaInteres
	{
		/// <summary>Highest effective annual rate accepted. Above any legal rate: it catches an annual rate typed as monthly.</summary>
		public const decimal EfectivaAnualMaxima = 100m;
		/// <summary>
		/// Decimal places of a rate. Enough for a monthly rate to survive the conversion to annual and back.
		/// </summary>
		public const int DecimalesMaximos = 6;
		private const int MESES = 12;

		private TasaInteres(decimal efectivaAnual) => EfectivaAnual = decimal.Round(efectivaAnual, DecimalesMaximos);

		/// <summary>Effective annual rate (EA), as a percentage.</summary>
		public decimal EfectivaAnual { get; }

		/// <summary>Equivalent monthly rate (MV), as a percentage.</summary>
		public decimal MensualVencida => Convertir(EfectivaAnual, 1d / MESES);

		/// <summary>Creates a rate from an effective annual percentage.</summary>
		public static TasaInteres DesdeEfectivaAnual(decimal porcentaje) => new(porcentaje);

		/// <summary>Creates a rate from a monthly percentage.</summary>
		public static TasaInteres DesdeMensualVencida(decimal porcentaje) => new(Convertir(porcentaje, MESES));

		/// <summary>Creates a rate that <see cref="Validar"/> already accepted.</summary>
		public static TasaInteres Desde(TasaIngresada? tasa)
		{
			tasa = Validated.Required(tasa);
			decimal valor = Validated.Required(tasa.Valor);
			return tasa.Tipo == TipoTasa.MensualVencida ? DesdeMensualVencida(valor) : DesdeEfectivaAnual(valor);
		}

		/// <summary>Adds the errors of a required rate typed by the user.</summary>
		public static ValidationSet Validar(ValidationSet set, TasaIngresada? tasa, string nombre)
		{
			set.AddRequiredValidation(tasa?.Valor, MensajesDeValidacion.DatoRequerido, nombre);
			set.AddRequiredValidation(tasa?.Tipo, MensajesDeValidacion.DatoRequerido, $"{nombre}.{nameof(TasaIngresada.Tipo)}",
				(s, tipo) => s.AddValidation(Enum.IsDefined(tipo), MensajesDeValidacion.ValorNoValido, $"{nombre}.{nameof(TasaIngresada.Tipo)}"));
			if (tasa?.Valor is not decimal valor || tasa.Tipo is not TipoTasa conocido || !Enum.IsDefined(conocido)) return set;

			decimal maxima = Maxima(conocido);
			return set
				.AddBetweenValidation(valor, 0m, maxima, MensajesDeValidacion.RangoValor, nombre, 0, maxima)
				.AddValidation(decimal.Round(valor, DecimalesMaximos) == valor, MensajesDeValidacion.DecimalesMaximos, nombre, DecimalesMaximos);
		}

		/// <summary>Highest percentage accepted for a rate expressed that way: the same rate in both cases.</summary>
		public static decimal Maxima(TipoTasa tipo)
			=> tipo == TipoTasa.MensualVencida ? DesdeEfectivaAnual(EfectivaAnualMaxima).MensualVencida : EfectivaAnualMaxima;

		// double has about 15 significant digits and at most 9 are kept, so the rounding hides its error.
		private static decimal Convertir(decimal porcentaje, double exponente)
			=> decimal.Round((decimal)((Math.Pow(1d + (double)porcentaje / 100d, exponente) - 1d) * 100d), DecimalesMaximos);
	}
}
