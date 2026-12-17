using MediatR;

namespace Finance.Application.Features.Purchases;

/// <summary>Registers a purchase or a cash advance on a credit card.</summary>
public sealed record CreatePurchaseCommand : PurchaseInput, IRequest<PurchaseDto>
{
	/// <summary>Account of the card (required).</summary>
	public Guid? AccountId { get; init; }
}
