using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Cards;

internal sealed class DeleteCreditCardCommandHandler : IRequestHandler<DeleteCreditCardCommand>
{
	private readonly ICreditCardService _creditCardService;
	private readonly ICurrentUserProvider _currentUser;

	public DeleteCreditCardCommandHandler(ICreditCardService creditCardService, ICurrentUserProvider currentUser)
	{
		_creditCardService = creditCardService;
		_currentUser = currentUser;
	}

	public Task Handle(DeleteCreditCardCommand command, CancellationToken cancellationToken)
		=> _creditCardService.DeleteAsync(_currentUser.UserId, command.AccountId, cancellationToken);
}
