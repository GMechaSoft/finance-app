using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Statements;

internal sealed class RegisterInterestCommandHandler : IRequestHandler<RegisterInterestCommand, StatementDto>
{
	private readonly ICardStatementService _cardStatementService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;

	public RegisterInterestCommandHandler(ICardStatementService cardStatementService, ICurrentUserProvider currentUser, IDateTimeProvider clock)
	{
		_cardStatementService = cardStatementService;
		_currentUser = currentUser;
		_clock = clock;
	}

	public async Task<StatementDto> Handle(RegisterInterestCommand command, CancellationToken cancellationToken)
	{
		DateOnly today = DateOnly.FromDateTime(_clock.Today);
		return StatementDto.From(await _cardStatementService.RegisterInterestAsync(_currentUser.UserId, command.AccountId, command.Date, today, cancellationToken), today);
	}
}
