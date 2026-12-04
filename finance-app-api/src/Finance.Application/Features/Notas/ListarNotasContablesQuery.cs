using MediatR;

namespace Finance.Application.Features.Notas;

/// <summary>Gets every note of the authenticated user, or only those of <paramref name="CuentaId"/> when it is given. Newest first.</summary>
public sealed record ListarNotasContablesQuery(Guid? CuentaId = null) : IRequest<NotaContableDto[]>;
