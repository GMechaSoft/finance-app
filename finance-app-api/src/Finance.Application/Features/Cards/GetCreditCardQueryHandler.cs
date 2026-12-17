using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Cards;

internal sealed class GetCreditCardQueryHandler : IRequestHandler<GetCreditCardQuery, CreditCardDto?>
{
	private readonly ICreditCardService _creditCardService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;

	public GetCreditCardQueryHandler(ICreditCardService creditCardService, ICurrentUserProvider currentUser, IDateTimeProvider clock)
	{
		_creditCardService = creditCardService;
		_currentUser = currentUser;
		_clock = clock;
	}

	public async Task<CreditCardDto?> Handle(GetCreditCardQuery query, CancellationToken cancellationToken)
	{
		var (account, card) = await _creditCardService.GetAsync(_currentUser.UserId, query.AccountId, cancellationToken);
		return card is null ? null : CreditCardDto.From(account, card, DateOnly.FromDateTime(_clock.Today));
	}
}
