using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Transferencias;

/// <summary>First validation of a transfer, with the same limits as <see cref="NotaContable"/>.</summary>
internal class TransferenciaValidationRules : AbstractValidator<TransferirCommand>
{
	public TransferenciaValidationRules()
	{
		RuleSet(ValidationRuleSets.PARA_CREAR, () =>
		{
			RuleFor(x => x.CuentaOrigenId)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.CuentaOrigenId)));
			RuleFor(x => x.CuentaDestinoId)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.CuentaDestinoId)));
			RuleFor(x => x.Valor)
				.NotNull().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Valor)))
				.GreaterThan(0).WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.MayorQue, nameof(x.Valor), 0));
			RuleFor(x => x.Fecha)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Fecha)));
			RuleFor(x => x.Comentario)
				.MaximumLength(NotaContable.ComentarioLongitudMaxima)
				.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nameof(x.Comentario), NotaContable.ComentarioLongitudMaxima));
		});
	}
}
