using Finance.Application.ValidationRule;
using Finance.Application.Resources;
using FluentValidation;

namespace Finance.Application.Features.Usuarios
{
	public class UsuarioValidationRule : AbstractValidator<UsuarioDto>
	{
		public static readonly string VALIDAR_CREDENCIALES = "VALIDAR_CREDENCIALES";
		public UsuarioValidationRule()
		{
			RuleSet(ValidationRuleSets.SOLO_ID, () =>
			{
				RuleFor(n => n.Id)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Name)));
			});

			RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
			{
				RuleFor(n => n.Name)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Name)))
				.Length(5, 50).WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreRango, 5, 50));

				RuleFor(n => n.UserName)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.UserName)))
				.Length(10, 15).WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreUsuarioRango, 10, 15));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Contrasenia)))
				.Length(10, 20).WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.ContraseniaRango, 10, 20));
			});

			RuleSet(VALIDAR_CREDENCIALES, () =>
			{
				RuleFor(n => n.UserName)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.UserName)));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Contrasenia)));
			});

			RuleSet(ValidationRuleSets.PARA_CREAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: VALIDAR_CREDENCIALES);
			});

			RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: VALIDAR_CREDENCIALES);
			});
		}
	}
}

