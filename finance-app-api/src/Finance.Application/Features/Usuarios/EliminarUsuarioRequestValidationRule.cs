using Finance.Application.Sdk.Validations;

namespace Finance.Application.Features.Usuarios
{
	public class EliminarUsuarioRequestValidationRule : UsuarioValidationRule
	{
		public EliminarUsuarioRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
		}
	}
}

