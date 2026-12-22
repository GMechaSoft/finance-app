namespace Finance.Application.Features.Loans;

/// <summary>An extra payment to the principal of a loan: how much and when.</summary>
public record PrepaymentInput
{
	/// <summary>The loan. It comes from the route.</summary>
	public Guid AccountId { get; init; }

	/// <summary>Value paid early.</summary>
	public decimal? Amount { get; init; }

	/// <summary>Day it is paid.</summary>
	public DateOnly? Date { get; init; }
}
