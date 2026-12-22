using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Note"/>. Every change to a note moves the balance of its account
	/// in the same unit of work, so the note and the balance are stored together or not at all.
	/// Every method works only on the notes of <c>userId</c>: a note or account of another user is reported as missing.
	/// </summary>
	public interface INoteService
	{
		/// <summary>Stores a new note on an account of the user and applies it to the balance.</summary>
		/// <returns>The stored note, with its id.</returns>
		/// <exception cref="NotFoundException">The account, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below the minimum of the account type, the category or the concept is inactive, or they do not match.</exception>
		Task<Note> CreateAsync(Guid userId, Note note, CancellationToken cancellationToken = default);

		/// <summary>
		/// Moves money between two accounts of the user: stores a debit note in the origin and a credit note in the
		/// destination, linked, with the same value, date and comment, and applies both to the balances. Towards a
		/// liability (card or loan) it is a payment, which reduces the debt.
		/// </summary>
		/// <returns>The two stored notes.</returns>
		/// <exception cref="NotFoundException">One of the accounts does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The data is invalid, both accounts are the same one or have different currencies, or the balance of the origin would drop below the minimum of its type.</exception>
		Task<(Note Source, Note Destination)> TransferAsync(Guid userId, Guid sourceAccountId, Guid destinationAccountId, decimal? amount, DateOnly? date, string? comment, CancellationToken cancellationToken = default);

		/// <summary>
		/// Stores an early payment of principal and lowers what is owed. With a source account it is a transfer from it.
		/// </summary>
		/// <param name="userId">Owner of the accounts.</param>
		/// <param name="prepayment">The credit note built with <see cref="Note.ForPrepayment"/>.</param>
		/// <param name="sourceAccountId">Account the money comes from; null to register it only on the card or loan.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <exception cref="NotFoundException">An account or the purchase does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account takes no early payments, or lacks its card or loan data.</exception>
		/// <exception cref="ValidationSetException">It does not fit what is left, or the source account cannot pay it.</exception>
		Task<Note> PrepayAsync(Guid userId, Note prepayment, Guid? sourceAccountId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Stores what a pending plan becomes (ADR-0022): a credit or debit note for an income or expense, or a transfer,
		/// with the real amount, date and accounts and the plan's category, concept and comment. Marks the plan done,
		/// linked to the note (the debit of a transfer), in the same unit of work. The note knows nothing about the plan.
		/// </summary>
		/// <param name="userId">The owner of the plan and the accounts.</param>
		/// <param name="plan">The plan, loaded for the user.</param>
		/// <param name="amount">Real amount.</param>
		/// <param name="date">Day it happened.</param>
		/// <param name="accountId">Account of the note; the origin of a transfer.</param>
		/// <param name="destinationAccountId">Destination of a transfer; <see langword="null"/> otherwise.</param>
		/// <param name="today">Day it is marked done.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The plan, done.</returns>
		/// <exception cref="NotFoundException">An account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The plan is already done.</exception>
		/// <exception cref="ValidationSetException">An account is missing, the data is invalid, or a balance rule is broken.</exception>
		Task<ScheduledMovement> RegisterScheduledAsync(Guid userId, ScheduledMovement plan, decimal? amount, DateOnly? date, Guid? accountId, Guid? destinationAccountId, DateOnly today, CancellationToken cancellationToken = default);

		/// <summary>Gets a note of the user.</summary>
		/// <exception cref="NotFoundException">The note does not exist or belongs to another user.</exception>
		Task<Note> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Gets every note of the user, or only those of one of its accounts, newest first.</summary>
		/// <exception cref="NotFoundException">An account is given and it does not exist or belongs to another user.</exception>
		Task<Note[]> ListAsync(Guid userId, Guid? accountId = null, CancellationToken cancellationToken = default);

		/// <summary>Corrects a note of the user (see <see cref="Note.Update"/>) and its effect on the balance.</summary>
		/// <remarks>
		/// An inactive category or concept is only rejected when it is a new choice: a note keeps the one it has.
		/// In a transfer, the value, the date and the comment also change in the other note and its balance; the category
		/// and the concept are of each note, and the type cannot change.
		/// A card purchase keeps its instalments when <paramref name="plan"/> is missing.
		/// </remarks>
		/// <exception cref="NotFoundException">The note, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The data is invalid or the balance would drop below the minimum.</exception>
		Task<Note> UpdateAsync(Guid userId, Guid id, decimal? amount, NoteType? type, DateOnly? date, string? comment, Guid? categoryId, Guid? conceptId, PlanInput? plan = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deletes a note of the user and removes its effect from the balance. In a transfer, the other note is deleted as well.
		/// A plan done with the note becomes pending again.
		/// </summary>
		/// <exception cref="NotFoundException">The note does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below the minimum.</exception>
		Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
	}
}
