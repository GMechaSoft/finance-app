using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Personas;

/// <summary>AutoMapper map from <see cref="Persona"/> to <see cref="PersonaDto"/>.</summary>
public class PersonaMapProfile : Profile
{
	/// <summary>Registers the person map.</summary>
	public PersonaMapProfile()
	{
		CreateMap<Persona, PersonaDto>();

		// No DatosPersona → Persona map: RegistrarPersonaCommandHandler builds the person with the owner
		// taken from the session, and updating loads the model and calls Persona.Actualizar.
	}
}
