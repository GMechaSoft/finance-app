using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>Lists come ordered by date, then id, oldest first: what is due comes first.</remarks>
	public interface IScheduledMovementRepository : IRepository<ScheduledMovement>, IUserOwnedRepository<ScheduledMovement>
	{
		/// <summary>Gets the plans of the user that match every filter given; a missing filter does not restrict.</summary>
		/// <param name="userId">The owner.</param>
		/// <param name="from">First day of the period (inclusive).</param>
		/// <param name="to">Last day of the period (inclusive).</param>
		/// <param name="accountId">An account that is the origin or the destination of the plan.</param>
		/// <param name="done">Only the done ones (<see langword="true"/>) or only the pending ones (<see langword="false"/>).</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task<ScheduledMovement[]> ListForUserAsync(Guid userId, DateOnly? from, DateOnly? to, Guid? accountId, bool? done, CancellationToken cancellationToken = default);

		/// <summary>Gets, tracked, the plan done with that note; <see langword="null"/> if the note did not come from a plan.</summary>
		Task<ScheduledMovement?> GetByNoteIdAsync(Guid noteId, CancellationToken cancellationToken = default);

		/// <summary>Gets, tracked, the pending plans that use the account as origin or destination.</summary>
		Task<ScheduledMovement[]> GetPendingByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether any plan is classified with the category.</summary>
		Task<bool> AnyByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether any plan is classified with the concept.</summary>
		Task<bool> AnyByConceptIdAsync(Guid conceptId, CancellationToken cancellationToken = default);
	}
}
