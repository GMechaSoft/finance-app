using Finance.Application.Sdk.Validations;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>
	/// Reglas para actualizar un usuario: id y datos editables, sin la contraseña (igual que <c>Usuario.Actualizar</c>).
	/// </summary>
	public class ActualizarUsuarioRequestValidationRule : UsuarioValidationRule
	{
		/// <summary>Aplica el RuleSet <see cref="ValidationRuleSets.PARA_MODIFICAR"/> por defecto.</summary>
		public ActualizarUsuarioRequestValidationRule()
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.PARA_MODIFICAR);
		}
	}
}
