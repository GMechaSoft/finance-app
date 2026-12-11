using MediatR;

namespace Finance.Application.Features.CuentasContables;

/// <summary>
/// Updates the editable data of an account. <see cref="DatosCuentaContable.PersonaId"/> and
/// <see cref="DatosCuentaContable.Saldo"/> are ignored: the owner never changes and the balance only moves through notes.
/// </summary>
public sealed record ActualizarCuentaContableCommand : DatosCuentaContable, IRequest<CuentaContableDto>;
