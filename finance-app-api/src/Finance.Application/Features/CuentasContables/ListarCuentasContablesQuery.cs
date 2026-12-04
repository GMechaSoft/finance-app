using MediatR;

namespace Finance.Application.Features.CuentasContables;

/// <summary>Gets every account of the authenticated user, or only those of <paramref name="PersonaId"/> when it is given.</summary>
public sealed record ListarCuentasContablesQuery(Guid? PersonaId = null) : IRequest<CuentaContableDto[]>;
