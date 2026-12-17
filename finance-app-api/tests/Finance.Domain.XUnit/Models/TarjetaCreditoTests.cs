using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class TarjetaCreditoTests
{
	private static readonly TasaIngresada Anual = new(26.824179m, TipoTasa.EfectivaAnual);
	private static readonly TasaIngresada Mensual = new(2m, TipoTasa.MensualVencida);

	private static TarjetaCredito Tarjeta(int corte = 15, int limite = 5, decimal cupo = 1000m)
		=> new(Guid.NewGuid(), corte, limite, cupo, Anual, Mensual);

	private static DateOnly Fecha(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	[Theory]
	[InlineData(2, 26.824179)]
	[InlineData(0, 0)]
	[InlineData(1.5, 19.561817)]
	[InlineData(2.1734, 29.435721)]
	public void TasaInteres_WhenMonthly_ShouldConvertToAnnualAndBack(decimal mensual, decimal anual)
	{
		// Act
		var tasa = TasaInteres.DesdeMensualVencida(mensual);

		// Assert
		Assert.Equal(anual, tasa.EfectivaAnual, 4);
		Assert.Equal(mensual, tasa.MensualVencida);
	}

	[Fact]
	public void TasaInteres_WhenAnnualIsTypedAsMonthly_ShouldBeRejected()
	{
		// Act & Assert: 28 % a month is more than 1800 % a year.
		Assert.Throws<ValidationSetException>(() => new TarjetaCredito(Guid.NewGuid(), 15, 5, 1000m, new TasaIngresada(28m, TipoTasa.MensualVencida), Mensual));
	}

	[Fact]
	public void Constructor_WhenDataIsValid_ShouldKeepTheAccountIdAndBothRates()
	{
		// Arrange
		var cuentaId = Guid.NewGuid();

		// Act
		var tarjeta = new TarjetaCredito(cuentaId, 31, 15, 5000000m, Anual, Mensual);

		// Assert: both were typed in a different way and are the same rate.
		Assert.Equal((cuentaId, 31, 15, 5000000m), (tarjeta.Id, tarjeta.DiaCorte, tarjeta.DiaLimitePago, tarjeta.Cupo));
		Assert.Equal(2m, tarjeta.TasaCompras.MensualVencida);
		Assert.Equal(tarjeta.TasaCompras, tarjeta.TasaAvances);
	}

	[Fact]
	public void Constructor_WhenEverythingIsMissing_ShouldReportEachField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new TarjetaCredito(null, null, null, null, null, null));

		// Assert: the id, two days, the limit, and the value and type of both rates.
		Assert.Equal(8, exception.Errors.Length);
	}

	[Theory]
	[InlineData(0, 5, 100)]
	[InlineData(32, 5, 100)]
	[InlineData(15, 0, 100)]
	[InlineData(15, 5, 0)]
	[InlineData(15, 5, 10.001)]
	public void Actualizar_WhenDataIsInvalid_ShouldThrowAndChangeNothing(int corte, int limite, decimal cupo)
	{
		// Arrange
		TarjetaCredito tarjeta = Tarjeta();

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => tarjeta.Actualizar(corte, limite, cupo, Anual, Anual));
		Assert.Equal((15, 5, 1000m), (tarjeta.DiaCorte, tarjeta.DiaLimitePago, tarjeta.Cupo));
	}

	[Theory]
	[InlineData(-300, 700)]
	[InlineData(0, 1000)]
	[InlineData(50, 1000)]
	[InlineData(-1200, -200)]
	public void CupoDisponible_WhenBalanceIsKnown_ShouldSubtractOnlyWhatIsOwed(decimal saldo, decimal disponible)
	{
		// Arrange
		var cuenta = new CuentaContable("Tarjeta", TipoCuenta.Credito, Guid.NewGuid(), saldo, Moneda.COP, Guid.NewGuid(), new DateOnly(2026, 12, 15), null);

		// Act & Assert
		Assert.Equal(disponible, Tarjeta().CupoDisponible(cuenta));
	}

	[Theory]
	[InlineData(15, "2026-12-15", "2026-12-15")]
	[InlineData(15, "2026-12-16", "2027-01-15")]
	[InlineData(31, "2027-02-10", "2027-02-28")]
	[InlineData(31, "2027-03-01", "2027-03-31")]
	public void CorteDe_WhenDateIsGiven_ShouldReturnTheStatementThatBillsIt(int dia, string fecha, string corte)
	{
		// Act & Assert
		Assert.Equal(Fecha(corte), Tarjeta(dia).CorteDe(Fecha(fecha)));
	}

	[Fact]
	public void CorteSiguiente_WhenAShortMonthIsCrossed_ShouldReturnToTheDayOfTheCard()
	{
		// Arrange
		TarjetaCredito tarjeta = Tarjeta(31);

		// Act
		DateOnly febrero = tarjeta.CorteSiguiente(Fecha("2027-01-31"));

		// Assert
		Assert.Equal(Fecha("2027-02-28"), febrero);
		Assert.Equal(Fecha("2027-03-31"), tarjeta.CorteSiguiente(febrero));
		Assert.Equal(Fecha("2027-01-31"), tarjeta.CorteAnterior(febrero));
	}

	[Theory]
	[InlineData(15, 5, "2026-12-15", "2027-01-05")]
	[InlineData(5, 25, "2026-12-05", "2026-12-25")]
	[InlineData(15, 15, "2026-12-15", "2027-01-15")]
	public void LimiteDePago_WhenStatementCloses_ShouldBeTheNextPaymentDay(int corte, int limite, string fecha, string esperado)
	{
		// Act & Assert
		Assert.Equal(Fecha(esperado), Tarjeta(corte, limite).LimiteDePago(Fecha(fecha)));
	}
}
