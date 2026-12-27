using AutoMapper;
using Finance.Application.Features.Users;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports.Providers;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class SignInCommandHandlerTests
{
	private static readonly User Ana = new(Guid.NewGuid(), "Ana Perez", "anaperez", "ana@example.com", "hash", isActive: true);
	private static readonly DateTime Expires = new(2026, 12, 3, 13, 0, 0, DateTimeKind.Utc);

	private sealed class FakeUserService : IUserService
	{
		public (string? Identifier, string? Password)? Received { get; private set; }

		public Task<User> AuthenticateAsync(string? identifier, string? password, CancellationToken cancellationToken = default)
		{
			Received = (identifier, password);
			return password == "correcta"
				? Task.FromResult(Ana)
				: throw new UnauthorizedException("Usuario o contraseña incorrectos");
		}

		public Task<User> RegisterUserAsync(User user, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
	}

	private sealed class FakeTokenProvider : ITokenProvider
	{
		public AccessToken CreateToken(Guid userId, string userName) => new($"token-{userId}-{userName}", Expires);
	}

	private sealed class FakeSessionService : IRememberedSessionService
	{
		public int Started { get; private set; }

		public Task<SessionTicket> StartAsync(Guid userId, CancellationToken cancellationToken = default)
		{
			Started++;
			return Task.FromResult(new SessionTicket("kept", Expires.AddDays(7)));
		}

		public Task<RenewedSession> RenewAsync(string? token, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task EndAsync(string? token, CancellationToken cancellationToken = default) => throw new NotSupportedException();
	}

	private readonly FakeSessionService _sessions = new();
	private readonly FakeUserService _service = new();
	private readonly SignInCommandHandler _handler;

	public SignInCommandHandlerTests()
	{
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<UserMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		_handler = new SignInCommandHandler(_service, new FakeTokenProvider(), _sessions, mapper);
	}

	[Fact]
	public async Task Handle_WhenCredentialsAreValid_ShouldReturnTokenAndProfile()
	{
		// Act
		SessionDto session = await _handler.Handle(new SignInCommand { Identifier = "AnaPerez", Password = "correcta" }, CancellationToken.None);

		// Assert
		Assert.Equal($"token-{Ana.Id}-anaperez", session.Token);
		Assert.Equal(Expires, session.ExpiresAt);
		Assert.Equal(Ana.Id, session.User.Id);
		Assert.Equal("ana@example.com", session.User.Email);
	}

	[Theory]
	[InlineData(null, false)]
	[InlineData(false, false)]
	[InlineData(true, true)]
	public async Task Handle_WhenRememberMeVaries_ShouldKeepTheSessionOnlyWhenAsked(bool? rememberMe, bool kept)
	{
		// Act
		SessionDto session = await _handler.Handle(
			new SignInCommand { Identifier = "anaperez", Password = "correcta", RememberMe = rememberMe }, CancellationToken.None);

		// Assert
		Assert.Equal(kept, session.Remembered is not null);
		Assert.Equal(kept ? 1 : 0, _sessions.Started);
		Assert.DoesNotContain("kept", System.Text.Json.JsonSerializer.Serialize(session));
	}

	[Fact]
	public async Task Handle_WhenPasswordIsWrong_ShouldPropagateUnauthorized()
	{
		// Act & Assert
		await Assert.ThrowsAsync<UnauthorizedException>(() =>
			_handler.Handle(new SignInCommand { Identifier = "anaperez", Password = "otra" }, CancellationToken.None));
	}

	[Fact]
	public async Task Handle_WhenCredentialsAreMissing_ShouldThrowBeforeCallingTheService()
	{
		// Act
		var exception = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
			_handler.Handle(new SignInCommand(), CancellationToken.None));

		// Assert
		Assert.Equal(2, exception.Errors.Count());
		Assert.Null(_service.Received);
	}
}
