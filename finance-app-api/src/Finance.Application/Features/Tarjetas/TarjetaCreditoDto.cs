using Finance.Domain.Models;

namespace Finance.Application.Features.Tarjetas;

/// <summary>Card data of an account, with what depends on its balance and on today's date.</summary>
public sealed record TarjetaCreditoDto
{
	/// <summary>Day of the month in which the statement closes.</summary>
	public int DiaCorte { get; init; }
	/// <summary>Day of the month in which the payment is due.</summary>
	public int DiaLimitePago { get; init; }
	/// <summary>Credit limit.</summary>
	public decimal Cupo { get; init; }
	/// <summary>What is owed now.</summary>
	public decimal SaldoAdeudado { get; init; }
	/// <summary>Credit limit minus what is owed; negative when the card is overdrawn.</summary>
	public decimal CupoDisponible { get; init; }
	/// <summary>Rate of purchases.</summary>
	public required TasaDto TasaCompras { get; init; }
	/// <summary>Rate of cash advances.</summary>
	public required TasaDto TasaAvances { get; init; }
	/// <summary>Next statement date, today included.</summary>
	public DateOnly ProximoCorte { get; init; }
	/// <summary>Date by which that statement must be paid.</summary>
	public DateOnly ProximoLimitePago { get; init; }

	internal static TarjetaCreditoDto Desde(CuentaContable cuenta, TarjetaCredito tarjeta, DateOnly hoy)
	{
		DateOnly corte = tarjeta.CorteDe(hoy);
		return new TarjetaCreditoDto
		{
			DiaCorte = tarjeta.DiaCorte,
			DiaLimitePago = tarjeta.DiaLimitePago,
			Cupo = tarjeta.Cupo,
			SaldoAdeudado = cuenta.SaldoAdeudado,
			CupoDisponible = tarjeta.CupoDisponible(cuenta),
			TasaCompras = new TasaDto(tarjeta.TasaCompras.EfectivaAnual, tarjeta.TasaCompras.MensualVencida),
			TasaAvances = new TasaDto(tarjeta.TasaAvances.EfectivaAnual, tarjeta.TasaAvances.MensualVencida),
			ProximoCorte = corte,
			ProximoLimitePago = tarjeta.LimiteDePago(corte)
		};
	}
}

/// <summary>The same rate in its two forms, as percentages.</summary>
/// <param name="EfectivaAnual">Effective annual rate.</param>
/// <param name="MensualVencida">Monthly rate.</param>
public sealed record TasaDto(decimal EfectivaAnual, decimal MensualVencida);
