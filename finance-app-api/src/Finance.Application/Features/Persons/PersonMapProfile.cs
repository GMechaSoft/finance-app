using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Persons;

/// <summary>AutoMapper map from <see cref="Person"/> to <see cref="PersonDto"/>.</summary>
public class PersonMapProfile : Profile
{
	/// <summary>Registers the person map.</summary>
	public PersonMapProfile()
	{
		CreateMap<Person, PersonDto>();

		// No PersonInput → Person map: CreatePersonCommandHandler builds the person with the owner
		// taken from the session, and updating loads the model and calls Person.Update.
	}
}
