using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Statements of the credit cards of <c>usuarioId</c>. A statement is paid with a transfer to the account of the card
	/// (<see cref="INotaContableService.TransferirAsync"/>); any other credit of the card also counts as a payment.
	/// </summary>
	public interface IExtractoTarjetaService
	{
		/// <summary>Gets the statement that bills a date.</summary>
		/// <param name="usuarioId">User that asks for it.</param>
		/// <param name="cuentaId">Account of the card.</param>
		/// <param name="fecha">Any date of the statement; without it, the last one closed.</param>
		/// <param name="hoy">Current date.</param>
		/// <param name="cancellationToken">Token to cancel the operation.</param>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a credit card, or its card data is missing.</exception>
		Task<ExtractoTarjeta> ObtenerAsync(Guid usuarioId, Guid cuentaId, DateOnly? fecha, DateOnly hoy, CancellationToken cancellationToken = default);

		/// <summary>
		/// Charges the interest of a closed statement to the balance of the card, with one debit note. If it is repeated, the
		/// note takes the current interest, so a purchase corrected later can be reflected.
		/// </summary>
		/// <param name="usuarioId">User that asks for it.</param>
		/// <param name="cuentaId">Account of the card.</param>
		/// <param name="fecha">Any date of the statement; without it, the last one closed.</param>
		/// <param name="hoy">Current date.</param>
		/// <param name="cancellationToken">Token to cancel the operation.</param>
		/// <returns>The statement after the change.</returns>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The statement has not closed, the account is not a credit card, or its card data is missing.</exception>
		Task<ExtractoTarjeta> RegistrarInteresesAsync(Guid usuarioId, Guid cuentaId, DateOnly? fecha, DateOnly hoy, CancellationToken cancellationToken = default);
	}
}
