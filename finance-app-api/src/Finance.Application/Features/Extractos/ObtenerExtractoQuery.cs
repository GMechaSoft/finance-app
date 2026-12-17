using MediatR;

namespace Finance.Application.Features.Extractos;

/// <summary>Gets the statement of a card that bills a date; without it, the last one closed.</summary>
public sealed record ObtenerExtractoQuery(Guid CuentaId, DateOnly? Fecha) : IRequest<ExtractoDto>;
