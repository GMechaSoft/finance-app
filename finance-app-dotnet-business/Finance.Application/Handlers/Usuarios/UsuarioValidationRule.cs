using FluentValidation;
using Finance.Application.ValidationRule;
using Finance.Domain.Recursos;
using Finance.Application.Dtos;

namespace Finance.Application.ValidationRules
{
	public class UsuarioValidationRule : AbstractValidator<UsuarioDto>
	{
		public static readonly string VALIDAR_CREDENCIALES = "VALIDAR_CREDENCIALES";
		public UsuarioValidationRule()
		{
			RuleSet(ValidationRuleSets.ID, () =>
			{
				RuleFor(n => n.Id)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Name)));
			});

			RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
			{
				RuleFor(n => n.Name)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Name)))
				.Length(5, 50).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreRango, 5, 50));

				RuleFor(n => n.UserName)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.UserName)))
				.Length(10, 15).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreUsuarioRango, 10, 15));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Contrasenia)))
				.Length(10, 20).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.ContraseniaRango, 10, 20));
			});

			RuleSet(VALIDAR_CREDENCIALES, () =>
			{
				RuleFor(n => n.UserName)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.UserName)));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Contrasenia)));
			});
		}
	}
}

