using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CategoriaTests
{
	[Fact]
	public void Constructor_WhenDataIsValid_ShouldCreateActiveWithTrimmedName()
	{
		// Arrange
		var usuarioId = Guid.NewGuid();

		// Act
		var categoria = new Categoria(usuarioId, "  Hogar ");

		// Assert
		Assert.Equal((Guid.Empty, usuarioId, "Hogar", true), (categoria.Id, categoria.UsuarioId, categoria.Nombre, categoria.EsActiva));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("  ")]
	[InlineData("a")]
	public void Constructor_WhenNameIsInvalid_ShouldThrow(string? nombre)
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new Categoria(Guid.NewGuid(), nombre));
		Assert.Throws<ValidationSetException>(() => new Concepto(Guid.NewGuid(), nombre));
	}

	[Fact]
	public void Constructor_WhenOwnerIsMissing_ShouldThrow()
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new Categoria(null, "Hogar"));
		Assert.Throws<ValidationSetException>(() => new Categoria(Guid.Empty, "Hogar"));
		Assert.Throws<ValidationSetException>(() => new Concepto(null, "Internet"));
		Assert.Throws<ValidationSetException>(() => new Concepto(Guid.Empty, "Internet"));
	}

	[Fact]
	public void Actualizar_WhenNameIsTooLong_ShouldThrowAndKeepTheName()
	{
		// Arrange
		var categoria = new Categoria(Guid.NewGuid(), Guid.NewGuid(), "Hogar", esActiva: true);

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => categoria.Actualizar(new string('a', Categoria.NombreLongitudMaxima + 1)));
		Assert.Equal("Hogar", categoria.Nombre);
	}

	[Fact]
	public void Categoria_WhenEveryInitialNameIsUsed_ShouldBeValid()
	{
		// Act & Assert: registration creates one category per name.
		Assert.All(Categoria.NombresIniciales, nombre => Assert.Equal(nombre, new Categoria(Guid.NewGuid(), nombre).Nombre));
	}
}
