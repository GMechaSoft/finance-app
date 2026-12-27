using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

internal sealed class CreateScheduledMovementCommandHandler : IRequestHandler<CreateScheduledMovementCommand, ScheduledMovementDto>
{
	private readonly IScheduledMovementService _service;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public CreateScheduledMovementCommandHandler(IScheduledMovementService service, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_service = service;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ScheduledMovementDto> Handle(CreateScheduledMovementCommand command, CancellationToken cancellationToken)
	{
		await new ScheduledMovementValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		// The owner comes from the session, not from the request.
		var plan = new ScheduledMovement(_currentUser.UserId, command.Kind, command.Date, command.Amount, command.IsEstimate, command.IsPreviousMonth,
			command.Comment, command.AccountId, command.DestinationAccountId, command.CategoryId, command.ConceptId);
		return _mapper.Map<ScheduledMovementDto>(await _service.CreateAsync(plan, cancellationToken));
	}
}
