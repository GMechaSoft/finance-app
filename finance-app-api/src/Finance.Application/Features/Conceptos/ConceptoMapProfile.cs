using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Conceptos;

/// <summary>AutoMapper map from <see cref="Concepto"/> to <see cref="ConceptoDto"/>.</summary>
public class ConceptoMapProfile : Profile
{
	/// <summary>Registers the map.</summary>
	public ConceptoMapProfile()
	{
		CreateMap<Concepto, ConceptoDto>();
	}
}
