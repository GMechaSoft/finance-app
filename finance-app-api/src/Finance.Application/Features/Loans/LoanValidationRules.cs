using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Resources;
using FluentValidation;

namespace Finance.Application.Features.Loans;

/// <summary>
/// First validation of the conditions of a loan, with the same limits as <see cref="Loan"/>. The rules that compare
/// fields (dates, a fixed rate with an index) are the domain's.
/// </summary>
internal class LoanValidationRules : AbstractValidator<SaveLoanCommand>
{
	public LoanValidationRules()
	{
		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x.Type)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Type))
				.IsInEnum().WithMessage(x => string.Format(ApplicationValidationMessages.InvalidValue, FieldLabels.Type));
			RuleFor(x => x.Principal)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Principal))
				.GreaterThan(0).WithMessage(x => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.Principal, 0));
			RuleFor(x => x.DisbursementDate)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.DisbursementDate));
			RuleFor(x => x.FirstPaymentDate)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.FirstPaymentDate));
			RuleFor(x => x.PaymentDay)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.PaymentDay))
				.InclusiveBetween(Loan.MinDay, Loan.MaxDay)
				.WithMessage(x => string.Format(ApplicationValidationMessages.ValueRange, FieldLabels.PaymentDay, Loan.MinDay, Loan.MaxDay));
			RuleFor(x => x.InstalmentCount)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.InstalmentCount))
				.InclusiveBetween(1, Loan.MaxInstalmentCount)
				.WithMessage(x => string.Format(ApplicationValidationMessages.ValueRange, FieldLabels.InstalmentCount, 1, Loan.MaxInstalmentCount));
			RuleFor(x => x.Method)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.AmortizationMethod))
				.IsInEnum().WithMessage(x => string.Format(ApplicationValidationMessages.InvalidValue, FieldLabels.AmortizationMethod));
			// The range of a rate depends on how it is expressed: the domain checks it.
			RuleFor(x => x.Rate)
				.Must(rate => rate is { Value: not null, Type: not null })
				.WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Rate));
			RuleFor(x => x.IsVariableRate)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.IsVariableRate));
			RuleFor(x => x.DayCountBasis)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.DayCountBasis))
				.IsInEnum().WithMessage(x => string.Format(ApplicationValidationMessages.InvalidValue, FieldLabels.DayCountBasis));
			RuleFor(x => x.RoundingDecimals)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.RoundingDecimals))
				.InclusiveBetween(0, Loan.MaxRoundingDecimals)
				.WithMessage(x => string.Format(ApplicationValidationMessages.ValueRange, FieldLabels.RoundingDecimals, 0, Loan.MaxRoundingDecimals));
		});
	}
}
