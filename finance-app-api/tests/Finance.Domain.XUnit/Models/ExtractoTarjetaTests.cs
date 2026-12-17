using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class ExtractoTarjetaTests
{
	private static readonly TasaIngresada Tasa = new(2m, TipoTasa.MensualVencida);
	private static readonly Guid CuentaId = Guid.NewGuid();
	/// <summary>Closes on the 15th and is paid until the 5th.</summary>
	private static readonly TarjetaCredito Tarjeta = new(CuentaId, 15, 5, 5000000m, Tasa, Tasa);
	private static readonly DateOnly Diciembre = Fecha("2026-12-15");

	private static DateOnly Fecha(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	private static NotaContable Compra(decimal valor, int cuotas, string fecha, string descripcion = "Compra")
		=> new(valor, TipoNota.Debito, Fecha(fecha), descripcion, CuentaId, plan: new PlanIngresado(cuotas, 2m, false, null));

	private static NotaContable Pago(decimal valor, string fecha) => new(valor, TipoNota.Credito, Fecha(fecha), null, CuentaId);

	private static ExtractoTarjeta Extracto(DateOnly corte, decimal saldoInicial, params NotaContable[] notas)
	{
		var cuenta = new CuentaContable("Tarjeta", TipoCuenta.Credito, Guid.NewGuid(), saldoInicial, Moneda.COP, Guid.NewGuid(), Diciembre, null);
		return new ExtractoTarjeta(cuenta, Tarjeta, notas, corte);
	}

	[Fact]
	public void Extracto_WhenThereAreNewAndEarlierPurchases_ShouldBillTheRightInstalmentOfEach()
	{
		// Arrange
		NotaContable[] notas = { Compra(1200m, 3, "2026-12-05", "Nueva"), Compra(600m, 2, "2026-11-10", "Anterior"), Compra(90m, 1, "2026-12-16", "Futura"), Compra(50m, 1, "2026-11-01", "Pagada") };

		// Act
		ExtractoTarjeta extracto = Extracto(Diciembre, 0m, notas);

		// Assert: 400 + 8 of the new one; 300 + 6 of the second instalment.
		Assert.Equal(new[] { ("Nueva", 1, true), ("Anterior", 2, false) }, extracto.Lineas.Select(l => (l.Compra.Nota.Comentario!, l.Cuota.Numero, l.EsNueva)));
		Assert.Equal((700m, 14m, 714m), (extracto.ValorCuotas, extracto.Intereses, extracto.Total));
		Assert.Equal((Fecha("2026-11-15"), Fecha("2027-01-15"), Fecha("2027-01-05")), (extracto.CorteAnterior, extracto.CorteSiguiente, extracto.FechaLimitePago));
	}

	[Fact]
	public void Extracto_WhenTheNextOneIsRead_ShouldAdvanceEachPendingInstalmentByOne()
	{
		// Arrange
		NotaContable[] notas = { Compra(1200m, 3, "2026-12-05"), Compra(600m, 2, "2026-11-10") };

		// Act
		ExtractoTarjeta siguiente = Extracto(Extracto(Diciembre, 0m, notas).CorteSiguiente, 0m, notas);

		// Assert: the one of two instalments is over.
		Assert.Equal(2, Assert.Single(siguiente.Lineas).Cuota.Numero);
	}

	[Theory]
	[InlineData("2026-12-15", 0, EstadoExtracto.Abierto)]
	[InlineData("2026-12-16", 0, EstadoExtracto.Pendiente)]
	[InlineData("2027-01-05", 407.99, EstadoExtracto.Pendiente)]
	[InlineData("2027-01-06", 407.99, EstadoExtracto.Vencido)]
	[InlineData("2027-01-06", 408, EstadoExtracto.Pagado)]
	[InlineData("2026-12-20", 500, EstadoExtracto.Pagado)]
	public void Estado_WhenDayAndPaymentsVary_ShouldWarnOnlyIfSomethingIsLeft(string hoy, decimal pagado, EstadoExtracto estado)
	{
		// Arrange
		var notas = new List<NotaContable> { Compra(1200m, 3, "2026-12-05") };
		if (pagado > 0) notas.Add(Pago(pagado, "2026-12-16"));

		// Act
		ExtractoTarjeta extracto = Extracto(Diciembre, 0m, notas.ToArray());

		// Assert
		Assert.Equal((estado, Math.Min(pagado, 408m), Math.Max(0m, 408m - pagado)), (extracto.Estado(Fecha(hoy)), extracto.Pagado, extracto.Pendiente));
	}

	[Fact]
	public void SaldoAnterior_WhenAnEarlierStatementWasNotFullyPaid_ShouldCarryWhatIsLeft()
	{
		// Arrange: 100 billed in November and 60 of them paid; 50 more in December.
		NotaContable[] notas = { Compra(100m, 1, "2026-11-10"), Pago(60m, "2026-12-01"), Compra(50m, 1, "2026-12-05"), Pago(50m, "2026-12-20") };

		// Act
		ExtractoTarjeta extracto = Extracto(Diciembre, 0m, notas);

		// Assert
		Assert.Equal((40m, 50m, 50m, 40m), (extracto.SaldoAnterior, extracto.Total, extracto.Pagado, extracto.Pendiente));
	}

	[Fact]
	public void Pagado_WhenPaidLateInTheNextPeriod_ShouldSettleTheOldestStatementFirst()
	{
		// Arrange: both statements, of 100 and 50, are paid together after the second one closes.
		NotaContable[] notas = { Compra(100m, 1, "2026-11-10"), Compra(50m, 1, "2026-12-05"), Pago(170m, "2026-12-20") };

		// Act
		ExtractoTarjeta noviembre = Extracto(Fecha("2026-11-15"), 0m, notas);
		ExtractoTarjeta diciembre = Extracto(Diciembre, 0m, notas);
		ExtractoTarjeta enero = Extracto(Fecha("2027-01-15"), 0m, notas);

		// Assert: the 20 left are in favour of the next one.
		Assert.Equal((100m, EstadoExtracto.Pagado), (noviembre.Pagado, noviembre.Estado(Fecha("2026-12-21"))));
		Assert.Equal((100m, 150m, 0m), (diciembre.SaldoAnterior, diciembre.Pagado, diciembre.Pendiente));
		Assert.Equal(-20m, enero.SaldoAnterior);
	}

	[Fact]
	public void SaldoAnterior_WhenPaidBeforeItCloses_ShouldReduceWhatIsLeft()
	{
		// Act
		ExtractoTarjeta extracto = Extracto(Diciembre, 0m, Compra(50m, 1, "2026-12-05"), Pago(50m, "2026-12-06"));

		// Assert
		Assert.Equal((-50m, 0m, EstadoExtracto.Pagado), (extracto.SaldoAnterior, extracto.Pendiente, extracto.Estado(Fecha("2026-12-16"))));
	}

	[Fact]
	public void SaldoAnterior_WhenCardHasOpeningDebt_ShouldIncludeIt()
	{
		// Act & Assert
		Assert.Equal((300m, 350m), (Extracto(Diciembre, -300m).SaldoAnterior, Extracto(Diciembre, -300m, Compra(50m, 1, "2026-12-05")).Pendiente));
	}

	[Fact]
	public void Intereses_WhenCharged_ShouldNotBeBilledAgainAsAPurchase()
	{
		// Arrange
		NotaContable intereses = NotaContable.DeIntereses(CuentaId, Diciembre, 8m);

		// Act
		ExtractoTarjeta extracto = Extracto(Diciembre, 0m, Compra(1200m, 3, "2026-12-05"), intereses);

		// Assert
		Assert.Equal((408m, 8m, 8m), (extracto.Total, extracto.Intereses, extracto.InteresesRegistrados));
		Assert.Equal((TipoNota.Debito, Diciembre, "Intereses del corte 2026-12-15"), (intereses.Tipo, intereses.Fecha, intereses.Comentario));
	}

	[Fact]
	public void Actualizar_WhenNoteChargesInterest_ShouldRejectAnotherType()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 8m, TipoNota.Debito, Diciembre, "Intereses", CuentaId, null, null, null, null, null, Diciembre);

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => nota.Actualizar(8m, TipoNota.Credito, Diciembre, "Intereses", null, null));
	}

	[Theory]
	[InlineData("2026-12-15", "2026-11-15")]
	[InlineData("2026-12-16", "2026-12-15")]
	public void UltimoCorteCerrado_WhenTodayIsAroundTheStatementDate_ShouldExcludeTheOneOfToday(string hoy, string corte)
	{
		// Act & Assert
		Assert.Equal(Fecha(corte), Tarjeta.UltimoCorteCerrado(Fecha(hoy)));
	}
}
