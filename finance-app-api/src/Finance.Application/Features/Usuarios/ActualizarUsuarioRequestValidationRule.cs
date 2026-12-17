using Finance.Application.Sdk.Validations;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>
	/// Rules to update a user: id and editable data, without the password (same as <c>Usuario.Actualizar</c>).
	/// </summary>
	public class ActualizarUsuarioRequestValidationRule : UsuarioValidationRule
	{
		/// <summary>Applies the RuleSet <see cref="ValidationRuleSets.PARA_MODIFICAR"/> by default.</summary>
		public ActualizarUsuarioRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.PARA_MODIFICAR);
		}
	}
}
