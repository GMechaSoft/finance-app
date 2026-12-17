using MediatR;

namespace Finance.Application.Features.Compras;

/// <summary>Registers a purchase or a cash advance on a credit card.</summary>
public sealed record RegistrarCompraCommand : DatosCompra, IRequest<CompraDto>
{
	/// <summary>Account of the card (required).</summary>
	public Guid? CuentaId { get; init; }
}
