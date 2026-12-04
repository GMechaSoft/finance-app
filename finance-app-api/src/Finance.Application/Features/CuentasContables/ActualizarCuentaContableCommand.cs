using MediatR;

namespace Finance.Application.Features.CuentasContables;

/// <summary>
/// Updates the editable data of an account. <see cref="CuentaContableDto.PersonaId"/> and
/// <see cref="CuentaContableDto.Saldo"/> are ignored: the owner never changes and the balance only moves through notes.
/// </summary>
public sealed record ActualizarCuentaContableCommand : CuentaContableDto, IRequest<CuentaContableDto>;
