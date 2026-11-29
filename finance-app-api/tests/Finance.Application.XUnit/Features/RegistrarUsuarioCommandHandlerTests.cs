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
	private static readonly string Hash = new('b', Usuario.ContraseniaHashLongitud);

	private sealed class FakeHasher : IHasherProvider
	{
		public string? Recibido { get; private set; }
		public string ToSha256(string password) { Recibido = password; return Hash; }
	}

	private sealed class FakeUsuarioService : IUsuarioService
	{
		public Usuario? Recibido { get; private set; }
		public Task<Usuario> RegistrarUsuarioAsync(Usuario usuario, CancellationToken cancellationToken = default)
		{
			Recibido = usuario;
			return Task.FromResult(new Usuario(Guid.NewGuid(), usuario.Nombre, usuario.NombreUsuario, usuario.Email, usuario.Contrasenia, usuario.EsActivo));
		}
	}

	private readonly FakeHasher _hasher = new();
	private readonly FakeUsuarioService _service = new();
	private readonly RegistrarUsuarioCommandHandler _handler;

	public RegistrarUsuarioCommandHandlerTests()
	{
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<UsuarioMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		_handler = new RegistrarUsuarioCommandHandler(_service, _hasher, mapper);
	}

	private static RegistrarUsuarioCommand Command(string contrasenia = "clave-segura", string? confirmacion = null) => new()
	{
		Name = "Ana Perez",
		UserName = "anaperez",
		Email = "ana@example.com",
		Contrasenia = contrasenia,
		ConfirmContrasenia = confirmacion ?? contrasenia
	};

	[Fact]
	public async Task Handle_WhenCommandIsValid_ShouldPassHashedPasswordToDomainAndHideIt()
	{
		// Act
		var dto = await _handler.Handle(Command());

		// Assert
		Assert.Equal("clave-segura", _hasher.Recibido);
		Assert.Equal(Hash, _service.Recibido!.Contrasenia);
		Assert.NotEqual(Guid.Empty, dto.Id);
		Assert.Null(dto.Contrasenia);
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
}
