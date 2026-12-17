using MediatR;

namespace Finance.Application.Features.Purchases;

/// <summary>Corrects a purchase, or defers to instalments a debit of the card that had none.</summary>
public sealed record UpdatePurchaseCommand : PurchaseInput, IRequest<PurchaseDto>
{
	/// <summary>Id of the purchase; the route sets it.</summary>
	public Guid Id { get; init; }
}
