using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.Notas
{
	/// <summary>
	/// Validaciones iniciales de la nota, con los mismos límites que <see cref="NotaContable"/>.
	/// El comentario es opcional.
	/// </summary>
	internal class NotaContableValidationRules : AbstractValidator<DatosNotaContable>
	{
		public NotaContableValidationRules()
		{
			RuleSet(ValidationRuleSets.SOLO_ID, () =>
			{
				RuleFor(n => n.Id)
					.NotEmpty().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.Id)));
			});

			RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
			{
				RuleFor(n => n.Valor)
					.NotNull().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.Valor)))
					.GreaterThan(0).WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.MayorQue, nameof(n.Valor), 0));
				RuleFor(n => n.Tipo)
					.NotNull().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.Tipo)))
					.IsInEnum().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.ValorNoValido, nameof(n.Tipo)));
				// NotEmpty rejects both a missing date and DateOnly.MinValue.
				RuleFor(n => n.Fecha)
					.NotEmpty().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.Fecha)));
				RuleFor(n => n.Comentario)
					.MaximumLength(NotaContable.ComentarioLongitudMaxima)
					.WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nameof(n.Comentario), NotaContable.ComentarioLongitudMaxima));
			});

			RuleSet(ValidationRuleSets.PARA_CREAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
				RuleFor(n => n.CuentaId)
					.NotEmpty().WithMessage(n => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(n.CuentaId)));
			});

			// Same as NotaContable.Actualizar: the account does not change.
			RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
			{
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
				RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			});
		}
	}
}
