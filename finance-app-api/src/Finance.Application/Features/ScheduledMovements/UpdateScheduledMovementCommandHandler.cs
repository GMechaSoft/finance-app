using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

internal sealed class UpdateScheduledMovementCommandHandler : IRequestHandler<UpdateScheduledMovementCommand, ScheduledMovementDto>
{
	private readonly IScheduledMovementService _service;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public UpdateScheduledMovementCommandHandler(IScheduledMovementService service, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_service = service;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ScheduledMovementDto> Handle(UpdateScheduledMovementCommand command, CancellationToken cancellationToken)
	{
		await new ScheduledMovementValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);

		var updated = await _service.UpdateAsync(_currentUser.UserId, command.Id, command.Kind, command.Date, command.Amount, command.IsEstimate, command.IsPreviousMonth,
			command.Comment, command.AccountId, command.DestinationAccountId, command.CategoryId, command.ConceptId, cancellationToken);
		return _mapper.Map<ScheduledMovementDto>(updated);
	}
}
