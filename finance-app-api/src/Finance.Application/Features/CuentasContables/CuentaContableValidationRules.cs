using Finance.Application.Resources;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using FluentValidation;

namespace Finance.Application.Features.CuentasContables;

/// <summary>
/// Validaciones iniciales de la cuenta, con los mismos límites que <see cref="CuentaContable"/>.
/// Todas las reglas están dentro de un RuleSet: el handler valida con <c>IncludeRuleSets</c>,
/// y FluentValidation no ejecuta las reglas que quedan fuera de los RuleSets pedidos.
/// </summary>
internal class CuentaContableValidationRules : AbstractValidator<DatosCuentaContable>
{
	public CuentaContableValidationRules()
	{
		RuleSet(ValidationRuleSets.SOLO_ID, () =>
		{
			RuleFor(n => n.Id)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Id)));
		});

		RuleSet(ValidationRuleSets.TODO_EXCEPTO_ID, () =>
		{
			RuleFor(n => n.Nombre)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Nombre)))
				.Length(CuentaContable.NombreLongitudMinima, CuentaContable.NombreLongitudMaxima)
				.WithMessage(_ => string.Format(RecursosDeReglasDeValidacionDeAplicacion.NombreRango, CuentaContable.NombreLongitudMinima, CuentaContable.NombreLongitudMaxima));

			RuleFor(n => n.Tipo)
				.NotNull().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Tipo)))
				.IsInEnum().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.ValorNoValido, nameof(x.Tipo)));

			RuleFor(n => n.Moneda)
				.NotNull().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Moneda)))
				.IsInEnum().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.ValorNoValido, nameof(x.Moneda)));

			RuleFor(n => n.IdEntidadFinanciera)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.IdEntidadFinanciera)));

			// NotEmpty rejects both a missing date and DateOnly.MinValue.
			RuleFor(n => n.FechaCorte)
				.NotEmpty()
				.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.FechaCorte)));

			RuleFor(n => n.Observacion)
				.MaximumLength(CuentaContable.ObservacionLongitudMaxima)
				.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.LongitudMaxima, nameof(x.Observacion), CuentaContable.ObservacionLongitudMaxima));
		});

		RuleSet(ValidationRuleSets.PARA_CREAR, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
			RuleFor(n => n.PersonaId)
				.NotEmpty().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.PersonaId)));
			// Only the opening balance: afterwards it changes through the notes. A liability (credit, debt)
			// may open with a negative balance: what is owed. The sign is only checked once the type is known.
			RuleFor(n => n.Saldo)
				.NotNull().WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.PropiedadVacia, nameof(x.Saldo)));
			RuleFor(n => n.Saldo)
				.GreaterThanOrEqualTo(CuentaContable.SaldoMinimo)
				.When(n => n.Tipo is { } tipo && Enum.IsDefined(tipo) && !tipo.AdmiteSaldoNegativo())
				.WithMessage(x => string.Format(RecursosDeReglasDeValidacionDeAplicacion.MayorOIgualQue, nameof(x.Saldo), CuentaContable.SaldoMinimo));
		});

		// Same as CuentaContable.Actualizar: neither the owner nor the balance change.
		RuleSet(ValidationRuleSets.PARA_MODIFICAR, () =>
		{
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.SOLO_ID);
			RuleFor(x => x).SetValidator(this, ruleSets: ValidationRuleSets.TODO_EXCEPTO_ID);
		});
	}
}
