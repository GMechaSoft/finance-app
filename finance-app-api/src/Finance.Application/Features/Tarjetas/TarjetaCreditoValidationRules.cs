using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Tarjetas;

/// <summary>First validation of the card data, with the same limits as <see cref="TarjetaCredito"/>.</summary>
internal class TarjetaCreditoValidationRules : AbstractValidator<GuardarTarjetaCreditoCommand>
{
	public TarjetaCreditoValidationRules()
	{
		RuleSet(ValidationRuleSets.PARA_CREAR, () =>
		{
			RuleFor(x => x.DiaCorte)
				.NotNull().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.DiaCorte)))
				.InclusiveBetween(TarjetaCredito.DiaMinimo, TarjetaCredito.DiaMaximo)
				.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.RangoValor, nameof(x.DiaCorte), TarjetaCredito.DiaMinimo, TarjetaCredito.DiaMaximo));
			RuleFor(x => x.DiaLimitePago)
				.NotNull().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.DiaLimitePago)))
				.InclusiveBetween(TarjetaCredito.DiaMinimo, TarjetaCredito.DiaMaximo)
				.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.RangoValor, nameof(x.DiaLimitePago), TarjetaCredito.DiaMinimo, TarjetaCredito.DiaMaximo));
			RuleFor(x => x.Cupo)
				.NotNull().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Cupo)))
				.GreaterThan(0).WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.MayorQue, nameof(x.Cupo), 0));
			// The range of a rate depends on how it is expressed: the domain checks it.
			RuleFor(x => x.TasaCompras)
				.Must(EstaCompleta).WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.TasaCompras)));
			RuleFor(x => x.TasaAvances)
				.Must(EstaCompleta).WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.TasaAvances)));
		});
	}

	private static bool EstaCompleta(TasaIngresada? tasa) => tasa is { Valor: not null, Tipo: not null };
}
