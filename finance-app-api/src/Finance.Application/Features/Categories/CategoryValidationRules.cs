using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Categories;

/// <summary>First validation of a category, with the same limits as <see cref="Category"/>.</summary>
internal class CategoryValidationRules : AbstractValidator<CategoryInput>
{
	public CategoryValidationRules()
	{
		RuleSet(ValidationRuleSets.ID_ONLY, () =>
		{
			RuleFor(x => x.Id)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Id));
		});

		RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
		{
			RuleFor(x => x.Name)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Name))
				.Length(Category.NameMinLength, Category.NameMaxLength)
				.WithMessage(_ => string.Format(ApplicationValidationMessages.NameRange, Category.NameMinLength, Category.NameMaxLength));
		});

		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
		});

		RuleSet(ValidationRuleSets.FOR_UPDATE, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID_ONLY);
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
		});
	}
}
