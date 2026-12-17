using Finance.Application.Features.Notes;

namespace Finance.Application.Features.Transfers;

/// <summary>The two notes that a transfer creates.</summary>
public sealed record TransferDto
{
	/// <summary>Debit note in the origin account.</summary>
	public required NoteDto Source { get; init; }
	/// <summary>Credit note in the destination account.</summary>
	public required NoteDto Destination { get; init; }
}
