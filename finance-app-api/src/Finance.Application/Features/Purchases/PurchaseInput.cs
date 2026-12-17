using Finance.Domain.Models;

namespace Finance.Application.Features.Purchases;

/// <summary>Purchase data received from the client. Any field may be missing: the validators report which ones are required.</summary>
public abstract record PurchaseInput
{
	/// <summary>Total value (required): greater than zero, with at most two decimals.</summary>
	public decimal? Amount { get; init; }
	/// <summary>Date of the purchase (required).</summary>
	public DateOnly? Date { get; init; }
	/// <summary>Description (required).</summary>
	public string? Description { get; init; }
	/// <summary>Number of instalments (required), from 1.</summary>
	public int? InstalmentCount { get; init; }
	/// <summary>Rate, annual or monthly; the monthly one is computed and stored. If it is missing, the one of the card is used.</summary>
	public RateInput? Rate { get; init; }
	/// <summary>It is a cash advance (required).</summary>
	public bool? IsAdvance { get; init; }
	/// <summary>Filing number of a deferral or a claim (optional).</summary>
	public string? FilingNumber { get; init; }
	/// <summary>Category (optional).</summary>
	public Guid? CategoryId { get; init; }
	/// <summary>Concept (optional); it requires its category.</summary>
	public Guid? ConceptId { get; init; }

	internal PlanInput Plan => new(InstalmentCount, Rate, IsAdvance, FilingNumber);
}
