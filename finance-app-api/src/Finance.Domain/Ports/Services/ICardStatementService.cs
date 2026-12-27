using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Statements of the credit cards of <c>userId</c>. A statement is paid with a transfer to the account of the card
	/// (<see cref="INoteService.TransferAsync"/>); any other credit of the card also counts as a payment.
	/// </summary>
	public interface ICardStatementService
	{
		/// <summary>Gets the statement that bills a date.</summary>
		/// <param name="userId">User that asks for it.</param>
		/// <param name="accountId">Account of the card.</param>
		/// <param name="date">Any date of the statement; without it, the last one closed.</param>
		/// <param name="today">Current date.</param>
		/// <param name="cancellationToken">Token to cancel the operation.</param>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a credit card, or its card data is missing.</exception>
		Task<CardStatement> GetAsync(Guid userId, Guid accountId, DateOnly? date, DateOnly today, CancellationToken cancellationToken = default);

		/// <summary>
		/// Charges the interest of a closed statement to the balance of the card, with one debit note. If it is repeated, the
		/// note takes the current interest, so a purchase corrected later can be reflected.
		/// </summary>
		/// <param name="userId">User that asks for it.</param>
		/// <param name="accountId">Account of the card.</param>
		/// <param name="date">Any date of the statement; without it, the last one closed.</param>
		/// <param name="today">Current date.</param>
		/// <param name="cancellationToken">Token to cancel the operation.</param>
		/// <returns>The statement after the change.</returns>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The statement has not closed, the account is not a credit card, or its card data is missing.</exception>
		Task<CardStatement> RegisterInterestAsync(Guid userId, Guid accountId, DateOnly? date, DateOnly today, CancellationToken cancellationToken = default);

		/// <summary>
		/// Schedules the payment of a statement (ADR-0022): a pending transfer to the card for what is left to pay, dated on
		/// its payment due date, with no origin yet. Nothing links it to the statement afterwards.
		/// </summary>
		/// <param name="userId">User that asks for it.</param>
		/// <param name="accountId">Account of the card.</param>
		/// <param name="date">Any date of the statement; without it, the last one closed.</param>
		/// <param name="today">Current date.</param>
		/// <param name="cancellationToken">Token to cancel the operation.</param>
		/// <returns>The scheduled transfer.</returns>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a credit card, or its card data is missing.</exception>
		/// <exception cref="ValidationSetException">Nothing is left to pay on the statement.</exception>
		Task<ScheduledMovement> SchedulePaymentAsync(Guid userId, Guid accountId, DateOnly? date, DateOnly today, CancellationToken cancellationToken = default);
	}
}
