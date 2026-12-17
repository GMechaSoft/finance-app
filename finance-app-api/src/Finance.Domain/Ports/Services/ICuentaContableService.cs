using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="CuentaContable"/>. Every method works only on the accounts of <c>usuarioId</c>
	/// (those of its persons): an account or person of another user is reported as missing.
	/// </summary>
	public interface ICuentaContableService
	{
		/// <summary>Stores a new account for a person of the user.</summary>
		/// <returns>The stored account, with its id.</returns>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user, or the financial entity is not in the catalog.</exception>
		Task<CuentaContable> RegistrarAsync(Guid usuarioId, CuentaContable cuenta, CancellationToken cancellationToken = default);

		/// <summary>Gets an account of the user.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task<CuentaContable> ObtenerPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Gets every account of the user, or only those of one of its persons.</summary>
		/// <exception cref="NotFoundException">A person is given and it does not exist or belongs to another user.</exception>
		Task<CuentaContable[]> ListarAsync(Guid usuarioId, Guid? personaId = null, CancellationToken cancellationToken = default);

		/// <summary>Updates the editable data of an account of the user (see <see cref="CuentaContable.Actualizar"/>).</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user, or the new financial entity is not in the catalog.</exception>
		/// <exception cref="ValidationSetException">The data is invalid, or the new type does not allow the current balance.</exception>
		/// <exception cref="ConflictException">The account has card data and the new type is not <see cref="TipoCuenta.Credito"/>.</exception>
		Task<CuentaContable> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, TipoCuenta? tipo, Moneda? moneda, Guid? idEntidadFinanciera, DateOnly? fechaCorte, string? observacion, CancellationToken cancellationToken = default);

		/// <summary>
		/// Recomputes the balance of an account of the user from its opening balance and its stored notes
		/// (see <see cref="CuentaContable.RecalcularSaldo"/>), and stores it.
		/// </summary>
		/// <returns>The account with the recomputed balance.</returns>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task<CuentaContable> RecalcularSaldoAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Deletes an account of the user that has no notes, with its card data.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account still has notes.</exception>
		Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);
	}
}
