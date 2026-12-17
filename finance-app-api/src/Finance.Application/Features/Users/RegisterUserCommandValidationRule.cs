using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using FluentValidation;

namespace Finance.Application.Features.Users
{
	/// <summary>
	/// Rules of the registration: those of <see cref="UserValidationRule"/> to create, plus the password confirmation.
	/// </summary>
	public sealed class RegisterUserCommandValidationRule : AbstractValidator<RegisterUserCommand>
	{
		/// <summary>Defines the RuleSet <see cref="ValidationRuleSets.FOR_CREATE"/>.</summary>
		public RegisterUserCommandValidationRule()
		{
			RuleSet(ValidationRuleSets.FOR_CREATE, () =>
			{
				RuleFor(x => x).SetValidator(new UserValidationRule(), ruleSets: ValidationRuleSets.FOR_CREATE);
				RuleFor(x => x.ConfirmPassword)
					.Equal(x => x.Password).WithMessage(_ => ApplicationValidationMessages.PasswordMismatch);
			});
		}
	}
}
