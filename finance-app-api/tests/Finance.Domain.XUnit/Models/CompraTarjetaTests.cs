using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CompraTarjetaTests
{
	private static readonly TasaIngresada Tasa = new(2m, TipoTasa.MensualVencida);
	/// <summary>Closes on the 15th.</summary>
	private static readonly TarjetaCredito Tarjeta = new(Guid.NewGuid(), 15, 5, 5000000m, Tasa, Tasa);

	private static DateOnly Fecha(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	private static NotaContable Nota(decimal valor, int? cuotas, string fecha = "2026-12-05", bool? avance = false, decimal? tasa = 2m, string? descripcion = "Nevera", TipoNota tipo = TipoNota.Debito, string? radicado = null)
		=> new(valor, tipo, Fecha(fecha), descripcion, Tarjeta.Id, plan: new PlanIngresado(cuotas, tasa, avance, radicado));

	private static CompraTarjeta Compra(decimal valor, int cuotas, string fecha = "2026-12-05", bool avance = false)
		=> new(Nota(valor, cuotas, fecha, avance), Tarjeta);

	[Fact]
	public void Cuotas_WhenPurchaseIsDeferred_ShouldChargeProportionalInterestFirstAndOnTheBalanceAfterwards()
	{
		// Act: 10 days from the purchase to the first statement.
		CompraTarjeta compra = Compra(1200m, 3);

		// Assert: 1200 x 2 % x 10/30 = 8; 800 x 2 % = 16; 400 x 2 % = 8.
		Assert.Equal(
			new[]
			{
				new CuotaCompra(1, Fecha("2026-12-15"), 1200m, 400m, 8m),
				new CuotaCompra(2, Fecha("2027-01-15"), 800m, 400m, 16m),
				new CuotaCompra(3, Fecha("2027-02-15"), 400m, 400m, 8m)
			},
			compra.Cuotas);
		Assert.Equal((400m, 32m, 408m), (compra.ValorCuota, compra.InteresTotal, compra.Cuotas[0].Total));
	}

	[Theory]
	[InlineData(false, 0)]
	[InlineData(true, 8)]
	public void Cuotas_WhenThereIsOne_ShouldChargeInterestOnlyToAnAdvance(bool avance, decimal interes)
	{
		// Act & Assert
		Assert.Equal(interes, Assert.Single(Compra(1200m, 1, avance: avance).Cuotas).Interes);
	}

	[Theory]
	[InlineData("2026-12-15", "2026-12-15", 0)]
	[InlineData("2026-12-16", "2027-01-15", 24)]
	public void Cuotas_WhenPurchaseIsAroundTheStatementDate_ShouldBeBilledInTheRightOne(string fecha, string corte, decimal interes)
	{
		// Act
		CuotaCompra primera = Compra(1200m, 3, fecha).Cuotas[0];

		// Assert
		Assert.Equal((Fecha(corte), interes), (primera.Corte, primera.Interes));
	}

	[Theory]
	[InlineData(100, 3, 33.33, 33.34)]
	[InlineData(0.05, 10, 0, 0.05)]
	public void Cuotas_WhenValueIsNotDivisible_ShouldAddUpToTheValue(decimal valor, int cuotas, decimal cuota, decimal ultima)
	{
		// Act
		CompraTarjeta compra = Compra(valor, cuotas);

		// Assert
		Assert.Equal((cuota, ultima), (compra.ValorCuota, compra.Cuotas[^1].Valor));
		Assert.Equal(valor, compra.Cuotas.Sum(c => c.Valor));
	}

	[Theory]
	[InlineData("2026-12-15", 0, 1200)]
	[InlineData("2026-12-16", 1, 800)]
	[InlineData("2027-01-16", 2, 400)]
	[InlineData("2028-01-01", 3, 0)]
	public void SaldoPendiente_WhenStatementsClose_ShouldSubtractTheBilledInstalments(string hoy, int facturadas, decimal saldo)
	{
		// Arrange
		CompraTarjeta compra = Compra(1200m, 3);

		// Act & Assert
		Assert.Equal((facturadas, saldo), (compra.CuotasFacturadas(Fecha(hoy)), compra.SaldoPendiente(Fecha(hoy))));
	}

	[Fact]
	public void Constructor_WhenDebitHasNoPlan_ShouldBeOneInstalmentWithoutInterest()
	{
		// Act
		var compra = new CompraTarjeta(new NotaContable(50m, TipoNota.Debito, Fecha("2026-12-05"), null, Tarjeta.Id), Tarjeta);

		// Assert
		Assert.Equal(new CuotaCompra(1, Fecha("2026-12-15"), 50m, 50m, 0m), Assert.Single(compra.Cuotas));
	}

	[Fact]
	public void Constructor_WhenNoteIsACreditOrOfAnotherAccount_ShouldThrow()
	{
		// Act & Assert
		Assert.Throws<ArgumentException>(() => new CompraTarjeta(new NotaContable(50m, TipoNota.Credito, Fecha("2026-12-05"), null, Tarjeta.Id), Tarjeta));
		Assert.Throws<ArgumentException>(() => new CompraTarjeta(new NotaContable(50m, TipoNota.Debito, Fecha("2026-12-05"), null, Guid.NewGuid()), Tarjeta));
	}

	[Fact]
	public void NotaConPlan_WhenDataIsMissing_ShouldReportEachField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => Nota(100m, cuotas: null, avance: null, tasa: null, descripcion: " "));

		// Assert: instalments, rate, advance and description.
		Assert.Equal(4, exception.Errors.Length);
	}

	[Theory]
	[InlineData(0, 2, TipoNota.Debito, 1)]
	[InlineData(121, 2, TipoNota.Debito, 1)]
	[InlineData(3, -1, TipoNota.Debito, 1)]
	[InlineData(3, 6, TipoNota.Debito, 1)]
	[InlineData(3, 2.1234567, TipoNota.Debito, 1)]
	[InlineData(3, 2, TipoNota.Credito, 1)]
	[InlineData(3, 2, TipoNota.Debito, 51)]
	public void NotaConPlan_WhenDataIsInvalid_ShouldThrow(int cuotas, decimal tasa, TipoNota tipo, int largoRadicado)
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => Nota(100m, cuotas, tasa: tasa, tipo: tipo, radicado: new string('1', largoRadicado)));
	}

	[Fact]
	public void Actualizar_WhenNoteIsAPurchase_ShouldKeepThePlanAndWhatMakesItAPurchase()
	{
		// Arrange
		var nota = new NotaContable(Guid.NewGuid(), 100m, TipoNota.Debito, Fecha("2026-12-05"), "Nevera", Tarjeta.Id, null, null, null, null, new PlanDeCuotas(3, 2m, false, "R-1"));

		// Act
		nota.Actualizar(200m, TipoNota.Debito, nota.Fecha, "Nevera nueva", null, null);

		// Assert
		Assert.Equal(new PlanDeCuotas(3, 2m, false, "R-1"), nota.PlanDeCuotas);
		Assert.Throws<ValidationSetException>(() => nota.Actualizar(200m, TipoNota.Credito, nota.Fecha, "Nevera", null, null));
		Assert.Throws<ValidationSetException>(() => nota.Actualizar(200m, TipoNota.Debito, nota.Fecha, null, null, null));
		nota.Actualizar(200m, TipoNota.Debito, nota.Fecha, "Nevera", null, null, new PlanIngresado(6, 1.5m, false, null));
		Assert.Equal(new PlanDeCuotas(6, 1.5m, false, null), nota.PlanDeCuotas);
	}
}
