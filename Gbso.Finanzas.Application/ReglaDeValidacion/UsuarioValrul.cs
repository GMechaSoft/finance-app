using FluentValidation;
using Gbso.Finanzas.Application.ValidationRule;
using Gbso.Finanzas.Domain.Modelo;
using Gbso.Finanzas.Domain.Recursos;

namespace Gbso.Finanzas.Application.ReglaDeValidacion
{
	public class UsuarioValrul : AbstractValidator<Usuario>
	{
		public static readonly string VALIDAR_CREDENCIALES = "VALIDAR_CREDENCIALES";
		public UsuarioValrul()
		{
			RuleSet(ValidationRuleSets.ID, () =>
			{
				RuleFor(n => n.Id)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Nombre)));
			});

			RuleSet(ValidationRuleSets.PARA_CREAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			});

			RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID);

				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			});

			RuleSet(ValidationRuleSets.PARA_ELIMINAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.ID);
			});

			RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
			{
				RuleFor(n => n.Nombre)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Nombre)))
				.Length(5, 50).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreRango, 5, 50));

				RuleFor(n => n.NombreUsuario)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.NombreUsuario)))
				.Length(10, 15).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreUsuarioRango, 10, 15));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Contrasenia)))
				.Length(10, 20).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.ContraseniaRango, 10, 20));
			});

			RuleSet(VALIDAR_CREDENCIALES, () =>
			{
				RuleFor(n => n.NombreUsuario)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.NombreUsuario)));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Contrasenia)));
			});
		}
	}
}
