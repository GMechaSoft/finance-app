using MediatR;

namespace Finance.Application.Features.Personas;

/// <summary>Registers a person for the authenticated user. <see cref="DatosPersona.Id"/> is ignored.</summary>
public sealed record RegistrarPersonaCommand : DatosPersona, IRequest<PersonaDto>;
