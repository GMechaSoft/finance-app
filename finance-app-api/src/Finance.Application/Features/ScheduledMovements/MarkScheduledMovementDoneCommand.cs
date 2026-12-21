using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

/// <summary>
/// Marks a pending plan of the authenticated user done: stores its note or transfer with the real values and links the
/// plan to it. Any field may be missing (<see langword="null"/>): the validators and the domain report the required ones.
/// </summary>
public sealed record MarkScheduledMovementDoneCommand : IRequest<ScheduledMovementDto>
{
	/// <summary>Plan id (the route sets it).</summary>
	public Guid Id { get; init; }
	/// <summary>Real amount (required): greater than zero, with at most two decimals.</summary>
	public decimal? Amount { get; init; }
	/// <summary>Day it happened (required).</summary>
	public DateOnly? Date { get; init; }
	/// <summary>Account of the note; the origin of a transfer (required).</summary>
	public Guid? AccountId { get; init; }
	/// <summary>Destination of a transfer (required for a transfer, and only for it).</summary>
	public Guid? DestinationAccountId { get; init; }
}
