using MediatR;

namespace Finance.Application.Features.Personas;

/// <summary>Registers a person. <see cref="PersonaDto.Id"/> is ignored.</summary>
public sealed record RegistrarPersonaCommand : PersonaDto, IRequest<PersonaDto>;
