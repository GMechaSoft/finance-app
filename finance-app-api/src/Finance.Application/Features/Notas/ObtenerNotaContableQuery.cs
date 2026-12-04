using MediatR;

namespace Finance.Application.Features.Notas;

/// <summary>Gets a note by its id.</summary>
public sealed record ObtenerNotaContableQuery(Guid Id) : IRequest<NotaContableDto>;
