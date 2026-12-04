using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Personas;

public class PersonaMapProfile : Profile
{
	public PersonaMapProfile()
	{
		CreateMap<Persona, PersonaDto>();

		// No PersonaDto → Persona map: RegistrarPersonaCommandHandler builds the person with the owner
		// taken from the session, and updating loads the model and calls Persona.Actualizar.
	}
}
