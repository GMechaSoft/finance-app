using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

internal sealed class DeleteScheduledMovementCommandHandler : IRequestHandler<DeleteScheduledMovementCommand>
{
	private readonly IScheduledMovementService _service;
	private readonly ICurrentUserProvider _currentUser;

	public DeleteScheduledMovementCommandHandler(IScheduledMovementService service, ICurrentUserProvider currentUser)
	{
		_service = service;
		_currentUser = currentUser;
	}

	public Task Handle(DeleteScheduledMovementCommand command, CancellationToken cancellationToken)
		=> _service.DeleteAsync(_currentUser.UserId, command.Id, cancellationToken);
}
