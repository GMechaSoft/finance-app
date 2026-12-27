using Finance.Domain.Ports.Services;
using MediatR;

namespace Finance.Application.Features.Users;

internal sealed class EndSessionCommandHandler : IRequestHandler<EndSessionCommand>
{
	private readonly IRememberedSessionService _sessionService;

	public EndSessionCommandHandler(IRememberedSessionService sessionService)
	{
		_sessionService = sessionService;
	}

	public Task Handle(EndSessionCommand command, CancellationToken cancellationToken)
		=> _sessionService.EndAsync(command.Token, cancellationToken);
}
