using AutoMapper;
using Finance.Application.Features.Usuarios;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports.Providers;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Features;

public class IniciarSesionCommandHandlerTests
{
	private static readonly Usuario Ana = new(Guid.NewGuid(), "Ana Perez", "anaperez", "ana@example.com", "hash", esActivo: true);
	private static readonly DateTime Expira = new(2026, 12, 3, 13, 0, 0, DateTimeKind.Utc);

	private sealed class FakeUsuarioService : IUsuarioService
	{
		public (string? Identificador, string? Contrasenia)? Recibido { get; private set; }

		public Task<Usuario> AutenticarAsync(string? identificador, string? contrasenia, CancellationToken cancellationToken = default)
		{
			Recibido = (identificador, contrasenia);
			return contrasenia == "correcta"
				? Task.FromResult(Ana)
				: throw new UnauthorizedException("Usuario o contraseña incorrectos");
		}

		public Task<Usuario> RegistrarUsuarioAsync(Usuario usuario, CancellationToken cancellationToken = default) => throw new NotSupportedException();
		public Task<Usuario> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
	}

	private sealed class FakeTokenProvider : ITokenProvider
	{
		public AccessToken CreateToken(Guid userId, string userName) => new($"token-{userId}-{userName}", Expira);
	}

	private readonly FakeUsuarioService _service = new();
	private readonly IniciarSesionCommandHandler _handler;

	public IniciarSesionCommandHandlerTests()
	{
		IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<UsuarioMapProfile>(), NullLoggerFactory.Instance).CreateMapper();
		_handler = new IniciarSesionCommandHandler(_service, new FakeTokenProvider(), mapper);
	}

	[Fact]
	public async Task Handle_WhenCredentialsAreValid_ShouldReturnTokenAndProfile()
	{
		// Act
		SesionDto sesion = await _handler.Handle(new IniciarSesionCommand { Identificador = "AnaPerez", Contrasenia = "correcta" }, CancellationToken.None);

		// Assert
		Assert.Equal($"token-{Ana.Id}-anaperez", sesion.Token);
		Assert.Equal(Expira, sesion.ExpiraEn);
		Assert.Equal(Ana.Id, sesion.Usuario.Id);
		Assert.Equal("ana@example.com", sesion.Usuario.Email);
	}

	[Fact]
	public async Task Handle_WhenPasswordIsWrong_ShouldPropagateUnauthorized()
	{
		// Act & Assert
		await Assert.ThrowsAsync<UnauthorizedException>(() =>
			_handler.Handle(new IniciarSesionCommand { Identificador = "anaperez", Contrasenia = "otra" }, CancellationToken.None));
	}

	[Fact]
	public async Task Handle_WhenCredentialsAreMissing_ShouldThrowBeforeCallingTheService()
	{
		// Act
		var exception = await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
			_handler.Handle(new IniciarSesionCommand(), CancellationToken.None));

		// Assert
		Assert.Equal(2, exception.Errors.Count());
		Assert.Null(_service.Recibido);
	}
}
