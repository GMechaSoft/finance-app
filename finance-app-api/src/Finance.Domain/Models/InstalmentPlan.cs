using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>Instalment plan as the client sent it: any field may be missing. The rate is annual or monthly.</summary>
	public sealed record PlanInput(int? InstalmentCount, RateInput? Rate, bool? IsAdvance, string? FilingNumber);

	/// <summary>
	/// How a card purchase is paid: instalments and interest. It is part of the debit note of the purchase, which holds
	/// its value, date and description (see docs/adr/0017).
	/// </summary>
	public sealed record InstalmentPlan
	{
		/// <summary>Highest number of instalments.</summary>
		public const int MaxInstalmentCount = 120;
		/// <summary>Longest filing number.</summary>
		public const int FilingNumberMaxLength = 50;
		// The annual rate is derived from a monthly one with six decimals, so only its first four are exact.
		private const int ANNUAL_DECIMALS = 4;

		/// <summary>Rehydrates a stored plan without validating. Only for the data-layer mappers.</summary>
		public InstalmentPlan(int instalmentCount, decimal monthlyRate, bool isAdvance, string? filingNumber)
		{
			InstalmentCount = instalmentCount;
			MonthlyRate = monthlyRate;
			IsAdvance = isAdvance;
			FilingNumber = filingNumber;
		}

		/// <summary>Creates a plan that <see cref="Validate"/> already accepted.</summary>
		internal InstalmentPlan(PlanInput plan)
			: this(Validated.Required(plan.InstalmentCount), InterestRate.From(plan.Rate).Monthly, Validated.Required(plan.IsAdvance), plan.FilingNumber.TrimToNull())
		{
		}

		/// <summary>Number of instalments, from 1.</summary>
		public int InstalmentCount { get; }
		/// <summary>Monthly rate, as a percentage. Copied from the card when the purchase is made: a later change of the card does not affect it.</summary>
		public decimal MonthlyRate { get; }
		/// <summary>Equivalent effective annual rate, as a percentage. Rounded so that an annual rate typed by the user comes back as it was typed.</summary>
		public decimal EffectiveAnnualRate => decimal.Round(InterestRate.FromMonthly(MonthlyRate).EffectiveAnnual, ANNUAL_DECIMALS);
		/// <summary>Equivalent nominal annual rate (NMV), as a percentage: twelve times the monthly one.</summary>
		public decimal NominalAnnualRate => decimal.Round(MonthlyRate * 12, InterestRate.NominalAnnualMaxDecimals);
		/// <summary>It is a cash advance, so it generates interest even with one instalment.</summary>
		public bool IsAdvance { get; }
		/// <summary>Filing number of a deferral or a claim; <see langword="null"/> if there is none.</summary>
		public string? FilingNumber { get; }

		/// <summary>Adds the errors of a plan typed by the user.</summary>
		internal static ValidationSet Validate(ValidationSet set, PlanInput plan)
		{
			InterestRate.Validate(set, plan.Rate, FieldLabels.Rate);
			return set
				.AddRequiredValidation(plan.InstalmentCount, ValidationMessages.Required, FieldLabels.InstalmentCount,
					(s, value) => s.AddBetweenValidation(value, 1, MaxInstalmentCount, ValidationMessages.ValueRange, FieldLabels.InstalmentCount, 1, MaxInstalmentCount))
				.AddRequiredValidation(plan.IsAdvance, ValidationMessages.Required, FieldLabels.IsAdvance)
				.IfPresent(plan.FilingNumber.TrimToNull(), (s, value) => s
					.AddValidation(value.Length <= FilingNumberMaxLength, ValidationMessages.MaxLength, FieldLabels.FilingNumber, FilingNumberMaxLength));
		}
	}
}
