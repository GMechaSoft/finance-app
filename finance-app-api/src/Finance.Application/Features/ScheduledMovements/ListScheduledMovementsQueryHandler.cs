using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

internal sealed class ListScheduledMovementsQueryHandler : IRequestHandler<ListScheduledMovementsQuery, ScheduledMovementDto[]>
{
	private readonly IScheduledMovementService _service;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public ListScheduledMovementsQueryHandler(IScheduledMovementService service, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_service = service;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ScheduledMovementDto[]> Handle(ListScheduledMovementsQuery query, CancellationToken cancellationToken)
	{
		await new ListScheduledMovementsQueryValidationRules().ValidateAndThrowAsync(query, ValidationRuleSets.ALL_EXCEPT_ID, cancellationToken);
		var plans = await _service.ListAsync(_currentUser.UserId, query.FirstDayOfMonth, query.AccountId, query.Done, cancellationToken);
		return _mapper.Map<ScheduledMovementDto[]>(plans);
	}
}
