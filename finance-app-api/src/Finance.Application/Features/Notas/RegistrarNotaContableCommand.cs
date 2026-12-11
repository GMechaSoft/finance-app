using MediatR;

namespace Finance.Application.Features.Notas;

/// <summary>Registers a note and applies it to the balance of its account. <see cref="DatosNotaContable.Id"/> is ignored.</summary>
public sealed record RegistrarNotaContableCommand : DatosNotaContable, IRequest<NotaContableDto>;
