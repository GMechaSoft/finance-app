using FluentValidation;
using Gbso.Finanzas.Application.Dtos;

namespace Gbso.Finanzas.Application.ValidationRule
{
	internal class CuentaDtoValrul : AbstractValidator<CuentaDto>
	{
		public CuentaDtoValrul()
		{
			//RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			//{
			//	RuleFor(n => n.Id)
			//		.NotEmpty()
			//		.Must(n => n > 0);
			//});

			//RuleFor(n => n.Tipo)
			//	.NotNull().WithMessage(n => string.Format(RecursoDeReglaDeValidacion.PropiedadNula, nameof(n.Tipo)));
			//RuleFor(n => n.ValorInicial)
			//	.NotEmpty().WithMessage(n => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(n.ValorInicial)));
			//RuleFor(n => n.PersonaId)
			//	.Empty().WithMessage(n => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(n.PersonaId)));
			//RuleFor(n => n.PersonaId)
			//	.Empty().WithMessage(n => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(n.PersonaId)));
		}
	}
}
