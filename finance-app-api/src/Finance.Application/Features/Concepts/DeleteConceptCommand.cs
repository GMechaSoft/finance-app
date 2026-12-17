using MediatR;

namespace Finance.Application.Features.Concepts;

/// <summary>Deletes a concept without notes.</summary>
public sealed record DeleteConceptCommand(Guid Id) : IRequest;
