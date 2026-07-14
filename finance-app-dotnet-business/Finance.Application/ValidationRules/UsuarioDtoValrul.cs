using Finance.Application.Dtos;
using Finance.Application.ValidationRule;
using Finance.Domain.Recursos;
using FluentValidation;
using FluentValidation.Results;

namespace Finance.Application.ValidationRules
{
	public class UsuarioDtoValrul : AbstractValidator<UsuarioDto>
	{
		public static readonly string VALIDAR_CREDENCIALES = "VALIDAR_CREDENCIALES";
		public UsuarioDtoValrul()
		{
			RuleSet(ValidationRuleSets.ID, () =>
			{
				RuleFor(n => n.Id)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Name)));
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
			RuleFor(n => n.Name)
			.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Name)))
			.Length(2, 50).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreRango, 2, 50))
			.Matches(@"^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$")
			.WithMessage(x => "El nombre solo puede contener letras y espacios.");

			RuleFor(n => n.UserName)
			.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.UserName)))
			.Length(3, 30).WithMessage(x => string.Format(RecursoDeReglaDeValidacion.NombreUsuarioRango, 3, 30));

			RuleFor(n => n.Email)
			.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Email)))
			.EmailAddress().WithMessage(x => "El formato del email no es válido.");

			RuleFor(n => n.Contrasenia)
			.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Contrasenia)))
			.MinimumLength(8).WithMessage(x => "La contraseña debe tener al menos 8 caracteres.")
			.Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$")
			.WithMessage(x => "La contraseña debe contener mayúscula, minúscula, número y símbolo.");
		});

			RuleSet(VALIDAR_CREDENCIALES, () =>
			{
				RuleFor(n => n.UserName)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.UserName)));

				RuleFor(n => n.Contrasenia)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Contrasenia)));
			});
		}

		public ValidationResult ValidarParaCrearORomper(UsuarioDto request)
		{
			return this.Validate(request, options => { options.IncludeRuleSets(ValidationRuleSets.PARA_CREAR); options.ThrowOnFailures(); });
		}
	}
}
