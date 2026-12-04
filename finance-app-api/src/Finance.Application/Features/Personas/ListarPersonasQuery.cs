using MediatR;

namespace Finance.Application.Features.Personas;

/// <summary>Gets every person of the authenticated user.</summary>
public sealed record ListarPersonasQuery : IRequest<PersonaDto[]>;
