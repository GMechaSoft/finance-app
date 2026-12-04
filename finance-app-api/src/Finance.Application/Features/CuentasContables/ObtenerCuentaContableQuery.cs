using MediatR;

namespace Finance.Application.Features.CuentasContables;

/// <summary>Gets an account by its id.</summary>
public sealed record ObtenerCuentaContableQuery(Guid Id) : IRequest<CuentaContableDto>;
