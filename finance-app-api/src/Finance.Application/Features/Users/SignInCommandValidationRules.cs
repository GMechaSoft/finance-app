using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using FluentValidation;

namespace Finance.Application.Features.Users;

/// <summary>
/// Only checks that both credentials arrive. The password policy is not applied here: a wrong password
/// must get the same answer whatever its shape.
/// </summary>
internal sealed class SignInCommandValidationRules : AbstractValidator<SignInCommand>
{
	public SignInCommandValidationRules()
	{
		RuleSet(ValidationRuleSets.FOR_CREATE, () =>
		{
			RuleFor(x => x.Identifier)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Identifier));
			RuleFor(x => x.Password)
				.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Password));
		});
	}
}
