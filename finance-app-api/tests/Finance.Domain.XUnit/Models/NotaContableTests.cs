using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class NotaContableTests
{
	private static readonly Guid CuentaId = Guid.NewGuid();
	private static readonly DateOnly Fecha = new(2026, 12, 1);

	[Fact]
	public void Constructor_WhenCommentIsBlank_ShouldCreateNotaWithNullComment()
	{
		// Act
		var nota = new NotaContable(10m, TipoNota.Credito, Fecha, "   ", CuentaId);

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
			0m, (TipoNota)99, default, new string('x', NotaContable.ComentarioLongitudMaxima + 1), Guid.Empty));

		// Assert
		Assert.Equal(5, exception.Errors.Length);
	}

	[Fact]
	public void Actualizar_WhenDateChanges_ShouldStoreNewDate()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10m, TipoNota.Debito, Fecha, null, CuentaId, null, null, null, null);

		// Act
		nota.Actualizar(10m, TipoNota.Debito, Fecha.AddDays(-3), null, null, null);

		// Assert
		Assert.Equal(Fecha.AddDays(-3), nota.Fecha);
	}

	[Fact]
	public void Actualizar_WhenDateIsRemoved_ShouldThrowAndKeepPreviousDate()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10m, TipoNota.Debito, Fecha, null, CuentaId, null, null, null, null);

		// Act
		var exception = Assert.Throws<ValidationSetException>(() => nota.Actualizar(10m, TipoNota.Debito, default, null, null, null));

		// Assert
		Assert.Single(exception.Errors);
		Assert.Equal(Fecha, nota.Fecha);
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Act
		var nota = new NotaContable(Guid.NewGuid(), -3m, TipoNota.Debito, Fecha, null, Guid.Empty, null, null, null, null);

		// Assert
		Assert.Equal(-3m, nota.Valor);
	}

	[Fact]
	public void Actualizar_WhenValueIsInvalid_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10m, TipoNota.Debito, Fecha, "Mercado", CuentaId, null, null, null, null);

		// Act
		Assert.Throws<ValidationSetException>(() => nota.Actualizar(0m, TipoNota.Credito, Fecha, "Otro", null, null));

		// Assert
		Assert.Equal(10m, nota.Valor);
		Assert.Equal(TipoNota.Debito, nota.Tipo);
		Assert.Equal("Mercado", nota.Comentario);
	}

	[Fact]
	public void Actualizar_WhenDataIsValid_ShouldUpdateAllButCuenta()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10m, TipoNota.Debito, Fecha, "Mercado", CuentaId, null, null, null, null);

		// Act
		nota.Actualizar(25m, TipoNota.Credito, Fecha, null, null, null);

		// Assert
		Assert.Equal(25m, nota.Valor);
		Assert.Equal(TipoNota.Credito, nota.Tipo);
		Assert.Null(nota.Comentario);
		Assert.Equal(CuentaId, nota.CuentaId);
	}

	[Theory]
	[InlineData(TipoNota.Credito, 10)]
	[InlineData(TipoNota.Debito, -10)]
	public void ValorConSigno_WhenTipoIsGiven_ShouldAddCreditsAndSubtractDebits(TipoNota tipo, int esperado)
	{
		// Arrange
		var nota = new NotaContable(10m, tipo, Fecha, null, CuentaId);

		// Act & Assert
		Assert.Equal(esperado, nota.ValorConSigno);
	}

	[Fact]
	public void Constructor_WhenValorHasMoreDecimalsThanAllowed_ShouldThrow()
	{
		// Act & Assert: the column keeps two decimals; a third one would be rounded away silently.
		var exception = Assert.Throws<ValidationSetException>(() => new NotaContable(10.005m, TipoNota.Credito, Fecha, null, CuentaId));
		Assert.Single(exception.Errors);
	}

	[Fact]
	public void Constructor_WhenConceptoHasNoCategoria_ShouldThrow()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			new NotaContable(10m, TipoNota.Debito, Fecha, null, CuentaId, categoriaId: null, conceptoId: Guid.NewGuid()));

		// Assert
		Assert.Contains(exception.Errors, x => x.Message.Contains(nameof(NotaContable.ConceptoId)));
	}

	[Fact]
	public void Actualizar_WhenClassificationIsRemoved_ShouldLeaveItEmpty()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10m, TipoNota.Debito, Fecha, null, CuentaId, Guid.NewGuid(), Guid.NewGuid(), null, null);

		// Act
		nota.Actualizar(10m, TipoNota.Debito, Fecha, null, null, null);

		// Assert
		Assert.Null(nota.CategoriaId);
		Assert.Null(nota.ConceptoId);
	}

	[Fact]
	public void Actualizar_WhenTransferChangesType_ShouldThrowAndAllowTheRest()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 10m, TipoNota.Debito, Fecha, null, CuentaId, null, null, null, null);
		nota.EnlazarTransferencia(nota.Id, Guid.NewGuid());

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => nota.Actualizar(10m, TipoNota.Credito, Fecha, null, null, null));
		nota.Actualizar(20m, TipoNota.Debito, Fecha, null, null, null);
		Assert.Equal((20m, TipoNota.Debito), (nota.Valor, nota.Tipo));
		Assert.Throws<InvalidOperationException>(() => nota.EnlazarTransferencia(Guid.NewGuid(), Guid.NewGuid()));
	}
}
