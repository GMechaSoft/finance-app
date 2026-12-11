using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class PersonaTests
{
	private static readonly Guid UsuarioId = Guid.NewGuid();

	[Fact]
	public void Constructor_WhenOptionalNamesAreMissing_ShouldCreatePersona()
	{
		// Act
		var persona = new Persona(UsuarioId, " Ana ", null, " Perez ", "  ");

		// Assert
		Assert.Equal(Guid.Empty, persona.Id);
		Assert.Equal(UsuarioId, persona.UsuarioId);
		Assert.Equal("Ana", persona.Nombre);
		Assert.Null(persona.SegundoNombre);
		// Blank text counts as missing: there is one way to say "no value".
		Assert.Null(persona.SegundoApellido);
		Assert.Equal("Perez", persona.PrimerApellido);
		Assert.Empty(persona.Cuentas);
	}

	[Fact]
	public void Constructor_WhenRequiredNamesAreMissingOrTooLong_ShouldThrowOneErrorPerField()
	{
		// Arrange
		string largo = new('x', Persona.NombreLongitudMaxima + 1);

		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new Persona(Guid.Empty, "", largo, " ", largo));

		// Assert: the owner and the four names.
		Assert.Equal(5, exception.Errors.Length);
	}

	[Fact]
	public void Actualizar_WhenDataIsValid_ShouldUpdateNames()
	{
		// Arrange
		var persona = new Persona(Guid.NewGuid(), UsuarioId, "Ana", "", "Perez", "");

		// Act
		persona.Actualizar("Ana", "Maria", "Perez", "Gomez");

		// Assert
		Assert.Equal("Maria", persona.SegundoNombre);
		Assert.Equal("Gomez", persona.SegundoApellido);
	}

	[Fact]
	public void Actualizar_WhenRequiredNameIsRemoved_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var persona = new Persona(Guid.NewGuid(), UsuarioId, "Ana", "", "Perez", "");

		// Act
		Assert.Throws<ValidationSetException>(() => persona.Actualizar("Ana", "", "", ""));

		// Assert
		Assert.Equal("Perez", persona.PrimerApellido);
	}
}
