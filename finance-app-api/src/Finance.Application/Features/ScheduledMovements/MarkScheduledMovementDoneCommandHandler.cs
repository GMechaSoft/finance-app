using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

internal sealed class MarkScheduledMovementDoneCommandHandler : IRequestHandler<MarkScheduledMovementDoneCommand, ScheduledMovementDto>
{
	private readonly IScheduledMovementService _service;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;
	private readonly IMapper _mapper;

	public MarkScheduledMovementDoneCommandHandler(IScheduledMovementService service, ICurrentUserProvider currentUser, IDateTimeProvider clock, IMapper mapper)
	{
		_service = service;
		_currentUser = currentUser;
		_clock = clock;
		_mapper = mapper;
	}

	public async Task<ScheduledMovementDto> Handle(MarkScheduledMovementDoneCommand command, CancellationToken cancellationToken)
	{
		await new MarkScheduledMovementDoneValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);

		DateOnly today = DateOnly.FromDateTime(_clock.Today);
		var done = await _service.MarkDoneAsync(_currentUser.UserId, command.Id, command.Amount, command.Date, command.AccountId, command.DestinationAccountId, today, cancellationToken);
		return _mapper.Map<ScheduledMovementDto>(done);
	}
}
