using MediatR;

namespace Finance.Application.Features.Personas;

/// <summary>Gets a person by its id.</summary>
public sealed record ObtenerPersonaQuery(Guid Id) : IRequest<PersonaDto>;
