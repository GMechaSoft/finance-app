using MediatR;

namespace Finance.Application.Features.Concepts;

/// <summary>Activates or deactivates a concept.</summary>
public sealed record ChangeConceptStatusCommand(Guid Id, bool Activate) : IRequest<ConceptDto>;
