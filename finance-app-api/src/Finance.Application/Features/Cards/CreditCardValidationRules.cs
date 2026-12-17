using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Cards;

/// <summary>First validation of the card data, with the same limits as <see cref="CreditCard"/>.</summary>
internal class CreditCardValidationRules : AbstractValidator<SaveCreditCardCommand>
{
	public CreditCardValidationRules()
	{
		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x.ClosingDay)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.ClosingDay))
				.InclusiveBetween(CreditCard.MinDay, CreditCard.MaxDay)
				.WithMessage(x => string.Format(ApplicationValidationMessages.ValueRange, FieldLabels.ClosingDay, CreditCard.MinDay, CreditCard.MaxDay));
			RuleFor(x => x.PaymentDueDay)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.PaymentDueDay))
				.InclusiveBetween(CreditCard.MinDay, CreditCard.MaxDay)
				.WithMessage(x => string.Format(ApplicationValidationMessages.ValueRange, FieldLabels.PaymentDueDay, CreditCard.MinDay, CreditCard.MaxDay));
			RuleFor(x => x.CreditLimit)
				.NotNull().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.CreditLimit))
				.GreaterThan(0).WithMessage(x => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.CreditLimit, 0));
			// The range of a rate depends on how it is expressed: the domain checks it.
			RuleFor(x => x.PurchaseRate)
				.Must(IsComplete).WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.PurchaseRate));
			RuleFor(x => x.AdvanceRate)
				.Must(IsComplete).WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.AdvanceRate));
		});
	}

	private static bool IsComplete(RateInput? rate) => rate is { Value: not null, Type: not null };
}
