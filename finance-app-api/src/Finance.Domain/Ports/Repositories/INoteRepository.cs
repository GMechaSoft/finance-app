using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>A note belongs to the user that owns its account. Lists come newest first (date, then id).</remarks>
	public interface INoteRepository : IRepository<Note>, IUserOwnedRepository<Note>
	{
		/// <summary>Gets the notes of an account.</summary>
		Task<Note[]> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether the account has at least one note.</summary>
		Task<bool> AnyByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether at least one note uses the category.</summary>
		Task<bool> AnyByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether at least one note uses the concept.</summary>
		Task<bool> AnyByConceptIdAsync(Guid conceptId, CancellationToken cancellationToken = default);

		/// <summary>Gets the other note of a transfer, or <see langword="null"/> if it is missing.</summary>
		/// <param name="transferId">The transfer (<see cref="Note.TransferId"/>).</param>
		/// <param name="noteId">The note already at hand.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task<Note?> GetCounterpartAsync(Guid transferId, Guid noteId, CancellationToken cancellationToken = default);

		/// <summary>Sum of <see cref="Note.SignedAmount"/> of every stored note of an account; 0 if it has none.</summary>
		Task<decimal> SumMovementsAsync(Guid accountId, CancellationToken cancellationToken = default);
	}
}
