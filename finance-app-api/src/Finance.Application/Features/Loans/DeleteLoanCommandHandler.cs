using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Loans;

internal sealed class DeleteLoanCommandHandler : IRequestHandler<DeleteLoanCommand>
{
	private readonly ILoanService _loanService;
	private readonly ICurrentUserProvider _currentUser;

	public DeleteLoanCommandHandler(ILoanService loanService, ICurrentUserProvider currentUser)
	{
		_loanService = loanService;
		_currentUser = currentUser;
	}

	public Task Handle(DeleteLoanCommand command, CancellationToken cancellationToken)
		=> _loanService.DeleteAsync(_currentUser.UserId, command.AccountId, cancellationToken);
}
