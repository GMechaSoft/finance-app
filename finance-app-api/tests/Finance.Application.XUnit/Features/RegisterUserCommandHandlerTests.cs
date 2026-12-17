using AutoMapper;
using Finance.Application.Features.Users;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class RegisterUserCommandHandlerTests
{
	private const string Hash = "pbkdf2-sha256.1.c2FsdA==.aGFzaA==";

	private sealed class FakeHasher : IHasherProvider
	{
		public string? Received { get; private set; }
		public string Hash(string password) { Received = password; return RegisterUserCommandHandlerTests.Hash; }
		public bool Verify(string password, string hash) => throw new NotSupportedException();
	}

	private sealed class FakeUserService : IUserService
	{
		public User? Received { get; private set; }
		public Task<User> RegisterUserAsync(User user, CancellationToken cancellationToken = default)
		{
			Received = user;
			return Task.FromResult(new User(Guid.NewGuid(), user.Name, user.UserName, user.Email, user.Password, user.IsActive));
		}

		public Task<User> AuthenticateAsync(string? identifier, string? password, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
	}

	private readonly FakeHasher _hasher = new();
	private readonly FakeUserService _service = new();
	private readonly RegisterUserCommandHandler _handler;

	public RegisterUserCommandHandlerTests()
	{
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<UserMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		_handler = new RegisterUserCommandHandler(_service, _hasher, mapper);
	}

	private static RegisterUserCommand Command(string password = "clave-segura", string? confirmation = null, string userName = "anaperez") => new()
	{
		Name = "Ana Perez",
		UserName = userName,
		Email = "ana@example.com",
		Password = password,
		ConfirmPassword = confirmation ?? password
	};

	[Fact]
	public async Task Handle_WhenCommandIsValid_ShouldPassHashedPasswordToDomainAndReturnProfile()
	{
		// Act
		UserProfileDto dto = await _handler.Handle(Command());

		// Assert
		Assert.Equal("clave-segura", _hasher.Received);
		Assert.Equal(Hash, _service.Received!.Password);
		Assert.NotEqual(Guid.Empty, dto.Id);
		Assert.Equal("anaperez", dto.UserName);
	}

	[Fact]
	public async Task Handle_WhenConfirmationDiffers_ShouldThrowValidationException()
	{
		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(Command(confirmation: "otra-clave-12")));
		Assert.Null(_service.Received);
	}

	[Fact]
	public async Task Handle_WhenPasswordIsTooShort_ShouldThrowValidationException()
	{
		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(Command("corta")));
		Assert.Null(_hasher.Received);
	}

	[Fact]
	public async Task Handle_WhenUserNameContainsAt_ShouldThrowValidationException()
	{
		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(Command(userName: "ana@perez")));
		Assert.Null(_service.Received);
	}
}
