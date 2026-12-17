using MediatR;

namespace Finance.Application.Features.Transfers;

/// <summary>
/// Moves money between two accounts of the authenticated user. Any field may be missing: the validators and the domain report it.
/// </summary>
public sealed record TransferCommand : IRequest<TransferDto>
{
	/// <summary>Account the money leaves (required).</summary>
	public Guid? SourceAccountId { get; init; }
	/// <summary>Account the money enters (required).</summary>
	public Guid? DestinationAccountId { get; init; }
	/// <summary>Amount, always positive (required).</summary>
	public decimal? Amount { get; init; }
	/// <summary>Date of both notes (required).</summary>
	public DateOnly? Date { get; init; }
	/// <summary>Comment of both notes (optional).</summary>
	public string? Comment { get; init; }
}
