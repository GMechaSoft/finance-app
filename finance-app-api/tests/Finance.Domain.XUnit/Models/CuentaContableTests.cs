using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CuentaContableTests
{
	private static readonly Guid PersonaId = Guid.NewGuid();
	private static readonly Guid EntidadId = Guid.NewGuid();
	private static readonly DateTime FechaCorte = new(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc);

	private static CuentaContable Rehidratada(string nombre = "Cuenta principal")
		=> new(Guid.NewGuid(), nombre, TipoCuenta.Debito, PersonaId, 100m, Moneda.COP, EntidadId, FechaCorte, "");

	[Fact]
	public void Constructor_WhenDataIsValid_ShouldCreateCuentaWithoutId()
	{
		// Act
		var cuenta = new CuentaContable(" Cuenta principal ", TipoCuenta.Debito, PersonaId, 0m, Moneda.COP, EntidadId, FechaCorte, null!);

		// Assert
		Assert.Equal(Guid.Empty, cuenta.Id);
		Assert.Equal("Cuenta principal", cuenta.Nombre);
		Assert.Equal(string.Empty, cuenta.Observacion);
		Assert.Empty(cuenta.NotasContables);
	}

	[Fact]
	public void Constructor_WhenDataIsInvalid_ShouldThrowOneErrorPerField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new CuentaContable(
			"", (TipoCuenta)99, Guid.Empty, -1m, (Moneda)99, Guid.Empty, DateTime.MinValue, new string('x', CuentaContable.ObservacionLongitudMaxima + 1)));

		// Assert
		Assert.Equal(8, exception.Errors.Length);
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Act
		var cuenta = new CuentaContable(Guid.NewGuid(), "abc", TipoCuenta.Credito, Guid.Empty, -5m, Moneda.USD, Guid.Empty, DateTime.MinValue, "");

		// Assert
		Assert.Equal(-5m, cuenta.Saldo);
	}

	[Fact]
	public void Actualizar_WhenDataIsValid_ShouldUpdateAllButPersona()
	{
		// Arrange
		var cuenta = Rehidratada();
		var otraEntidad = Guid.NewGuid();

		// Act
		cuenta.Actualizar("Cuenta ahorros", TipoCuenta.Inversion, 250m, Moneda.USD, otraEntidad, FechaCorte.AddDays(1), " Nota ");

		// Assert
		Assert.Equal("Cuenta ahorros", cuenta.Nombre);
		Assert.Equal(TipoCuenta.Inversion, cuenta.Tipo);
		Assert.Equal(250m, cuenta.Saldo);
		Assert.Equal(Moneda.USD, cuenta.Moneda);
		Assert.Equal(otraEntidad, cuenta.IdEntidadFinanciera);
		Assert.Equal("Nota", cuenta.Observacion);
		Assert.Equal(PersonaId, cuenta.PersonaId);
	}

	[Fact]
	public void Actualizar_WhenDataIsInvalid_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var cuenta = Rehidratada();

		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			cuenta.Actualizar("Cuenta ahorros", TipoCuenta.Debito, -1m, Moneda.COP, EntidadId, FechaCorte, ""));

		// Assert
		Assert.Single(exception.Errors);
		Assert.Equal("Cuenta principal", cuenta.Nombre);
		Assert.Equal(100m, cuenta.Saldo);
	}

	[Fact]
	public void Actualizar_WhenUnchangedDataBreaksCurrentRules_ShouldOnlyValidateChangedData()
	{
		// Arrange: nombre más corto que el mínimo actual.
		var cuenta = Rehidratada(nombre: "abc");

		// Act
		cuenta.Actualizar("abc", TipoCuenta.Debito, 500m, Moneda.COP, EntidadId, FechaCorte, "");

		// Assert
		Assert.Equal(500m, cuenta.Saldo);
	}
}
