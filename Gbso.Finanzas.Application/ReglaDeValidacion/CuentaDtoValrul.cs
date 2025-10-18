using FluentValidation;
using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Recursos;
using Gbso.Finanzas.Domain.Validadores;

namespace Gbso.Finanzas.Application.ValidationRule
{
	internal class CuentaDtoValrul : AbstractValidator<CuentaDto>
	{
		public CuentaDtoValrul()
		{
			RuleFor(n => n.Nombre)
				.NotEmpty().WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.Nombre)))
				.Length(CuentaParametros.NameMinLength, CuentaParametros.NameMaxLength)
				.WithMessage(_ => string.Format(RecursoDeReglaDeValidacion.NombreRango, CuentaParametros.NameMinLength, CuentaParametros.NameMaxLength));

			RuleFor(n => n.PersonaId)
				.GreaterThan(0)
				.WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.PersonaId)));

			RuleFor(n => n.Tipo)
				.IsInEnum()
				.WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadNula, nameof(x.Tipo)));

			RuleFor(n => n.Saldo)
				.GreaterThanOrEqualTo(CuentaParametros.SaldoMinValue)
				.WithMessage(_ => $"El saldo mínimo permitido es {CuentaParametros.SaldoMinValue}.");

			RuleFor(n => n.Moneda)
				.IsInEnum()
				.WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadNula, nameof(x.Moneda)));

			RuleFor(n => n.IdEntidadFinanciera)
				.NotEmpty()
				.WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.IdEntidadFinanciera)));

			RuleFor(n => n.FechaCorte)
				.Must(fecha => fecha > DateTime.MinValue)
				.WithMessage(x => string.Format(RecursoDeReglaDeValidacion.PropiedadVacia, nameof(x.FechaCorte)));

			RuleFor(n => n.Observacion)
				.MaximumLength(CuentaParametros.ObservacionMaxLength)
				.WithMessage(_ => $"La observación debe tener máximo {CuentaParametros.ObservacionMaxLength} caracteres.");
		}
	}
}
