using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>Early payments of principal on a card purchase or a loan (docs/adr/0023).</summary>
	public interface IPrepaymentService
	{
		/// <summary>Shows what each way of applying an early payment leaves, without storing anything.</summary>
		/// <param name="userId">Owner of the account.</param>
		/// <param name="accountId">The card or the loan.</param>
		/// <param name="purchaseId">The card purchase it pays; null on a loan.</param>
		/// <param name="amount">Value to pay early.</param>
		/// <param name="date">Day it is paid.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <exception cref="NotFoundException">The account or the purchase does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account takes no early payments, or lacks its card or loan data.</exception>
		/// <exception cref="ValidationSetException">A value is missing or does not fit what is left.</exception>
		Task<PrepaymentOptions> PreviewAsync(Guid userId, Guid accountId, Guid? purchaseId, decimal? amount, DateOnly? date, CancellationToken cancellationToken = default);
	}
}
