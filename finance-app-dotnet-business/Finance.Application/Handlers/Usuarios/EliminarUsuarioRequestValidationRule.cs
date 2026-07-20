using Finance.Application.ValidationRule;

namespace Finance.Application.ValidationRules
{
	public class EliminarUsuarioRequestValidationRule : UsuarioValidationRule 
	{
		public EliminarUsuarioRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID);
		}
	}
}

