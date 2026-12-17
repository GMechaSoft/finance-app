using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Purchases;

internal sealed class ListPurchasesQueryHandler : IRequestHandler<ListPurchasesQuery, PurchaseDto[]>
{
	private readonly ICardPurchaseService _cardPurchaseService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;

	public ListPurchasesQueryHandler(ICardPurchaseService cardPurchaseService, ICurrentUserProvider currentUser, IDateTimeProvider clock)
	{
		_cardPurchaseService = cardPurchaseService;
		_currentUser = currentUser;
		_clock = clock;
	}

	public async Task<PurchaseDto[]> Handle(ListPurchasesQuery query, CancellationToken cancellationToken)
	{
		DateOnly today = DateOnly.FromDateTime(_clock.Today);
		CardPurchase[] purchases = await _cardPurchaseService.ListAsync(_currentUser.UserId, query.AccountId, cancellationToken);
		return purchases.Select(purchase => PurchaseDto.From(purchase, today)).ToArray();
	}
}
