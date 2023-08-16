using FluentValidation;
using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Application.ValidationRule;
using Gbso.Finanzas.Domain.Recursos;

namespace Gbso.Finanzas.Application.ReglaDeValidacion
{
	internal class NotaDtoValrul : AbstractValidator<NotaDto>
	{
		public NotaDtoValrul()
		{
			RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty()
					.Must(n => n > 0);
			});

			RuleFor(n => n.Valor)
				.NotEmpty().WithMessage(n => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(n.Valor)));
			RuleFor(n => n.Tipo)
				.NotNull().WithMessage(n => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(n.Tipo)));
			RuleFor(n => n.Comentario)
				.NotEmpty().WithMessage(n => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(n.Comentario)));
			RuleFor(n => n.CuentaId)
				.NotEmpty().WithMessage(y => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(y.Id)));
		}
	}
}
