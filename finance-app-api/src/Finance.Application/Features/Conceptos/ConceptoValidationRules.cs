using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Conceptos;

/// <summary>First validation of a concept, with the same limits as <see cref="Concepto"/>.</summary>
internal class ConceptoValidationRules : AbstractValidator<DatosConcepto>
{
	public ConceptoValidationRules()
	{
		RuleSet(ValidationRuleSets.SOLO_ID, () =>
		{
			RuleFor(x => x.Id)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Id)));
		});

		RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
		{
			RuleFor(x => x.Nombre)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Nombre)))
				.Length(Concepto.NombreLongitudMinima, Concepto.NombreLongitudMaxima)
				.WithMessage(_ => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreRango, Concepto.NombreLongitudMinima, Concepto.NombreLongitudMaxima));
		});

		RuleSet(ValidationRuleSets.PARA_CREAR, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			RuleFor(x => x.CategoriaId)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.CategoriaId)));
		});

		RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
		});
	}
}
