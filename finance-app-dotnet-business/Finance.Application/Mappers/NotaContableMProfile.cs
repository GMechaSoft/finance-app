using AutoMapper;
using Clean.Sdk.Application.Mapper;
using Finance.Application.Dtos;
using Finance.Domain.Models;

namespace Finance.Application.Mapper
{
	[MapperProfile]
	public class NotaContableMProfile : Profile
	{
		protected NotaContableMProfile()
		{
			CreateMap<NotaContable, NotaDto>()
				.ForMember(x => x.Id, m => m.MapFrom(y => y.Id))
				.ForMember(x => x.Valor, m => m.MapFrom(y => y.Valor))
				.ForMember(x => x.Tipo, m => m.MapFrom(y => y.Tipo))
				.ForMember(x => x.Comentario, m => m.MapFrom(y => y.Comentario))
				.ForMember(x => x.CuentaId, m => m.MapFrom(y => y.CuentaId))
				.ReverseMap()
				.ConstructUsing(x => new NotaContable(x.Valor, x.Tipo, x.Comentario, x.CuentaId));
		}
	}
}
