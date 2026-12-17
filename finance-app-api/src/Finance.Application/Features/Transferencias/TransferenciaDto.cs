using Finance.Application.Features.Notas;

namespace Finance.Application.Features.Transferencias;

/// <summary>The two notes that a transfer creates.</summary>
public sealed record TransferenciaDto
{
	/// <summary>Debit note in the origin account.</summary>
	public required NotaContableDto Origen { get; init; }
	/// <summary>Credit note in the destination account.</summary>
	public required NotaContableDto Destino { get; init; }
}
