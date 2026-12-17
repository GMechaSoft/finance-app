using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Compras;

/// <summary>
/// First validation of a purchase, with the same limits as <see cref="NotaContable"/> and <see cref="PlanDeCuotas"/>.
/// </summary>
internal class CompraValidationRules : AbstractValidator<DatosCompra>
{
	public CompraValidationRules()
	{
		RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
		{
			RuleFor(c => c.Valor)
				.NotNull().WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(c.Valor)))
				.GreaterThan(0).WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.MayorQue, nameof(c.Valor), 0));
			RuleFor(c => c.Fecha)
				.NotEmpty().WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(c.Fecha)));
			RuleFor(c => c.Descripcion)
				.NotEmpty().WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(c.Descripcion)))
				.MaximumLength(NotaContable.ComentarioLongitudMaxima)
				.WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nameof(c.Descripcion), NotaContable.ComentarioLongitudMaxima));
			RuleFor(c => c.NumeroCuotas)
				.NotNull().WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(c.NumeroCuotas)))
				.InclusiveBetween(1, PlanDeCuotas.NumeroCuotasMaximo)
				.WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.RangoValor, nameof(c.NumeroCuotas), 1, PlanDeCuotas.NumeroCuotasMaximo));
			RuleFor(c => c.EsAvance)
				.NotNull().WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(c.EsAvance)));
			RuleFor(c => c.Radicado)
				.MaximumLength(PlanDeCuotas.RadicadoLongitudMaxima)
				.WithMessage(c => string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nameof(c.Radicado), PlanDeCuotas.RadicadoLongitudMaxima));
		});

		RuleSet(ValidationRuleSets.PARA_CREAR, () =>
		{
			RuleFor(c => c).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			RuleFor(c => ((RegistrarCompraCommand)c).CuentaId)
				.NotEmpty().WithMessage(string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(RegistrarCompraCommand.CuentaId)));
		});

		RuleSet(ValidationRuleSets.PARA_MODIFICAR, () => RuleFor(c => c).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID));
	}
}
