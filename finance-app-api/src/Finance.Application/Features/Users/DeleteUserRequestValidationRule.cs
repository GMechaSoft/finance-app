using Finance.Application.Sdk.Validations;

namespace Finance.Application.Features.Users
{
	/// <summary>Validation rules to delete a user: only the id.</summary>
	public class DeleteUserRequestValidationRule : UserValidationRule
	{
		/// <summary>Registers the rules.</summary>
		public DeleteUserRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID_ONLY);
		}
	}
}

