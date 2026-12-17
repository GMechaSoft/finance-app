using Finance.Domain.Models;

namespace Finance.Application.Features.Compras;

/// <summary>A purchase with its instalments, and what is pending today.</summary>
public sealed record CompraDto
{
	/// <summary>Id of the purchase: the one of its debit note.</summary>
	public Guid Id { get; init; }
	/// <summary>Account of the card.</summary>
	public Guid CuentaId { get; init; }
	/// <summary>Date of the purchase.</summary>
	public DateOnly Fecha { get; init; }
	/// <summary>Description; <see langword="null"/> in a debit that was registered as a plain movement without comment.</summary>
	public string? Descripcion { get; init; }
	/// <summary>Total value.</summary>
	public decimal Valor { get; init; }
	/// <summary>Number of instalments.</summary>
	public int NumeroCuotas { get; init; }
	/// <summary>Monthly rate, as a percentage; <see langword="null"/> in a debit that was registered as a plain movement.</summary>
	public decimal? TasaMensual { get; init; }
	/// <summary>It is a cash advance.</summary>
	public bool EsAvance { get; init; }
	/// <summary>Filing number; <see langword="null"/> if there is none.</summary>
	public string? Radicado { get; init; }
	/// <summary>Category; <see langword="null"/> if it is not classified.</summary>
	public Guid? CategoriaId { get; init; }
	/// <summary>Concept; <see langword="null"/> if it has none.</summary>
	public Guid? ConceptoId { get; init; }
	/// <summary>Value of each instalment, without interest.</summary>
	public decimal ValorCuota { get; init; }
	/// <summary>Instalments in statements already closed.</summary>
	public int CuotasFacturadas { get; init; }
	/// <summary>Total value minus the instalments already billed.</summary>
	public decimal Saldo { get; init; }
	/// <summary>Interest of the whole purchase.</summary>
	public decimal InteresTotal { get; init; }
	/// <summary>Every instalment, in order.</summary>
	public required IReadOnlyList<CuotaCompra> Cuotas { get; init; }

	internal static CompraDto Desde(CompraTarjeta compra, DateOnly hoy)
	{
		NotaContable nota = compra.Nota;
		return new CompraDto
		{
			Id = nota.Id,
			CuentaId = nota.CuentaId,
			Fecha = nota.Fecha,
			Descripcion = nota.Comentario,
			Valor = nota.Valor,
			NumeroCuotas = compra.Cuotas.Count,
			TasaMensual = nota.PlanDeCuotas?.TasaMensual,
			EsAvance = nota.PlanDeCuotas?.EsAvance ?? false,
			Radicado = nota.PlanDeCuotas?.Radicado,
			CategoriaId = nota.CategoriaId,
			ConceptoId = nota.ConceptoId,
			ValorCuota = compra.ValorCuota,
			CuotasFacturadas = compra.CuotasFacturadas(hoy),
			Saldo = compra.SaldoPendiente(hoy),
			InteresTotal = compra.InteresTotal,
			Cuotas = compra.Cuotas
		};
	}
}
