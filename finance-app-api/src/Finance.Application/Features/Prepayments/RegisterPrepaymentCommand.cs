using Finance.Application.Features.Notes;
using Finance.Domain.Models;
using MediatR;

namespace Finance.Application.Features.Prepayments;

/// <summary>Stores an early payment of principal on a card purchase or a loan.</summary>
public sealed record RegisterPrepaymentCommand : PrepaymentInput, IRequest<NoteDto>
{
	/// <summary>What it changes in the instalments that are left.</summary>
	public PrepaymentEffect? Effect { get; init; }

	/// <summary>Account the money comes from, which makes it a transfer; null to register it only on the card or loan.</summary>
	public Guid? SourceAccountId { get; init; }

	/// <summary>Note of the payment; a default one when it is empty.</summary>
	public string? Comment { get; init; }
}
