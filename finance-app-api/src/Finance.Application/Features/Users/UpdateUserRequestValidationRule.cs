using Finance.Application.Sdk.Validations;

namespace Finance.Application.Features.Users
{
	/// <summary>
	/// Rules to update a user: id and editable data, without the password (same as <c>User.Update</c>).
	/// </summary>
	public class UpdateUserRequestValidationRule : UserValidationRule
	{
		/// <summary>Applies the RuleSet <see cref="ValidationRuleSets.FOR_UPDATE"/> by default.</summary>
		public UpdateUserRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.FOR_UPDATE);
		}
	}
}
