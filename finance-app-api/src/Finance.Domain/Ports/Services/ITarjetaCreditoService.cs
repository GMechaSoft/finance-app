using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="TarjetaCredito"/>. Every method works only on the accounts of <c>usuarioId</c>: one of
	/// another user is reported as missing.
	/// </summary>
	public interface ITarjetaCreditoService
	{
		/// <summary>Gets the card data of an account, with the account that holds its balance.</summary>
		/// <returns>The card is <see langword="null"/> when its data has not been stored: it is optional.</returns>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task<(CuentaContable Cuenta, TarjetaCredito? Tarjeta)> ObtenerAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken = default);

		/// <summary>Gets the card data of an account when it is needed to go on.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a credit card, or its card data is missing.</exception>
		Task<(CuentaContable Cuenta, TarjetaCredito Tarjeta)> ObtenerRequeridaAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken = default);

		/// <summary>Stores the card data of an account, or replaces it.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a credit card.</exception>
		/// <exception cref="ValidationSetException">The data is invalid.</exception>
		Task<(CuentaContable Cuenta, TarjetaCredito Tarjeta)> GuardarAsync(
			Guid usuarioId, Guid cuentaId, int? diaCorte, int? diaLimitePago, decimal? cupo, TasaIngresada? tasaCompras, TasaIngresada? tasaAvances, CancellationToken cancellationToken = default);

		/// <summary>Deletes the card data of an account, if there is any. The account stays.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task EliminarAsync(Guid usuarioId, Guid cuentaId, CancellationToken cancellationToken = default);
	}
}
