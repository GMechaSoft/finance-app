using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Users;

internal sealed class SignInCommandHandler : IRequestHandler<SignInCommand, SessionDto>
{
	private readonly IUserService _userService;
	private readonly ITokenProvider _tokenProvider;
	private readonly IRememberedSessionService _sessionService;
	private readonly IMapper _mapper;

	public SignInCommandHandler(IUserService userService, ITokenProvider tokenProvider,
		IRememberedSessionService sessionService, IMapper mapper)
	{
		_userService = userService;
		_tokenProvider = tokenProvider;
		_sessionService = sessionService;
		_mapper = mapper;
	}

	public async Task<SessionDto> Handle(SignInCommand command, CancellationToken cancellationToken)
	{
		await new SignInCommandValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		User user = await _userService.AuthenticateAsync(command.Identifier, command.Password, cancellationToken);
		AccessToken token = _tokenProvider.CreateToken(user.Id, user.UserName);
		SessionTicket? ticket = command.RememberMe == true
			? await _sessionService.StartAsync(user.Id, cancellationToken)
			: null;
		return new SessionDto
		{
			Token = token.Token,
			ExpiresAt = token.ExpiresAt,
			User = _mapper.Map<UserProfileDto>(user),
			Remembered = ticket is null ? null : new RememberedTokenDto(ticket.Token, ticket.ExpiresAt)
		};
	}
}
