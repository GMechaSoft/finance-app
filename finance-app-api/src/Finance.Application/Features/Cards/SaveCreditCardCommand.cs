using Finance.Domain.Models;
using MediatR;

namespace Finance.Application.Features.Cards;

/// <summary>Stores the card data of an account, or replaces it. Any field may be missing: the validators report it.</summary>
public sealed record SaveCreditCardCommand : IRequest<CreditCardDto>
{
	/// <summary>Account of the card; the route sets it.</summary>
	public Guid AccountId { get; init; }
	/// <summary>Day of the month in which the statement closes, from 1 to 31 (required).</summary>
	public int? ClosingDay { get; init; }
	/// <summary>Day of the month in which the payment is due, from 1 to 31 (required).</summary>
	public int? PaymentDueDay { get; init; }
	/// <summary>Credit limit (required).</summary>
	public decimal? CreditLimit { get; init; }
	/// <summary>Rate of purchases, annual or monthly (required).</summary>
	public RateInput? PurchaseRate { get; init; }
	/// <summary>Rate of cash advances, annual or monthly (required).</summary>
	public RateInput? AdvanceRate { get; init; }
}
