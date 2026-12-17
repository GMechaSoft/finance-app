using MediatR;

namespace Finance.Application.Features.Concepts;

/// <summary>Gets every concept of the authenticated user, active or not, or only those of <paramref name="CategoryId"/> when it is given. Ordered by name.</summary>
public sealed record ListConceptsQuery(Guid? CategoryId = null) : IRequest<ConceptDto[]>;
