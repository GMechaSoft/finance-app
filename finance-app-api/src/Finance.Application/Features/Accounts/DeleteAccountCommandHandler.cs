using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Accounts;

internal sealed class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand>
{
	private readonly IAccountService _accountService;
	private readonly ICurrentUserProvider _currentUser;

	public DeleteAccountCommandHandler(IAccountService accountService, ICurrentUserProvider currentUser)
	{
		_accountService = accountService;
		_currentUser = currentUser;
	}

	public Task Handle(DeleteAccountCommand command, CancellationToken cancellationToken)
		=> _accountService.DeleteAsync(_currentUser.UserId, command.Id, cancellationToken);
}
