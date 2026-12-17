using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="NotaContable"/>. Every change to a note moves the balance of its account
	/// in the same unit of work, so the note and the balance are stored together or not at all.
	/// Every method works only on the notes of <c>usuarioId</c>: a note or account of another user is reported as missing.
	/// </summary>
	public interface INotaContableService
	{
		/// <summary>Stores a new note on an account of the user and applies it to the balance.</summary>
		/// <returns>The stored note, with its id.</returns>
		/// <exception cref="NotFoundException">The account, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below the minimum of the account type, the category or the concept is inactive, or they do not match.</exception>
		Task<NotaContable> RegistrarAsync(Guid usuarioId, NotaContable nota, CancellationToken cancellationToken = default);

		/// <summary>
		/// Moves money between two accounts of the user: stores a debit note in the origin and a credit note in the
		/// destination, linked, with the same value, date and comment, and applies both to the balances. Towards a
		/// liability (card or loan) it is a payment, which reduces the debt.
		/// </summary>
		/// <returns>The two stored notes.</returns>
		/// <exception cref="NotFoundException">One of the accounts does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The data is invalid, both accounts are the same one or have different currencies, or the balance of the origin would drop below the minimum of its type.</exception>
		Task<(NotaContable Origen, NotaContable Destino)> TransferirAsync(Guid usuarioId, Guid cuentaOrigenId, Guid cuentaDestinoId, decimal? valor, DateOnly? fecha, string? comentario, CancellationToken cancellationToken = default);

		/// <summary>Gets a note of the user.</summary>
		/// <exception cref="NotFoundException">The note does not exist or belongs to another user.</exception>
		Task<NotaContable> ObtenerPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Gets every note of the user, or only those of one of its accounts, newest first.</summary>
		/// <exception cref="NotFoundException">An account is given and it does not exist or belongs to another user.</exception>
		Task<NotaContable[]> ListarAsync(Guid usuarioId, Guid? cuentaId = null, CancellationToken cancellationToken = default);

		/// <summary>Corrects a note of the user (see <see cref="NotaContable.Actualizar"/>) and its effect on the balance.</summary>
		/// <remarks>
		/// An inactive category or concept is only rejected when it is a new choice: a note keeps the one it has.
		/// In a transfer, the value, the date and the comment also change in the other note and its balance; the category
		/// and the concept are of each note, and the type cannot change.
		/// A card purchase keeps its instalments when <paramref name="plan"/> is missing.
		/// </remarks>
		/// <exception cref="NotFoundException">The note, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The data is invalid or the balance would drop below the minimum.</exception>
		Task<NotaContable> ActualizarAsync(Guid usuarioId, Guid id, decimal? valor, TipoNota? tipo, DateOnly? fecha, string? comentario, Guid? categoriaId, Guid? conceptoId, PlanIngresado? plan = null, CancellationToken cancellationToken = default);

		/// <summary>Deletes a note of the user and removes its effect from the balance. In a transfer, the other note is deleted as well.</summary>
		/// <exception cref="NotFoundException">The note does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below the minimum.</exception>
		Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);
	}
}
