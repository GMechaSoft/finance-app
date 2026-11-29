using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class NotaContableTests
{
	private static readonly Guid CuentaId = Guid.NewGuid();

	[Fact]
	public void Constructor_WhenCommentIsBlank_ShouldCreateNotaWithNullComment()
	{
		// Act
		var nota = new NotaContable(10f, TipoNota.Credito, "   ", CuentaId);

		// Assert
		Assert.Equal(Guid.Empty, nota.Id);
		Assert.Null(nota.Comentario);
		Assert.Equal(CuentaId, nota.CuentaId);
	}

	[Fact]
	public void Constructor_WhenDataIsInvalid_ShouldThrowOneErrorPerField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new NotaContable(
			0f, (TipoNota)99, new string('x', NotaContable.ComentarioLongitudMaxima + 1), Guid.Empty));

		// Assert
		Assert.Equal(4, exception.Errors.Length);
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Act
		var nota = new NotaContable(Guid.NewGuid(), -3f, TipoNota.Debito, null, Guid.Empty);

		// Assert
		Assert.Equal(-3f, nota.Valor);
	}

	[Fact]
	public void Actualizar_WhenValueIsInvalid_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10f, TipoNota.Debito, "Mercado", CuentaId);

		// Act
		Assert.Throws<ValidationSetException>(() => nota.Actualizar(0f, TipoNota.Credito, "Otro"));

		// Assert
		Assert.Equal(10f, nota.Valor);
		Assert.Equal(TipoNota.Debito, nota.Tipo);
		Assert.Equal("Mercado", nota.Comentario);
	}

	[Fact]
	public void Actualizar_WhenDataIsValid_ShouldUpdateAllButCuenta()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10f, TipoNota.Debito, "Mercado", CuentaId);

		// Act
		nota.Actualizar(25f, TipoNota.Credito, null);

		// Assert
		Assert.Equal(25f, nota.Valor);
		Assert.Equal(TipoNota.Credito, nota.Tipo);
		Assert.Null(nota.Comentario);
		Assert.Equal(CuentaId, nota.CuentaId);
	}
}
