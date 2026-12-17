using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class UsuarioTests
{
	private static readonly string Hash = "pbkdf2-sha256.600000.c2FsdA==.aGFzaA==";

	private static Usuario Rehidratado(string nombre = "Ana Perez", string email = "ana@example.com")
		=> new(Guid.NewGuid(), nombre, "anaperez", email, Hash, esActivo: true);

	[Fact]
	public void Constructor_WhenDataIsValid_ShouldCreateActiveUsuarioWithoutId()
	{
		// Act
		var usuario = new Usuario(" Ana Perez ", " anaperez ", " ana@example.com ", Hash);

		// Assert
		Assert.Equal(Guid.Empty, usuario.Id);
		Assert.Equal("Ana Perez", usuario.Nombre);
		Assert.Equal("anaperez", usuario.NombreUsuario);
		Assert.Equal("ana@example.com", usuario.Email);
		Assert.True(usuario.EsActivo);
	}

	[Fact]
	public void Constructor_WhenNombreUsuarioAndEmailHaveUppercase_ShouldStoreThemLowercase()
	{
		// Act
		var usuario = new Usuario("Ana Perez", " AnaPerez ", " Ana@Example.COM ", Hash);

		// Assert: the name of the person keeps its uppercase letters.
		Assert.Equal("Ana Perez", usuario.Nombre);
		Assert.Equal("anaperez", usuario.NombreUsuario);
		Assert.Equal("ana@example.com", usuario.Email);
	}

	[Fact]
	public void Actualizar_WhenNombreUsuarioAndEmailHaveUppercase_ShouldStoreThemLowercase()
	{
		// Arrange
		var usuario = Rehidratado();

		// Act
		usuario.Actualizar("Ana Perez", "AnaMaria", "AnaMaria@Example.com");

		// Assert
		Assert.Equal("anamaria", usuario.NombreUsuario);
		Assert.Equal("anamaria@example.com", usuario.Email);
	}

	[Theory]
	[InlineData(" Ana@Example.COM ", "ana@example.com")]
	[InlineData(null, null)]
	[InlineData("   ", null)]
	public void NormalizarIdentificador_WhenCalled_ShouldTrimAndLowercase(string? valor, string? esperado)
	{
		// Act
		string? resultado = Usuario.NormalizarIdentificador(valor);

		// Assert
		Assert.Equal(esperado, resultado);
	}

	[Fact]
	public void Constructor_WhenDataIsInvalid_ShouldThrowOneErrorPerField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			new Usuario("", "ab", "no-es-email", new string('a', Usuario.ContraseniaHashLongitudMaxima + 1)));

		// Assert: an empty value only gives "is required", not length and format as well.
		Assert.Equal(4, exception.Errors.Length);
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(nameof(Usuario.Nombre)));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(nameof(Usuario.NombreUsuario)));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(nameof(Usuario.Email)));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(nameof(Usuario.Contrasenia)));
	}

	[Fact]
	public void Constructor_WhenNombreUsuarioContainsAt_ShouldThrow()
	{
		// Act: a user name with '@' could be confused with an email at login.
		var exception = Assert.Throws<ValidationSetException>(() => new Usuario("Ana Perez", "ana@perez", "ana@example.com", Hash));

		// Assert
		Assert.Single(exception.Errors);
		Assert.StartsWith(nameof(Usuario.NombreUsuario), exception.Errors[0].Message);
	}

	[Theory]
	[InlineData("ana@example.com", true)]
	[InlineData("anaperez", false)]
	public void EsEmail_WhenIdentifierIsGiven_ShouldTellEmailFromUserName(string identificador, bool esperado)
	{
		// Act & Assert
		Assert.Equal(esperado, Usuario.EsEmail(identificador));
	}

	[Fact]
	public void Constructor_WhenDataIsNull_ShouldThrowValidationErrorNotNullReference()
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new Usuario(null, null, null, null));
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Arrange
		var id = Guid.NewGuid();

		// Act: data that does not pass the rules today but is already stored.
		var usuario = new Usuario(id, "Ana_123", "a", "sin-formato", "123", esActivo: false);

		// Assert
		Assert.Equal(id, usuario.Id);
		Assert.Equal("Ana_123", usuario.Nombre);
		Assert.False(usuario.EsActivo);
	}

	[Fact]
	public void Actualizar_WhenDataIsValid_ShouldUpdateEditableData()
	{
		// Arrange
		var usuario = Rehidratado();

		// Act
		usuario.Actualizar(" Ana Maria ", "anamaria", "anamaria@example.com");

		// Assert
		Assert.Equal("Ana Maria", usuario.Nombre);
		Assert.Equal("anamaria", usuario.NombreUsuario);
		Assert.Equal("anamaria@example.com", usuario.Email);
		Assert.Equal(Hash, usuario.Contrasenia);
	}

	[Fact]
	public void Actualizar_WhenDataIsInvalid_ShouldThrowAsUpdateAndKeepPreviousData()
	{
		// Arrange
		var usuario = Rehidratado();

		// Act
		var exception = Assert.Throws<ValidationSetException>(() => usuario.Actualizar("Ana Maria", "anamaria", "no-es-email"));

		// Assert
		Assert.Contains("actualizar", exception.Message);
		Assert.Single(exception.Errors);
		Assert.Equal("Ana Perez", usuario.Nombre);
		Assert.Equal("anaperez", usuario.NombreUsuario);
	}

	[Fact]
	public void Actualizar_WhenUnchangedDataBreaksCurrentRules_ShouldOnlyValidateChangedData()
	{
		// Arrange: name stored before the "letters only" rule.
		var usuario = Rehidratado(nombre: "Ana_123");

		// Act
		usuario.Actualizar("Ana_123", "anaperez", "nuevo@example.com");

		// Assert
		Assert.Equal("nuevo@example.com", usuario.Email);
	}

	[Fact]
	public void Actualizar_WhenUsuarioHasNoId_ShouldThrow()
	{
		// Arrange
		var usuario = new Usuario("Ana Perez", "anaperez", "ana@example.com", Hash);

		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() => usuario.Actualizar("Ana Perez", "anaperez", "ana@example.com"));
		Assert.Contains(exception.Errors, e => e.Message.StartsWith(nameof(Usuario.Id)));
	}

	[Fact]
	public void Desactivar_WhenUsuarioIsActive_ShouldDeactivateAndActivarShouldRestore()
	{
		// Arrange
		var usuario = Rehidratado();

		// Act & Assert
		usuario.Desactivar();
		Assert.False(usuario.EsActivo);
		usuario.Activar();
		Assert.True(usuario.EsActivo);
	}
}
