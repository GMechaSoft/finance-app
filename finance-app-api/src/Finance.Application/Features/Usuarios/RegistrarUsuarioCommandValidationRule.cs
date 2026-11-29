using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using FluentValidation;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>
	/// Reglas del registro: las de <see cref="UsuarioValidationRule"/> para crear, más la confirmación de la contraseña.
	/// </summary>
	public sealed class RegistrarUsuarioCommandValidationRule : AbstractValidator<RegistrarUsuarioCommand>
	{
		/// <summary>Define el RuleSet <see cref="ValidationRuleSets.PARA_CREAR"/>.</summary>
		public RegistrarUsuarioCommandValidationRule()
		{
			RuleSet(ValidationRuleSets.PARA_CREAR, () =>
			{
				RuleFor(x => x).SetValidator(new UsuarioValidationRule(), ruleSets: ValidationRuleSets.PARA_CREAR);
				RuleFor(x => x.ConfirmContrasenia)
					.Equal(x => x.Contrasenia).WithMessage(_ => RecursosDeReglasDeValidacionDeAplicacion.ContraseniaNoCoincide);
			});
		}
	}
}
