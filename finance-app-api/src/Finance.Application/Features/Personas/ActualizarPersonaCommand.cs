using MediatR;

namespace Finance.Application.Features.Personas;

/// <summary>Updates the names of a person.</summary>
public sealed record ActualizarPersonaCommand : DatosPersona, IRequest<PersonaDto>;
