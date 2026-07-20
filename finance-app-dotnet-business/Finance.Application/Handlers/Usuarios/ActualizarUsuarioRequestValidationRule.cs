using Finance.Application.ValidationRule;

namespace Finance.Application.ValidationRules
{
	public class ActualizarUsuarioRequestValidationRule : UsuarioValidationRule 
	{
		public ActualizarUsuarioRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID);
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			RuleFor(x => x).SetValidator(this, ruleSets: VALIDAR_CREDENCIALES);
		}
	}
}

