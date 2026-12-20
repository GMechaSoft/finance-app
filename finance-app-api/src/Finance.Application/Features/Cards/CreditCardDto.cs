using Finance.Application.Features.Rates;
using Finance.Domain.Models;

namespace Finance.Application.Features.Cards;

/// <summary>Card data of an account, with what depends on its balance and on today's date.</summary>
public sealed record CreditCardDto
{
	/// <summary>Day of the month in which the statement closes.</summary>
	public int ClosingDay { get; init; }
	/// <summary>Day of the month in which the payment is due.</summary>
	public int PaymentDueDay { get; init; }
	/// <summary>Credit limit.</summary>
	public decimal CreditLimit { get; init; }
	/// <summary>What is owed now.</summary>
	public decimal OwedBalance { get; init; }
	/// <summary>Credit limit minus what is owed; negative when the card is overdrawn.</summary>
	public decimal AvailableCredit { get; init; }
	/// <summary>Rate of purchases.</summary>
	public required RateDto PurchaseRate { get; init; }
	/// <summary>Rate of cash advances.</summary>
	public required RateDto AdvanceRate { get; init; }
	/// <summary>Next statement date, today included.</summary>
	public DateOnly NextClosingDate { get; init; }
	/// <summary>Date by which that statement must be paid.</summary>
	public DateOnly NextPaymentDueDate { get; init; }

	internal static CreditCardDto From(Account account, CreditCard card, DateOnly today)
	{
		DateOnly closingDate = card.ClosingDateFor(today);
		return new CreditCardDto
		{
			ClosingDay = card.ClosingDay,
			PaymentDueDay = card.PaymentDueDay,
			CreditLimit = card.CreditLimit,
			OwedBalance = account.OwedBalance,
			AvailableCredit = card.AvailableCredit(account),
			PurchaseRate = RateDto.From(card.PurchaseRate),
			AdvanceRate = RateDto.From(card.AdvanceRate),
			NextClosingDate = closingDate,
			NextPaymentDueDate = card.PaymentDueDate(closingDate)
		};
	}
}
