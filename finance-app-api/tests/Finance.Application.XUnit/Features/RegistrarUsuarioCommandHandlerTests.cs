using AutoMapper;
using Finance.Application.Features.Usuarios;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class RegistrarUsuarioCommandHandlerTests
{
	private const string Hash = "pbkdf2-sha256.1.c2FsdA==.aGFzaA==";

	private sealed class FakeHasher : IHasherProvider
	{
		public string? Recibido { get; private set; }
		public string Hash(string password) { Recibido = password; return RegistrarUsuarioCommandHandlerTests.Hash; }
		public bool Verify(string password, string hash) => throw new NotSupportedException();
	}

	private sealed class FakeUsuarioService : IUsuarioService
	{
		public Usuario? Recibido { get; private set; }
		public Task<Usuario> RegistrarUsuarioAsync(Usuario usuario, CancellationToken cancellationToken = default)
		{
			Recibido = usuario;
			return Task.FromResult(new Usuario(Guid.NewGuid(), usuario.Nombre, usuario.NombreUsuario, usuario.Email, usuario.Contrasenia, usuario.EsActivo));
		}

		public Task<Usuario> AutenticarAsync(string? identificador, string? contrasenia, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<Usuario> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
	}

	private readonly FakeHasher _hasher = new();
	private readonly FakeUsuarioService _service = new();
	private readonly RegistrarUsuarioCommandHandler _handler;

	public RegistrarUsuarioCommandHandlerTests()
	{
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<UsuarioMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		_handler = new RegistrarUsuarioCommandHandler(_service, _hasher, mapper);
	}

	private static RegistrarUsuarioCommand Command(string contrasenia = "clave-segura", string? confirmacion = null, string userName = "anaperez") => new()
	{
		Name = "Ana Perez",
		UserName = userName,
		Email = "ana@example.com",
		Contrasenia = contrasenia,
		ConfirmContrasenia = confirmacion ?? contrasenia
	};

	[Fact]
	public async Task Handle_WhenCommandIsValid_ShouldPassHashedPasswordToDomainAndReturnProfile()
	{
		// Act
		PerfilUsuarioDto dto = await _handler.Handle(Command());

		// Assert
		Assert.Equal("clave-segura", _hasher.Recibido);
		Assert.Equal(Hash, _service.Recibido!.Contrasenia);
		Assert.NotEqual(Guid.Empty, dto.Id);
		Assert.Equal("anaperez", dto.UserName);
	}

	[Fact]
	public async Task Handle_WhenConfirmationDiffers_ShouldThrowValidationException()
	{
		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(Command(confirmacion: "otra-clave-12")));
		Assert.Null(_service.Recibido);
	}

	[Fact]
	public async Task Handle_WhenPasswordIsTooShort_ShouldThrowValidationException()
	{
		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(Command("corta")));
		Assert.Null(_hasher.Recibido);
	}

	[Fact]
	public async Task Handle_WhenUserNameContainsAt_ShouldThrowValidationException()
	{
		// Act & Assert
		await Assert.ThrowsAsync<ValidationException>(() => _handler.Handle(Command(userName: "ana@perez")));
		Assert.Null(_service.Recibido);
	}
}
