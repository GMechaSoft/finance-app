using MediatR;

namespace Finance.Application.Features.Compras;

/// <summary>Lists the purchases of a card, newest first.</summary>
public sealed record ListarComprasQuery(Guid CuentaId) : IRequest<CompraDto[]>;
