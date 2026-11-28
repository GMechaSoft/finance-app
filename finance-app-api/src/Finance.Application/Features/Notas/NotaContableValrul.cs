using Finance.Application.ValidationRule;
using Finance.Application.Resources;
using FluentValidation;

namespace Finance.Application.Features.Notas
{
	internal class NotaContableValrul : AbstractValidator<NotaContableDto>
	{
		public NotaContableValrul()
		{
			RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty()
					.Must(n => n > 0);
			});

			RuleFor(n => n.Valor)
				.NotEmpty().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.Valor)));
			RuleFor(n => n.Tipo)
				.NotNull().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.Tipo)));
			RuleFor(n => n.Comentario)
				.NotEmpty().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.Comentario)));
			RuleFor(n => n.CuentaId)
				.NotEmpty().WithMessage(y => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(y.Id)));
		}
	}
}
