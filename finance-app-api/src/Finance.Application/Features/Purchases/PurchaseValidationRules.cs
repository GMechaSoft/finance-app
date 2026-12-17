using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Purchases;

/// <summary>
/// First validation of a purchase, with the same limits as <see cref="Note"/> and <see cref="InstalmentPlan"/>.
/// </summary>
internal class PurchaseValidationRules : AbstractValidator<PurchaseInput>
{
	public PurchaseValidationRules()
	{
		RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
		{
			RuleFor(c => c.Amount)
				.NotNull().WithMessage(c => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Amount))
				.GreaterThan(0).WithMessage(c => string.Format(ApplicationValidationMessages.GreaterThan, FieldLabels.Amount, 0));
			RuleFor(c => c.Date)
				.NotEmpty().WithMessage(c => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Date));
			RuleFor(c => c.Description)
				.NotEmpty().WithMessage(c => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Description))
				.MaximumLength(Note.CommentMaxLength)
				.WithMessage(c => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.Description, Note.CommentMaxLength));
			RuleFor(c => c.InstalmentCount)
				.NotNull().WithMessage(c => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.InstalmentCount))
				.InclusiveBetween(1, InstalmentPlan.MaxInstalmentCount)
				.WithMessage(c => string.Format(ApplicationValidationMessages.ValueRange, FieldLabels.InstalmentCount, 1, InstalmentPlan.MaxInstalmentCount));
			RuleFor(c => c.IsAdvance)
				.NotNull().WithMessage(c => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.IsAdvance));
			RuleFor(c => c.FilingNumber)
				.MaximumLength(InstalmentPlan.FilingNumberMaxLength)
				.WithMessage(c => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.FilingNumber, InstalmentPlan.FilingNumberMaxLength));
		});

		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(c => c).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
			RuleFor(c => ((CreatePurchaseCommand)c).AccountId)
				.NotEmpty().WithMessage(string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.AccountId));
		});

		RuleSet(ValidationRuleSets.FOR_UPDATE, () => RuleFor(c => c).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID));
	}
}
