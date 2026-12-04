using MediatR;

namespace Finance.Application.Features.Personas;

/// <summary>Deletes a person that has no accounts.</summary>
public sealed record EliminarPersonaCommand(Guid Id) : IRequest;
