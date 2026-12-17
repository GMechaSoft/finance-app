using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>Instalment plan as the client sent it: any field may be missing.</summary>
	public sealed record PlanInput(int? InstalmentCount, decimal? MonthlyRate, bool? IsAdvance, string? FilingNumber);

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
			: this(Validated.Required(plan.InstalmentCount), Validated.Required(plan.MonthlyRate), Validated.Required(plan.IsAdvance), plan.FilingNumber.TrimToNull())
		{
		}

		/// <summary>Number of instalments, from 1.</summary>
		public int InstalmentCount { get; }
		/// <summary>Monthly rate, as a percentage. Copied from the card when the purchase is made: a later change of the card does not affect it.</summary>
		public decimal MonthlyRate { get; }
		/// <summary>It is a cash advance, so it generates interest even with one instalment.</summary>
		public bool IsAdvance { get; }
		/// <summary>Filing number of a deferral or a claim; <see langword="null"/> if there is none.</summary>
		public string? FilingNumber { get; }

		/// <summary>Adds the errors of a plan typed by the user.</summary>
		internal static ValidationSet Validate(ValidationSet set, PlanInput plan)
		{
			decimal maxRate = InterestRate.Max(RateType.Monthly);
			return set
				.AddRequiredValidation(plan.InstalmentCount, ValidationMessages.Required, FieldLabels.InstalmentCount,
					(s, value) => s.AddBetweenValidation(value, 1, MaxInstalmentCount, ValidationMessages.ValueRange, FieldLabels.InstalmentCount, 1, MaxInstalmentCount))
				.AddRequiredValidation(plan.MonthlyRate, ValidationMessages.Required, FieldLabels.MonthlyRate, (s, value) => s
					.AddBetweenValidation(value, 0m, maxRate, ValidationMessages.ValueRange, FieldLabels.MonthlyRate, 0, maxRate)
					.AddValidation(decimal.Round(value, InterestRate.MaxDecimals) == value, ValidationMessages.MaxDecimals, FieldLabels.MonthlyRate, InterestRate.MaxDecimals))
				.AddRequiredValidation(plan.IsAdvance, ValidationMessages.Required, FieldLabels.IsAdvance)
				.IfPresent(plan.FilingNumber.TrimToNull(), (s, value) => s
					.AddValidation(value.Length <= FilingNumberMaxLength, ValidationMessages.MaxLength, FieldLabels.FilingNumber, FilingNumberMaxLength));
		}
	}
}
