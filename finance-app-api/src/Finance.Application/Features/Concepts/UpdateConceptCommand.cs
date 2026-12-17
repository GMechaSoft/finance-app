using MediatR;

namespace Finance.Application.Features.Concepts;

/// <summary>Renames a concept.</summary>
public sealed record UpdateConceptCommand : ConceptInput, IRequest<ConceptDto>;
