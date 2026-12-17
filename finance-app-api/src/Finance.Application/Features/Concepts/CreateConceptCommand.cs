using MediatR;

namespace Finance.Application.Features.Concepts;

/// <summary>Creates a concept in a category of the authenticated user.</summary>
public sealed record CreateConceptCommand : ConceptInput, IRequest<ConceptDto>;
