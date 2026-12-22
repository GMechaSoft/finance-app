namespace Finance.Application.Features.Prepayments;

/// <summary>What an early payment pays, how much and when.</summary>
public record PrepaymentInput
{
	/// <summary>The card or the loan. It comes from the route.</summary>
	public Guid AccountId { get; init; }

	/// <summary>The card purchase it pays; null on a loan.</summary>
	public Guid? PurchaseId { get; init; }

	/// <summary>Value paid early.</summary>
	public decimal? Amount { get; init; }

	/// <summary>Day it is paid.</summary>
	public DateOnly? Date { get; init; }
}
