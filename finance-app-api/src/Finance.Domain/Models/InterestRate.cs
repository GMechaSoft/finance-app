using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>How an interest rate is expressed.</summary>
	public enum RateType : short
	{
		/// <summary>Effective annual rate (EA): interest of a year, with monthly compounding.</summary>
		EffectiveAnnual = 1,
		/// <summary>Monthly rate paid at the end of each month (MV, "mes vencido").</summary>
		Monthly = 2,
		/// <summary>Nominal annual rate paid monthly (NMV, "nominal mes vencido"): twelve times the monthly rate.</summary>
		NominalAnnual = 3,
	}

	/// <summary>A rate as the user typed it: a percentage (28.5 means 28.5 %) and how it is expressed.</summary>
	public sealed record RateInput(decimal? Value, RateType? Type);

	/// <summary>
	/// Interest rate, as a percentage. It is kept as an effective annual rate and the others are derived from it:
	/// <c>1 + EA = (1 + MV)^12</c> and <c>NMV = 12 × MV</c>.
	/// </summary>
	public readonly record struct InterestRate
	{
		/// <summary>Highest effective annual rate accepted. Above any legal rate: it catches an annual rate typed as monthly.</summary>
		public const decimal EffectiveAnnualMax = 100m;
		/// <summary>
		/// Decimal places of a rate. Enough for a monthly rate to survive the conversion to annual and back.
		/// </summary>
		public const int MaxDecimals = 6;
		/// <summary>
		/// Decimal places of a nominal annual rate. It is twelve times a monthly rate, so it carries twelve times its
		/// error: four decimals come back exactly as they were typed.
		/// </summary>
		public const int NominalAnnualMaxDecimals = 4;
		private const int MONTHS = 12;

		private InterestRate(decimal effectiveAnnual) => EffectiveAnnual = decimal.Round(effectiveAnnual, MaxDecimals);

		/// <summary>Effective annual rate (EA), as a percentage.</summary>
		public decimal EffectiveAnnual { get; }

		/// <summary>Equivalent monthly rate (MV), as a percentage.</summary>
		public decimal Monthly => Convert(EffectiveAnnual, 1d / MONTHS);

		/// <summary>Equivalent nominal annual rate paid monthly (NMV), as a percentage.</summary>
		public decimal NominalAnnual => decimal.Round(ConvertExact(EffectiveAnnual, 1d / MONTHS) * MONTHS, NominalAnnualMaxDecimals);

		/// <summary>Creates a rate from an effective annual percentage.</summary>
		public static InterestRate FromEffectiveAnnual(decimal percentage) => new(percentage);

		/// <summary>Creates a rate from a monthly percentage.</summary>
		public static InterestRate FromMonthly(decimal percentage) => new(Convert(percentage, MONTHS));

		/// <summary>Creates a rate from a nominal annual percentage paid monthly.</summary>
		public static InterestRate FromNominalAnnual(decimal percentage) => new(Convert(percentage / MONTHS, MONTHS));

		/// <summary>Creates a rate that <see cref="Validate"/> already accepted.</summary>
		public static InterestRate From(RateInput? rate)
		{
			rate = Validated.Required(rate);
			decimal value = Validated.Required(rate.Value);
			return rate.Type switch
			{
				RateType.Monthly => FromMonthly(value),
				RateType.NominalAnnual => FromNominalAnnual(value),
				_ => FromEffectiveAnnual(value),
			};
		}

		/// <summary>Adds the errors of a required rate typed by the user.</summary>
		public static ValidationSet Validate(ValidationSet set, RateInput? rate, string name)
		{
			set.AddRequiredValidation(rate?.Value, ValidationMessages.Required, name);
			set.AddRequiredValidation(rate?.Type, ValidationMessages.Required, $"{name}.{FieldLabels.Type}",
				(s, type) => s.AddValidation(Enum.IsDefined(type), ValidationMessages.InvalidValue, $"{name}.{FieldLabels.Type}"));
			if (rate?.Value is not decimal value || rate.Type is not RateType known || !Enum.IsDefined(known)) return set;

			decimal max = Max(known);
			int decimals = DecimalsOf(known);
			return set
				.AddBetweenValidation(value, 0m, max, ValidationMessages.ValueRange, name, 0, max)
				.AddValidation(decimal.Round(value, decimals) == value, ValidationMessages.MaxDecimals, name, decimals);
		}

		/// <summary>Highest percentage accepted for a rate expressed that way: the same rate in both cases.</summary>
		public static decimal Max(RateType type) => type switch
		{
			RateType.Monthly => FromEffectiveAnnual(EffectiveAnnualMax).Monthly,
			RateType.NominalAnnual => FromEffectiveAnnual(EffectiveAnnualMax).NominalAnnual,
			_ => EffectiveAnnualMax,
		};

		/// <summary>Decimal places accepted for a rate expressed that way.</summary>
		public static int DecimalsOf(RateType type) => type == RateType.NominalAnnual ? NominalAnnualMaxDecimals : MaxDecimals;

		/// <summary>
		/// Rate of a period of <paramref name="days"/> actual days, compounded from the effective annual rate over a
		/// 365-day year, as a fraction (not a percentage) and not rounded.
		/// </summary>
		public decimal ForActualDays(int days) => ConvertExact(EffectiveAnnual, days / 365d) / 100m;

		// double has about 15 significant digits and at most 9 are kept, so the rounding hides its error.
		private static decimal Convert(decimal percentage, double exponent) => decimal.Round(ConvertExact(percentage, exponent), MaxDecimals);

		private static decimal ConvertExact(decimal percentage, double exponent)
			=> (decimal)((Math.Pow(1d + (double)percentage / 100d, exponent) - 1d) * 100d);
	}
}
