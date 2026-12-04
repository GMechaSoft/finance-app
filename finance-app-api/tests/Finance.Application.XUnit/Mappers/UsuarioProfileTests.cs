using AutoMapper;
using Finance.Application.Features.Usuarios;
using Finance.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Finance.Application.XUnit.Mappers;

public class UsuarioProfileTests
{
	private const string Hash = "pbkdf2-sha256.1.c2FsdA==.aGFzaA==";
	private readonly IMapper _mapper;

	public UsuarioProfileTests()
	{
		var configuration = new MapperConfiguration(cfg => cfg.AddProfile<UsuarioMapProfile>(), NullLoggerFactory.Instance);
		_mapper = configuration.CreateMapper();
	}

	[Fact]
	public void Map_WhenUsuarioIsMappedToProfile_ShouldCopyPublicData()
	{
		// Arrange
		var usuario = new Usuario(Guid.NewGuid(), "Ana Perez", "anaperez", "ana@example.com", Hash, esActivo: true);

		// Act
		var dto = _mapper.Map<PerfilUsuarioDto>(usuario);

		// Assert
		Assert.Equal(usuario.Id, dto.Id);
		Assert.Equal(usuario.Nombre, dto.Name);
		Assert.Equal(usuario.NombreUsuario, dto.UserName);
		Assert.Equal(usuario.Email, dto.Email);
		// PerfilUsuarioDto has no password field at all.
		Assert.DoesNotContain(typeof(PerfilUsuarioDto).GetProperties(), p => p.Name.Contains("Contrasenia"));
	}
}
