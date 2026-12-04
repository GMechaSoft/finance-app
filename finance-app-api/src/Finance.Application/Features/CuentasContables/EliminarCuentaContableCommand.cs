using MediatR;

namespace Finance.Application.Features.CuentasContables;

/// <summary>Deletes an account that has no notes.</summary>
public sealed record EliminarCuentaContableCommand(Guid Id) : IRequest;
