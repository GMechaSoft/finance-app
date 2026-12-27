using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="ScheduledMovement"/> (ADR-0022). A plan moves no balance until it is done. Every method
	/// works only on the plans of <c>userId</c>: one of another user is reported as missing.
	/// </summary>
	public interface IScheduledMovementService
	{
		/// <summary>Stores a new pending plan.</summary>
		/// <exception cref="NotFoundException">An account, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ValidationSetException">The category or the concept is inactive, or they do not match.</exception>
		Task<ScheduledMovement> CreateAsync(ScheduledMovement plan, CancellationToken cancellationToken = default);

		/// <summary>Gets a plan of the user.</summary>
		/// <exception cref="NotFoundException">The plan does not exist or belongs to another user.</exception>
		Task<ScheduledMovement> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Gets the plans of the user, oldest first: those of a month (any day of it), those that use an account as origin
		/// or destination, and only the done or only the pending ones. A missing filter does not restrict.
		/// </summary>
		/// <exception cref="NotFoundException">An account is given and it does not exist or belongs to another user.</exception>
		Task<ScheduledMovement[]> ListAsync(Guid userId, DateOnly? month, Guid? accountId, bool? done, CancellationToken cancellationToken = default);

		/// <summary>Changes every editable value of a pending plan (see <see cref="ScheduledMovement.Update"/>).</summary>
		/// <exception cref="NotFoundException">The plan, an account, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The plan is done: what happened is corrected in its note.</exception>
		/// <exception cref="ValidationSetException">The data is invalid.</exception>
		Task<ScheduledMovement> UpdateAsync(Guid userId, Guid id, ScheduledMovementKind? kind, DateOnly? date, decimal? amount, bool? isEstimate, bool? isPreviousMonth,
			string? comment, Guid? accountId, Guid? destinationAccountId, Guid? categoryId, Guid? conceptId, CancellationToken cancellationToken = default);

		/// <summary>Deletes a plan of the user. A done plan's note stays: it is what happened.</summary>
		/// <exception cref="NotFoundException">The plan does not exist or belongs to another user.</exception>
		Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Marks a pending plan done: stores its note (an income or expense) or its transfer with the real amount, date and
		/// accounts, copies its category, concept and comment, and links the plan to the note, all in one unit of work.
		/// </summary>
		/// <param name="userId">The owner.</param>
		/// <param name="id">The plan.</param>
		/// <param name="amount">Real amount.</param>
		/// <param name="date">Day it happened.</param>
		/// <param name="accountId">Account of the note; the origin of a transfer.</param>
		/// <param name="destinationAccountId">Destination of a transfer; <see langword="null"/> otherwise.</param>
		/// <param name="today">The day it is marked done.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The plan, done.</returns>
		/// <exception cref="NotFoundException">The plan or an account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The plan is already done.</exception>
		/// <exception cref="ValidationSetException">An account is missing, the data is invalid, or a balance rule of the account is broken.</exception>
		Task<ScheduledMovement> MarkDoneAsync(Guid userId, Guid id, decimal? amount, DateOnly? date, Guid? accountId, Guid? destinationAccountId, DateOnly today, CancellationToken cancellationToken = default);
	}
}
