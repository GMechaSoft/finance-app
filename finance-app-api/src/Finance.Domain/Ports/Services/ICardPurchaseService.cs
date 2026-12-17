using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Purchases and cash advances of the credit cards of <c>userId</c>. Each one is a debit note, so it also moves the
	/// balance of the card, and it is deleted with <see cref="INoteService.DeleteAsync"/>.
	/// </summary>
	public interface ICardPurchaseService
	{
		/// <summary>Lists the purchases of a card, newest first: every debit, also those registered without instalments.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a credit card, or its card data is missing.</exception>
		Task<CardPurchase[]> ListAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default);

		/// <summary>Registers a purchase. Without a monthly rate in the plan, it takes the one of the card.</summary>
		/// <exception cref="NotFoundException">The account, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a credit card, or its card data is missing.</exception>
		/// <exception cref="ValidationSetException">The data is invalid.</exception>
		Task<CardPurchase> CreateAsync(
			Guid userId, Guid accountId, decimal? amount, DateOnly? date, string? description, PlanInput plan, Guid? categoryId, Guid? conceptId, CancellationToken cancellationToken = default);

		/// <summary>Corrects a purchase, or defers to instalments a debit that had none.</summary>
		/// <param name="userId">User that asks for it.</param>
		/// <param name="id">Id of the debit note.</param>
		/// <param name="amount">Total value.</param>
		/// <param name="date">Date of the purchase.</param>
		/// <param name="description">Description.</param>
		/// <param name="plan">New plan; without a monthly rate, it takes the one of the card.</param>
		/// <param name="categoryId">Category, if any.</param>
		/// <param name="conceptId">Concept, if any.</param>
		/// <param name="cancellationToken">Token to cancel the operation.</param>
		/// <exception cref="NotFoundException">The note, the category or the concept does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The note is a payment, its account is not a credit card, or its card data is missing.</exception>
		/// <exception cref="ValidationSetException">The data is invalid.</exception>
		Task<CardPurchase> UpdateAsync(
			Guid userId, Guid id, decimal? amount, DateOnly? date, string? description, PlanInput plan, Guid? categoryId, Guid? conceptId, CancellationToken cancellationToken = default);
	}
}
