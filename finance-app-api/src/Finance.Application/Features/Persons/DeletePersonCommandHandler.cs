using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Persons;

internal sealed class DeletePersonCommandHandler : IRequestHandler<DeletePersonCommand>
{
	private readonly IPersonService _personService;
	private readonly ICurrentUserProvider _currentUser;

	public DeletePersonCommandHandler(IPersonService personService, ICurrentUserProvider currentUser)
	{
		_personService = personService;
		_currentUser = currentUser;
	}

	public Task Handle(DeletePersonCommand command, CancellationToken cancellationToken)
		=> _personService.DeleteAsync(_currentUser.UserId, command.Id, cancellationToken);
}
