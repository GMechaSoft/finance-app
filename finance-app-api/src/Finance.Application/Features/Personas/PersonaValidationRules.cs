using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Personas;

/// <summary>
/// First check of a person, with the same limits as <see cref="Persona"/>. The second name and surname are optional.
/// Every rule is inside a RuleSet: handlers validate with <c>IncludeRuleSets</c>.
/// </summary>
internal class PersonaValidationRules : AbstractValidator<DatosPersona>
{
	public PersonaValidationRules()
	{
		RuleSet(ValidationRuleSets.SOLO_ID, () =>
		{
			RuleFor(p => p.Id)
				.NotEmpty().WithMessage(p => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(p.Id)));
		});

		RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
		{
			Obligatorio(p => p.Nombre, nameof(DatosPersona.Nombre));
			Opcional(p => p.SegundoNombre, nameof(DatosPersona.SegundoNombre));
			Obligatorio(p => p.PrimerApellido, nameof(DatosPersona.PrimerApellido));
			Opcional(p => p.SegundoApellido, nameof(DatosPersona.SegundoApellido));
		});

		RuleSet(ValidationRuleSets.PARA_CREAR, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
		});

		RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
		});
	}

	private void Obligatorio(System.Linq.Expressions.Expression<Func<DatosPersona, string?>> campo, string nombre)
		=> RuleFor(campo)
			.NotEmpty().WithMessage(string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nombre))
			.MaximumLength(Persona.NombreLongitudMaxima)
			.WithMessage(string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nombre, Persona.NombreLongitudMaxima));

	private void Opcional(System.Linq.Expressions.Expression<Func<DatosPersona, string?>> campo, string nombre)
		=> RuleFor(campo)
			.MaximumLength(Persona.NombreLongitudMaxima)
			.WithMessage(string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nombre, Persona.NombreLongitudMaxima));
}
