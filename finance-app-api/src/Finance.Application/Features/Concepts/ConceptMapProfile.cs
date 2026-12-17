using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Concepts;

/// <summary>AutoMapper map from <see cref="Concept"/> to <see cref="ConceptDto"/>.</summary>
public class ConceptMapProfile : Profile
{
	/// <summary>Registers the map.</summary>
	public ConceptMapProfile()
	{
		CreateMap<Concept, ConceptDto>();
	}
}
