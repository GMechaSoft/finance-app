using MediatR;

namespace Finance.Application.Features.CuentasContables;

/// <summary>
/// Recomputes the balance of an account from its opening balance and its notes. Use it to repair a balance
/// that drifted (for example after two movements were stored at the same time). Safe to repeat.
/// </summary>
public sealed record RecalcularSaldoCuentaContableCommand(Guid Id) : IRequest<CuentaContableDto>;
