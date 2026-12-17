using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Concepts;

/// <summary>First validation of a concept, with the same limits as <see cref="Concept"/>.</summary>
internal class ConceptValidationRules : AbstractValidator<ConceptInput>
{
	public ConceptValidationRules()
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
				.Length(Concept.NameMinLength, Concept.NameMaxLength)
				.WithMessage(_ => string.Format(ApplicationValidationMessages.NameRange, Concept.NameMinLength, Concept.NameMaxLength));
		});

		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
			RuleFor(x => x.CategoryId)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.CategoryId));
		});

		RuleSet(ValidationRuleSets.FOR_UPDATE, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID_ONLY);
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
		});
	}
}
