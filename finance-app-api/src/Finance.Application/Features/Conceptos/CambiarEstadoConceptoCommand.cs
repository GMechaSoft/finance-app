using MediatR;

namespace Finance.Application.Features.Conceptos;

/// <summary>Activates or deactivates a concept.</summary>
public sealed record CambiarEstadoConceptoCommand(Guid Id, bool Activar) : IRequest<ConceptoDto>;
