using AutoMapper;
using Finance.Application.Features.Usuarios;
using Finance.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Mappers;

public class UsuarioProfileTests
{
	private static readonly string Hash = new('a', Usuario.ContraseniaHashLongitud);
	private readonly IMapper _mapper;

	public UsuarioProfileTests()
	{
		var configuration = new MapperConfiguration(cfg => cfg.AddProfile<UsuarioMapProfile>(), NullLoggerFactory.Instance);
		_mapper = configuration.CreateMapper();
	}

	[Fact]
	public void Map_WhenUsuarioIsMappedToDto_ShouldNotExposeContrasenia()
	{
		// Arrange
		var usuario = new Usuario(Guid.NewGuid(), "Ana Perez", "anaperez", "ana@example.com", Hash, esActivo: true);

		// Act
		var dto = _mapper.Map<UsuarioDto>(usuario);

		// Assert
		Assert.Equal(usuario.Id, dto.Id);
		Assert.Equal(usuario.Nombre, dto.Name);
		Assert.Equal(usuario.NombreUsuario, dto.UserName);
		Assert.Equal(usuario.Email, dto.Email);
		Assert.Null(dto.Contrasenia);
	}
}
