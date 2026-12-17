using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Persons;

/// <summary>
/// First check of a person, with the same limits as <see cref="Person"/>. The second name and surname are optional.
/// Every rule is inside a RuleSet: handlers validate with <c>IncludeRuleSets</c>.
/// </summary>
internal class PersonValidationRules : AbstractValidator<PersonInput>
{
	public PersonValidationRules()
	{
		RuleSet(ValidationRuleSets.ID_ONLY, () =>
		{
			RuleFor(p => p.Id)
				.NotEmpty().WithMessage(p => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Id));
		});

		RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
		{
			Required(p => p.Name, FieldLabels.Name);
			Optional(p => p.MiddleName, FieldLabels.MiddleName);
			Required(p => p.FirstSurname, FieldLabels.FirstSurname);
			Optional(p => p.SecondSurname, FieldLabels.SecondSurname);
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

	private void Required(System.Linq.Expressions.Expression<Func<PersonInput, string?>> field, string name)
		=> RuleFor(field)
			.NotEmpty().WithMessage(string.Format(ApplicationValidationMessages.PropertyIsEmpty, name))
			.MaximumLength(Person.NameMaxLength)
			.WithMessage(string.Format(ApplicationValidationMessages.MaxLength, name, Person.NameMaxLength));

	private void Optional(System.Linq.Expressions.Expression<Func<PersonInput, string?>> field, string name)
		=> RuleFor(field)
			.MaximumLength(Person.NameMaxLength)
			.WithMessage(string.Format(ApplicationValidationMessages.MaxLength, name, Person.NameMaxLength));
}
