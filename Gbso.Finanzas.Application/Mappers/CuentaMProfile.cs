using AutoMapper;
using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Entity;

namespace Gbso.Finanzas.Application.Mapper
{
	public class CuentaMProfile : Profile
	{
		public CuentaMProfile()
		{
			CreateMap<CuentaDto, Cuenta>()
				.ConstructUsing(x => new Cuenta(x.Tipo, x.PersonaId))
				.ReverseMap()
				.ForMember(x => x.Id, m => m.MapFrom(y => y.Id))
				.ForMember(x => x.Tipo, m => m.MapFrom(y => y.Tipo))
				.ForMember(x => x.PersonaId, m => m.MapFrom(y => y.PersonaId));
		}
	}
}
