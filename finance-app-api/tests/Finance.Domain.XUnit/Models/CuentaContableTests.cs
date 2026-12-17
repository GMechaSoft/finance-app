using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CuentaContableTests
{
	private static readonly Guid PersonaId = Guid.NewGuid();
	private static readonly Guid EntidadId = Guid.NewGuid();
	private static readonly DateOnly FechaCorte = new(2026, 11, 30);
	private static readonly DateOnly Fecha = new(2026, 12, 1);

	private static CuentaContable Rehidratada(string nombre = "Cuenta principal", TipoCuenta tipo = TipoCuenta.Debito, decimal saldo = 100m)
		=> new(Guid.NewGuid(), nombre, tipo, PersonaId, saldo, saldo, Moneda.COP, EntidadId, FechaCorte, "");

	[Fact]
	public void RegistrarMovimiento_WhenBalanceMoves_ShouldKeepOpeningBalance()
	{
		// Arrange
		var cuenta = new CuentaContable(Guid.NewGuid(), "Cuenta principal", TipoCuenta.Debito, PersonaId, 250m, 250m, Moneda.COP, EntidadId, FechaCorte, "");

		// Act
		cuenta.RegistrarMovimiento(new NotaContable(50m, TipoNota.Debito, Fecha, null, cuenta.Id));

		// Assert
		Assert.Equal(200m, cuenta.Saldo);
		Assert.Equal(250m, cuenta.SaldoInicial);
	}

	[Fact]
	public void Constructor_WhenCreated_ShouldUseBalanceAsOpeningBalance()
	{
		// Act
		var cuenta = new CuentaContable("Cuenta principal", TipoCuenta.Debito, PersonaId, 250m, Moneda.COP, EntidadId, FechaCorte, null);

		// Assert
		Assert.Equal(250m, cuenta.SaldoInicial);
	}

	[Theory]
	[InlineData(130, -30, false)]
	[InlineData(130, 0, true)]
	public void RecalcularSaldo_WhenSumOfMovementsIsGiven_ShouldSetOpeningPlusMovements(int saldoInicial, int movimientos, bool cambio)
	{
		// Arrange: current balance 100.
		var cuenta = new CuentaContable(Guid.NewGuid(), "Cuenta principal", TipoCuenta.Debito, PersonaId, 100m, saldoInicial, Moneda.COP, EntidadId, FechaCorte, "");

		// Act
		bool resultado = cuenta.RecalcularSaldo(movimientos);

		// Assert
		Assert.Equal(cambio, resultado);
		Assert.Equal(saldoInicial + movimientos, cuenta.Saldo);
	}

	[Fact]
	public void RecalcularSaldo_WhenNotesShowAnOverdraft_ShouldApplyItAnyway()
	{
		// Arrange: the notes are the source of truth, even if a lost update hid an overdraft.
		var cuenta = Rehidratada(saldo: 10m);

		// Act
		cuenta.RecalcularSaldo(-25m);

		// Assert
		Assert.Equal(-15m, cuenta.Saldo);
	}

	[Theory]
	[InlineData(TipoCuenta.Debito, false)]
	[InlineData(TipoCuenta.Inversion, false)]
	[InlineData(TipoCuenta.Billetera, false)]
	[InlineData(TipoCuenta.Credito, true)]
	[InlineData(TipoCuenta.Deuda, true)]
	public void AdmiteSaldoNegativo_WhenTypeIsGiven_ShouldOnlyAllowLiabilities(TipoCuenta tipo, bool esperado)
	{
		// Act & Assert
		Assert.Equal(esperado, tipo.AdmiteSaldoNegativo());
	}

	[Theory]
	[InlineData(TipoCuenta.Credito)]
	[InlineData(TipoCuenta.Deuda)]
	public void Constructor_WhenLiabilityOpensWithDebt_ShouldAcceptNegativeBalance(TipoCuenta tipo)
	{
		// Act
		var cuenta = new CuentaContable("Tarjeta visa", tipo, PersonaId, -250.50m, Moneda.COP, EntidadId, FechaCorte, null);

		// Assert
		Assert.Equal(-250.50m, cuenta.Saldo);
	}

	[Theory]
	[InlineData(TipoCuenta.Debito)]
	[InlineData(TipoCuenta.Billetera)]
	public void Constructor_WhenAssetOpensBelowZero_ShouldThrow(TipoCuenta tipo)
	{
		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() =>
			new CuentaContable("Efectivo", tipo, PersonaId, -1m, Moneda.COP, EntidadId, FechaCorte, null));
		Assert.Single(exception.Errors);
	}

	[Fact]
	public void RegistrarMovimiento_WhenCreditCardPurchaseExceedsBalance_ShouldLeaveDebt()
	{
		// Arrange
		var cuenta = Rehidratada(tipo: TipoCuenta.Credito, saldo: 0m);

		// Act: a purchase is a debit.
		cuenta.RegistrarMovimiento(new NotaContable(80m, TipoNota.Debito, Fecha, "Compra", cuenta.Id));

		// Assert
		Assert.Equal(-80m, cuenta.Saldo);
	}

	[Fact]
	public void Actualizar_WhenLiabilityWithDebtBecomesAsset_ShouldThrowAndKeepType()
	{
		// Arrange
		var cuenta = Rehidratada(tipo: TipoCuenta.Credito, saldo: -10m);

		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			cuenta.Actualizar(cuenta.Nombre, TipoCuenta.Debito, Moneda.COP, EntidadId, FechaCorte, ""));

		// Assert
		Assert.Single(exception.Errors);
		Assert.StartsWith(nameof(CuentaContable.Tipo), exception.Errors[0].Message);
		Assert.Equal(TipoCuenta.Credito, cuenta.Tipo);
	}

	[Fact]
	public void Constructor_WhenDataIsValid_ShouldCreateCuentaWithoutId()
	{
		// Act
		var cuenta = new CuentaContable(" Cuenta principal ", TipoCuenta.Debito, PersonaId, 0m, Moneda.COP, EntidadId, FechaCorte, " ");

		// Assert
		Assert.Equal(Guid.Empty, cuenta.Id);
		Assert.Equal("Cuenta principal", cuenta.Nombre);
		Assert.Null(cuenta.Observacion);
		Assert.Empty(cuenta.NotasContables);
	}

	[Fact]
	public void Constructor_WhenDataIsInvalid_ShouldThrowOneErrorPerField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new CuentaContable(
			"", (TipoCuenta)99, Guid.Empty, -1m, (Moneda)99, Guid.Empty, DateOnly.MinValue, new string('x', CuentaContable.ObservacionLongitudMaxima + 1)));

		// Assert: the sign of the balance depends on the type, so with an invalid type only the type is reported.
		Assert.Equal(7, exception.Errors.Length);
	}

	[Fact]
	public void Constructor_WhenRequiredDataIsMissing_ShouldThrowOneRequiredErrorPerField()
	{
		// Act: null is "not given"; no field may fall back to a default (Moneda 0 is USD, a valid currency).
		var exception = Assert.Throws<ValidationSetException>(() => new CuentaContable(null, null, null, null, null, null, null, null));

		// Assert: every field except the optional remark.
		Assert.Equal(7, exception.Errors.Length);
		Assert.All(exception.Errors, error => Assert.EndsWith("Es obligatorio", error.Message));
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Act
		var cuenta = new CuentaContable(Guid.NewGuid(), "abc", TipoCuenta.Credito, Guid.Empty, -5m, 0m, Moneda.USD, Guid.Empty, DateOnly.MinValue, "");

		// Assert
		Assert.Equal(-5m, cuenta.Saldo);
	}

	[Fact]
	public void Constructor_WhenSaldoHasMoreDecimalsThanAllowed_ShouldThrow()
	{
		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() =>
			new CuentaContable("Cuenta principal", TipoCuenta.Debito, PersonaId, 10.001m, Moneda.COP, EntidadId, FechaCorte, ""));
		Assert.Single(exception.Errors);
	}

	[Fact]
	public void Actualizar_WhenDataIsValid_ShouldUpdateAllButPersonaAndSaldo()
	{
		// Arrange
		var cuenta = Rehidratada();
		var otraEntidad = Guid.NewGuid();

		// Act
		cuenta.Actualizar("Cuenta ahorros", TipoCuenta.Inversion, Moneda.USD, otraEntidad, FechaCorte.AddDays(1), " Nota ");

		// Assert
		Assert.Equal("Cuenta ahorros", cuenta.Nombre);
		Assert.Equal(TipoCuenta.Inversion, cuenta.Tipo);
		Assert.Equal(Moneda.USD, cuenta.Moneda);
		Assert.Equal(otraEntidad, cuenta.IdEntidadFinanciera);
		Assert.Equal(FechaCorte.AddDays(1), cuenta.FechaCorte);
		Assert.Equal("Nota", cuenta.Observacion);
		Assert.Equal(PersonaId, cuenta.PersonaId);
		Assert.Equal(100m, cuenta.Saldo);
	}

	[Fact]
	public void Actualizar_WhenDataIsInvalid_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var cuenta = Rehidratada();

		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			cuenta.Actualizar("", TipoCuenta.Inversion, Moneda.COP, EntidadId, FechaCorte, ""));

		// Assert
		Assert.Single(exception.Errors);
		Assert.Equal("Cuenta principal", cuenta.Nombre);
		Assert.Equal(TipoCuenta.Debito, cuenta.Tipo);
	}

	[Fact]
	public void Actualizar_WhenUnchangedDataBreaksCurrentRules_ShouldOnlyValidateChangedData()
	{
		// Arrange: name shorter than the current minimum.
		var cuenta = Rehidratada(nombre: "abc");

		// Act
		cuenta.Actualizar("abc", TipoCuenta.Credito, Moneda.COP, EntidadId, FechaCorte, "");

		// Assert
		Assert.Equal(TipoCuenta.Credito, cuenta.Tipo);
	}

	[Theory]
	[InlineData(TipoNota.Credito, 140)]
	[InlineData(TipoNota.Debito, 60)]
	[InlineData(TipoNota.Debito, 0)]
	public void RegistrarMovimiento_WhenBalanceStaysAboveMinimum_ShouldApplyNote(TipoNota tipo, int saldoEsperado)
	{
		// Arrange
		var cuenta = Rehidratada();
		decimal valor = Math.Abs(saldoEsperado - cuenta.Saldo);

		// Act
		cuenta.RegistrarMovimiento(new NotaContable(valor, tipo, Fecha, null, cuenta.Id));

		// Assert
		Assert.Equal(saldoEsperado, cuenta.Saldo);
	}

	[Fact]
	public void RegistrarMovimiento_WhenDebitExceedsBalance_ShouldThrowAndKeepBalance()
	{
		// Arrange
		var cuenta = Rehidratada();

		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			cuenta.RegistrarMovimiento(new NotaContable(100.01m, TipoNota.Debito, Fecha, null, cuenta.Id)));

		// Assert
		Assert.Single(exception.Errors);
		Assert.Equal(100m, cuenta.Saldo);
	}

	[Fact]
	public void RegistrarMovimiento_WhenNoteBelongsToAnotherAccount_ShouldThrowArgumentException()
	{
		// Arrange
		var cuenta = Rehidratada();

		// Act & Assert
		Assert.Throws<ArgumentException>(() => cuenta.RegistrarMovimiento(new NotaContable(10m, TipoNota.Credito, Fecha, null, Guid.NewGuid())));
		Assert.Equal(100m, cuenta.Saldo);
	}

	[Fact]
	public void CorregirMovimiento_WhenNoteChangesFromDebitToCredit_ShouldReplaceItsEffect()
	{
		// Arrange: a 30 debit already moved the balance from 130 to 100.
		var cuenta = Rehidratada();
		var nota = new NotaContable(Guid.NewGuid(), 30m, TipoNota.Debito, Fecha, null, cuenta.Id, null, null, null, null);
		decimal anterior = nota.ValorConSigno;
		nota.Actualizar(20m, TipoNota.Credito, Fecha, null, null, null);

		// Act
		cuenta.CorregirMovimiento(anterior, nota);

		// Assert: 130 + 20.
		Assert.Equal(150m, cuenta.Saldo);
	}

	[Fact]
	public void AnularMovimiento_WhenCreditWasAlreadySpent_ShouldThrowAndKeepBalance()
	{
		// Arrange: removing a 150 credit would leave -50.
		var cuenta = Rehidratada();
		var nota = new NotaContable(Guid.NewGuid(), 150m, TipoNota.Credito, Fecha, null, cuenta.Id, null, null, null, null);

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => cuenta.AnularMovimiento(nota));
		Assert.Equal(100m, cuenta.Saldo);
	}

	[Fact]
	public void AnularMovimiento_WhenDebitIsRemoved_ShouldGiveTheValueBack()
	{
		// Arrange
		var cuenta = Rehidratada();

		// Act
		cuenta.AnularMovimiento(new NotaContable(Guid.NewGuid(), 40m, TipoNota.Debito, Fecha, null, cuenta.Id, null, null, null, null));

		// Assert
		Assert.Equal(140m, cuenta.Saldo);
	}
}
