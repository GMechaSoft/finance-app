using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using FluentValidation;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>
	/// Rules of the registration: those of <see cref="UsuarioValidationRule"/> to create, plus the password confirmation.
	/// </summary>
	public sealed class RegistrarUsuarioCommandValidationRule : AbstractValidator<RegistrarUsuarioCommand>
	{
		/// <summary>Defines the RuleSet <see cref="ValidationRuleSets.PARA_CREAR"/>.</summary>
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
