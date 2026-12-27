using Finance.Domain.Models;

namespace Finance.Application.Features.ScheduledMovements
{
	/// <summary>
	/// Scheduled movement data received from the client. Any field may be missing (<see langword="null"/>): the
	/// validators and the domain report which ones are required, instead of the request carrying made-up defaults.
	/// </summary>
	public abstract record ScheduledMovementInput
	{
		/// <summary>Plan id; only used to update (the route sets it), ignored on create.</summary>
		public Guid Id { get; init; }
		/// <summary>Income, expense or transfer (required).</summary>
		public ScheduledMovementKind? Kind { get; init; }
		/// <summary>Day it is expected (required).</summary>
		public DateOnly? Date { get; init; }
		/// <summary>Planned amount (required): greater than zero, with at most two decimals.</summary>
		public decimal? Amount { get; init; }
		/// <summary>The amount is not known yet (required).</summary>
		public bool? IsEstimate { get; init; }
		/// <summary>It belongs to the previous period (required).</summary>
		public bool? IsPreviousMonth { get; init; }
		/// <summary>Comment (optional).</summary>
		public string? Comment { get; init; }
		/// <summary>Account it is paid from or received into; the origin of a transfer (optional until it is done).</summary>
		public Guid? AccountId { get; init; }
		/// <summary>Destination of a transfer (optional until it is done); only a transfer has one.</summary>
		public Guid? DestinationAccountId { get; init; }
		/// <summary>Category (optional).</summary>
		public Guid? CategoryId { get; init; }
		/// <summary>Concept (optional); it requires its category.</summary>
		public Guid? ConceptId { get; init; }
	}
}
