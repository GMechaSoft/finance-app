using AutoMapper;
using Finance.Application.Features.ScheduledMovements;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Statements;

internal sealed class SchedulePaymentCommandHandler : IRequestHandler<SchedulePaymentCommand, ScheduledMovementDto>
{
	private readonly ICardStatementService _cardStatementService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;
	private readonly IMapper _mapper;

	public SchedulePaymentCommandHandler(ICardStatementService cardStatementService, ICurrentUserProvider currentUser, IDateTimeProvider clock, IMapper mapper)
	{
		_cardStatementService = cardStatementService;
		_currentUser = currentUser;
		_clock = clock;
		_mapper = mapper;
	}

	public async Task<ScheduledMovementDto> Handle(SchedulePaymentCommand command, CancellationToken cancellationToken)
	{
		DateOnly today = DateOnly.FromDateTime(_clock.Today);
		var payment = await _cardStatementService.SchedulePaymentAsync(_currentUser.UserId, command.AccountId, command.Date, today, cancellationToken);
		return _mapper.Map<ScheduledMovementDto>(payment);
	}
}
