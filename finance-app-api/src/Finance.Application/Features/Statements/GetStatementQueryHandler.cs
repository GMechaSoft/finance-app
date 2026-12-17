using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Statements;

internal sealed class GetStatementQueryHandler : IRequestHandler<GetStatementQuery, StatementDto>
{
	private readonly ICardStatementService _cardStatementService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;

	public GetStatementQueryHandler(ICardStatementService cardStatementService, ICurrentUserProvider currentUser, IDateTimeProvider clock)
	{
		_cardStatementService = cardStatementService;
		_currentUser = currentUser;
		_clock = clock;
	}

	public async Task<StatementDto> Handle(GetStatementQuery query, CancellationToken cancellationToken)
	{
		DateOnly today = DateOnly.FromDateTime(_clock.Today);
		return StatementDto.From(await _cardStatementService.GetAsync(_currentUser.UserId, query.AccountId, query.Date, today, cancellationToken), today);
	}
}
