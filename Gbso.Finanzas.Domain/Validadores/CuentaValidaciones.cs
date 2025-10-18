using Clean.Sdk.Domain.Validations;
using Gbso.Finanzas.Domain.Model;

namespace Gbso.Finanzas.Domain.Validadores
{
	public static class CuentaValidaciones
	{
		public static ValidationSet ValidarNuevoRegistro(this CuentaContable cuenta)
		{
			ValidationSet validationSet = new ValidationSet(MensajesDeValidacion.EntidadInvalidaParaCrear);

			validationSet
				.AddIsNotEmptyOrWhiteSpaceValidation(cuenta.Nombre,
					MensajesDeValidacion.DatoRequerido, nameof(cuenta.Nombre))
				.AddLengthBetweenValidation(cuenta.Nombre, CuentaParametros.NameMinLength, CuentaParametros.NameMaxLength,
					MensajesDeValidacion.RangoCaracteres, nameof(cuenta.Nombre), CuentaParametros.NameMinLength, CuentaParametros.NameMaxLength)
				.AddValidation(cuenta.Saldo,
					saldo => saldo >= CuentaParametros.SaldoMinValue,
					MensajesDeValidacion.RangoValor, nameof(cuenta.Saldo), CuentaParametros.SaldoMinValue, "Sin límite superior")
				.AddValidation(cuenta.Moneda,
					moneda => Enum.IsDefined(typeof(Moneda), moneda),
					MensajesDeValidacion.DatoRequerido, nameof(cuenta.Moneda))
				.AddValidation(cuenta.IdEntdadFinanciera,
					id => id != Guid.Empty,
					MensajesDeValidacion.DatoRequerido, nameof(cuenta.IdEntdadFinanciera))
				.AddValidation(cuenta.FechaCorte,
					fecha => fecha > DateTime.MinValue,
					MensajesDeValidacion.DatoRequerido, nameof(cuenta.FechaCorte))
				.AddValidation(cuenta.Observacion,
					obs => string.IsNullOrWhiteSpace(obs) || obs.Length <= CuentaParametros.ObservacionMaxLength,
					MensajesDeValidacion.RangoCaracteres, nameof(cuenta.Observacion), 0, CuentaParametros.ObservacionMaxLength);

			return validationSet;
		}

		public static ValidationSet ValidarActualizacion(this CuentaContable cliente)
		{
			ValidationSet ValidationResult = cliente.ValidarNuevoRegistro();
			ValidationResult.SetErrorMessage(MensajesDeValidacion.EntidadInvalidaParaActualizar)
				.AddValidation(cliente.Id,
					id => id != default, string.Format(MensajesDeValidacion.DatoRequerido, nameof(cliente.Id)));
			return ValidationResult;
		}
	}
}