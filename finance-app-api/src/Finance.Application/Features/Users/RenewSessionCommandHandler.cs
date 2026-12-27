using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Users;

internal sealed class RenewSessionCommandHandler : IRequestHandler<RenewSessionCommand, SessionDto>
{
	private readonly IRememberedSessionService _sessionService;
	private readonly ITokenProvider _tokenProvider;
	private readonly IMapper _mapper;

	public RenewSessionCommandHandler(IRememberedSessionService sessionService, ITokenProvider tokenProvider, IMapper mapper)
	{
		_sessionService = sessionService;
		_tokenProvider = tokenProvider;
		_mapper = mapper;
	}

	public async Task<SessionDto> Handle(RenewSessionCommand command, CancellationToken cancellationToken)
	{
		RenewedSession renewed = await _sessionService.RenewAsync(command.Token, cancellationToken);
		AccessToken token = _tokenProvider.CreateToken(renewed.User.Id, renewed.User.UserName);
		return new SessionDto
		{
			Token = token.Token,
			ExpiresAt = token.ExpiresAt,
			User = _mapper.Map<UserProfileDto>(renewed.User),
			Remembered = renewed.Ticket is null ? null : new RememberedTokenDto(renewed.Ticket.Token, renewed.Ticket.ExpiresAt)
		};
	}
}
