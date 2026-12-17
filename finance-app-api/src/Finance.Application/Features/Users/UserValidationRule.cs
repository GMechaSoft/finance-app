using Finance.Domain.Resources;
using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Users
{
	/// <summary>
	/// First validation of a user, before building the model. It uses the same limits as
	/// <see cref="User"/>; the domain validates again and also checks what only it knows (letters only, hash).
	/// The policy of the plaintext password lives here: the domain only receives its hash.
	/// </summary>
	public class UserValidationRule : AbstractValidator<UserDto>
	{
		/// <summary>Policy of the plaintext password.</summary>
		public static readonly string PASSWORD = "PASSWORD";

		/// <summary>Minimum length of the plaintext password.</summary>
		public const int PasswordMinLength = 10;
		/// <summary>Maximum length of the plaintext password.</summary>
		public const int PasswordMaxLength = 20;

		/// <summary>Defines the RuleSets of the user.</summary>
		public UserValidationRule()
		{
			RuleSet(ValidationRuleSets.ID_ONLY, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Id));
			});

			RuleSet(ValidationRuleSets.ALL_EXCEPT_ID, () =>
			{
				RuleFor(n => n.Name)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Name))
					.Length(User.NameMinLength, User.NameMaxLength)
					.WithMessage(_ => string.Format(ApplicationValidationMessages.NameRange, User.NameMinLength, User.NameMaxLength));

				RuleFor(n => n.UserName)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.UserName))
					.Length(User.UserNameMinLength, User.UserNameMaxLength)
					.WithMessage(_ => string.Format(ApplicationValidationMessages.UserNameRange, User.UserNameMinLength, User.UserNameMaxLength))
					.Must(userName => userName is null || !User.EsEmail(userName))
					.WithMessage(x => string.Format(ApplicationValidationMessages.InvalidFormat, FieldLabels.UserName));

				RuleFor(n => n.Email)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Email))
					.MaximumLength(User.EmailMaxLength)
					.WithMessage(x => string.Format(ApplicationValidationMessages.MaxLength, FieldLabels.Email, User.EmailMaxLength))
					.EmailAddress().WithMessage(x => string.Format(ApplicationValidationMessages.InvalidFormat, FieldLabels.Email));
			});

			RuleSet(PASSWORD, () =>
			{
				RuleFor(n => n.Password)
					.NotEmpty().WithMessage(x => string.Format(ApplicationValidationMessages.PropertyIsEmpty, FieldLabels.Password))
					.Length(PasswordMinLength, PasswordMaxLength)
					.WithMessage(_ => string.Format(ApplicationValidationMessages.PasswordRange, PasswordMinLength, PasswordMaxLength));
			});

			RuleSet(ValidationRuleSets.FOR_CREATE, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: PASSWORD);
			});

			// Same as User.Update: the password is not edited here.
			RuleSet(ValidationRuleSets.FOR_UPDATE, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID_ONLY);
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ALL_EXCEPT_ID);
			});
		}
	}
}
