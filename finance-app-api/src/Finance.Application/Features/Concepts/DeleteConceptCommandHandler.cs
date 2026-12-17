using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Concepts;

internal sealed class DeleteConceptCommandHandler : IRequestHandler<DeleteConceptCommand>
{
	private readonly IConceptService _conceptService;
	private readonly ICurrentUserProvider _currentUser;

	public DeleteConceptCommandHandler(IConceptService conceptService, ICurrentUserProvider currentUser)
	{
		_conceptService = conceptService;
		_currentUser = currentUser;
	}

	public Task Handle(DeleteConceptCommand command, CancellationToken cancellationToken)
		=> _conceptService.DeleteAsync(_currentUser.UserId, command.Id, cancellationToken);
}
