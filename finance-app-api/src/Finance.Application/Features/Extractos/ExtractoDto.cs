using Finance.Domain.Models;

namespace Finance.Application.Features.Extractos;

/// <summary>Statement of a card: what it bills and how much of it is paid.</summary>
public sealed record ExtractoDto
{
	/// <summary>Day in which it closes.</summary>
	public DateOnly Corte { get; init; }
	/// <summary>Date of the statement before this one.</summary>
	public DateOnly CorteAnterior { get; init; }
	/// <summary>Date of the statement after this one.</summary>
	public DateOnly CorteSiguiente { get; init; }
	/// <summary>Last day to pay it.</summary>
	public DateOnly FechaLimitePago { get; init; }
	/// <summary>Situation today.</summary>
	public EstadoExtracto Estado { get; init; }
	/// <summary>Instalments billed, from the newest purchase to the oldest.</summary>
	public required IReadOnlyList<CuotaExtractoDto> Cuotas { get; init; }
	/// <summary>Sum of the instalments, without interest.</summary>
	public decimal ValorCuotas { get; init; }
	/// <summary>Sum of the interest.</summary>
	public decimal Intereses { get; init; }
	/// <summary>Total of the month: instalments plus interest.</summary>
	public decimal Total { get; init; }
	/// <summary>Interest already charged to the balance of the card.</summary>
	public decimal InteresesRegistrados { get; init; }
	/// <summary>Unpaid when it closed, from the opening debt and earlier statements; negative when the payments were ahead.</summary>
	public decimal SaldoAnterior { get; init; }
	/// <summary>Part of the payments received after it closed that covers it, at any later date.</summary>
	public decimal Pagado { get; init; }
	/// <summary>What is left to pay, with what came from before.</summary>
	public decimal Pendiente { get; init; }

	internal static ExtractoDto Desde(ExtractoTarjeta extracto, DateOnly hoy) => new()
	{
		Corte = extracto.Corte,
		CorteAnterior = extracto.CorteAnterior,
		CorteSiguiente = extracto.CorteSiguiente,
		FechaLimitePago = extracto.FechaLimitePago,
		Estado = extracto.Estado(hoy),
		Cuotas = extracto.Lineas.Select(CuotaExtractoDto.Desde).ToArray(),
		ValorCuotas = extracto.ValorCuotas,
		Intereses = extracto.Intereses,
		Total = extracto.Total,
		InteresesRegistrados = extracto.InteresesRegistrados,
		SaldoAnterior = extracto.SaldoAnterior,
		Pagado = extracto.Pagado,
		Pendiente = extracto.Pendiente
	};
}

/// <summary>An instalment in a statement.</summary>
public sealed record CuotaExtractoDto
{
	/// <summary>Purchase it belongs to.</summary>
	public Guid CompraId { get; init; }
	/// <summary>Date of the purchase.</summary>
	public DateOnly Fecha { get; init; }
	/// <summary>Description of the purchase; <see langword="null"/> if it has none.</summary>
	public string? Descripcion { get; init; }
	/// <summary>It is a new purchase: this is its first instalment.</summary>
	public bool EsNueva { get; init; }
	/// <summary>Position of the instalment, from 1.</summary>
	public int Numero { get; init; }
	/// <summary>Number of instalments of the purchase.</summary>
	public int NumeroCuotas { get; init; }
	/// <summary>Value of the instalment, without interest.</summary>
	public decimal Valor { get; init; }
	/// <summary>Interest billed with it.</summary>
	public decimal Interes { get; init; }
	/// <summary>Value plus interest.</summary>
	public decimal Total { get; init; }
	/// <summary>What is left of the purchase for later statements.</summary>
	public decimal SaldoRestante { get; init; }

	internal static CuotaExtractoDto Desde(LineaExtracto linea) => new()
	{
		CompraId = linea.Compra.Nota.Id,
		Fecha = linea.Compra.Nota.Fecha,
		Descripcion = linea.Compra.Nota.Comentario,
		EsNueva = linea.EsNueva,
		Numero = linea.Cuota.Numero,
		NumeroCuotas = linea.Compra.Cuotas.Count,
		Valor = linea.Cuota.Valor,
		Interes = linea.Cuota.Interes,
		Total = linea.Cuota.Total,
		SaldoRestante = linea.Cuota.Saldo - linea.Cuota.Valor
	};
}
