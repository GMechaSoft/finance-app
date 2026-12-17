using Finance.Domain.Models;

namespace Finance.Application.Features.Compras;

/// <summary>Purchase data received from the client. Any field may be missing: the validators report which ones are required.</summary>
public abstract record DatosCompra
{
	/// <summary>Total value (required): greater than zero, with at most two decimals.</summary>
	public decimal? Valor { get; init; }
	/// <summary>Date of the purchase (required).</summary>
	public DateOnly? Fecha { get; init; }
	/// <summary>Description (required).</summary>
	public string? Descripcion { get; init; }
	/// <summary>Number of instalments (required), from 1.</summary>
	public int? NumeroCuotas { get; init; }
	/// <summary>Monthly rate, as a percentage. If it is missing, the one of the card is used.</summary>
	public decimal? TasaMensual { get; init; }
	/// <summary>It is a cash advance (required).</summary>
	public bool? EsAvance { get; init; }
	/// <summary>Filing number of a deferral or a claim (optional).</summary>
	public string? Radicado { get; init; }
	/// <summary>Category (optional).</summary>
	public Guid? CategoriaId { get; init; }
	/// <summary>Concept (optional); it requires its category.</summary>
	public Guid? ConceptoId { get; init; }

	internal PlanIngresado Plan => new(NumeroCuotas, TasaMensual, EsAvance, Radicado);
}
