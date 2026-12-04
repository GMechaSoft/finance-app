using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using FluentValidation;

namespace Finance.Application.Features.Usuarios;

/// <summary>
/// Only checks that both credentials arrive. The password policy is not applied here: a wrong password
/// must get the same answer whatever its shape.
/// </summary>
internal sealed class IniciarSesionCommandValidationRules : AbstractValidator<IniciarSesionCommand>
{
	public IniciarSesionCommandValidationRules()
	{
		RuleSet(ValidationRuleSets.PARA_CREAR, () =>
		{
			RuleFor(x => x.Identificador)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Identificador)));
			RuleFor(x => x.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Contrasenia)));
		});
	}
}
