using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

internal sealed class GetScheduledMovementQueryHandler : IRequestHandler<GetScheduledMovementQuery, ScheduledMovementDto>
{
	private readonly IScheduledMovementService _service;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public GetScheduledMovementQueryHandler(IScheduledMovementService service, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_service = service;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ScheduledMovementDto> Handle(GetScheduledMovementQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<ScheduledMovementDto>(await _service.GetByIdAsync(_currentUser.UserId, query.Id, cancellationToken));
}
