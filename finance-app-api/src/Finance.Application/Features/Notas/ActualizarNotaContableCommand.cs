using MediatR;

namespace Finance.Application.Features.Notas;

/// <summary>
/// Corrects a note and its effect on the balance. <see cref="DatosNotaContable.CuentaId"/> is ignored: a note never moves to another account.
/// </summary>
public sealed record ActualizarNotaContableCommand : DatosNotaContable, IRequest<NotaContableDto>;
