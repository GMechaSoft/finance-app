using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.EntidadesFinancieras;

/// <summary>AutoMapper map from <see cref="EntidadFinanciera"/> to <see cref="EntidadFinancieraDto"/>.</summary>
public class EntidadFinancieraMapProfile : Profile
{
	/// <summary>Registers the map.</summary>
	public EntidadFinancieraMapProfile()
	{
		CreateMap<EntidadFinanciera, EntidadFinancieraDto>();
	}
}
