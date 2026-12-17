using MediatR;

namespace Finance.Application.Features.Transferencias;

/// <summary>
/// Moves money between two accounts of the authenticated user. Any field may be missing: the validators and the domain report it.
/// </summary>
public sealed record TransferirCommand : IRequest<TransferenciaDto>
{
	/// <summary>Account the money leaves (required).</summary>
	public Guid? CuentaOrigenId { get; init; }
	/// <summary>Account the money enters (required).</summary>
	public Guid? CuentaDestinoId { get; init; }
	/// <summary>Amount, always positive (required).</summary>
	public decimal? Valor { get; init; }
	/// <summary>Date of both notes (required).</summary>
	public DateOnly? Fecha { get; init; }
	/// <summary>Comment of both notes (optional).</summary>
	public string? Comentario { get; init; }
}
