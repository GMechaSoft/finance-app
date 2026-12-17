using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.FinancialInstitutions;

/// <summary>AutoMapper map from <see cref="FinancialInstitution"/> to <see cref="FinancialInstitutionDto"/>.</summary>
public class FinancialInstitutionMapProfile : Profile
{
	/// <summary>Registers the map.</summary>
	public FinancialInstitutionMapProfile()
	{
		CreateMap<FinancialInstitution, FinancialInstitutionDto>();
	}
}
