using MediatR;

namespace Finance.Application.Features.Conceptos;

/// <summary>Gets every concept of the authenticated user, active or not, or only those of <paramref name="CategoriaId"/> when it is given. Ordered by name.</summary>
public sealed record ListarConceptosQuery(Guid? CategoriaId = null) : IRequest<ConceptoDto[]>;
