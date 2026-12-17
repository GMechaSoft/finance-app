using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Categorias;

/// <summary>First validation of a category, with the same limits as <see cref="Categoria"/>.</summary>
internal class CategoriaValidationRules : AbstractValidator<DatosCategoria>
{
	public CategoriaValidationRules()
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
				.Length(Categoria.NombreLongitudMinima, Categoria.NombreLongitudMaxima)
				.WithMessage(_ => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreRango, Categoria.NombreLongitudMinima, Categoria.NombreLongitudMaxima));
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
}
