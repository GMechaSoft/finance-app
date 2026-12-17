using MediatR;

namespace Finance.Application.Features.Conceptos;

/// <summary>Deletes a concept without notes.</summary>
public sealed record EliminarConceptoCommand(Guid Id) : IRequest;
