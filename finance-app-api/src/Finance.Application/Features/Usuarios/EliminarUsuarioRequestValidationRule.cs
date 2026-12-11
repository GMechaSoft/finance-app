using Finance.Application.Sdk.Validations;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>Validation rules to delete a user: only the id.</summary>
	public class EliminarUsuarioRequestValidationRule : UsuarioValidationRule
	{
		/// <summary>Registers the rules.</summary>
		public EliminarUsuarioRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
		}
	}
}

