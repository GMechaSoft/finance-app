using MediatR;

namespace Finance.Application.Features.Purchases;

/// <summary>Lists the purchases of a card, newest first.</summary>
public sealed record ListPurchasesQuery(Guid AccountId) : IRequest<PurchaseDto[]>;
