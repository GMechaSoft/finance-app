using Finance.Domain.Models;
using MediatR;

namespace Finance.Application.Features.Tarjetas;

/// <summary>Stores the card data of an account, or replaces it. Any field may be missing: the validators report it.</summary>
public sealed record GuardarTarjetaCreditoCommand : IRequest<TarjetaCreditoDto>
{
	/// <summary>Account of the card; the route sets it.</summary>
	public Guid CuentaId { get; init; }
	/// <summary>Day of the month in which the statement closes, from 1 to 31 (required).</summary>
	public int? DiaCorte { get; init; }
	/// <summary>Day of the month in which the payment is due, from 1 to 31 (required).</summary>
	public int? DiaLimitePago { get; init; }
	/// <summary>Credit limit (required).</summary>
	public decimal? Cupo { get; init; }
	/// <summary>Rate of purchases, annual or monthly (required).</summary>
	public TasaIngresada? TasaCompras { get; init; }
	/// <summary>Rate of cash advances, annual or monthly (required).</summary>
	public TasaIngresada? TasaAvances { get; init; }
}
