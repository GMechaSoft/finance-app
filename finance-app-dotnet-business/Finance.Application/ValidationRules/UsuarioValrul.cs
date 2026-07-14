using FluentValidation;
using Finance.Application.ValidationRule;
using Finance.Domain.Models;
using Finance.Domain.Recursos;

namespace Finance.Application.ValidationRules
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
				.Length(2, 50).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreRango, 2, 50));

				RuleFor(n => n.NombreUsuario)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.NombreUsuario)))
				.Length(3, 30).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreUsuarioRango, 3, 30));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Contrasenia)))
				.Length(64, 64).WithMessage(x => "La contraseña debe tener exactamente 64 caracteres (SHA256 hash).");

				RuleFor(n => n.Email)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Email)))
				.EmailAddress().WithMessage(x => "El formato del email no es válido.");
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
