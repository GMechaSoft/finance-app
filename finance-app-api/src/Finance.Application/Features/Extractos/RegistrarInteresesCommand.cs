using MediatR;

namespace Finance.Application.Features.Extractos;

/// <summary>Charges the interest of a closed statement to the balance of the card. It can be repeated.</summary>
public sealed record RegistrarInteresesCommand(Guid CuentaId, DateOnly? Fecha) : IRequest<ExtractoDto>;
