using Clean.Sdk.Application.Mapper;
using Finance.Application.Dtos;
using Finance.Application.Handlers.Usuarios;
using Finance.Domain.Models;

namespace Finance.Application.Mapper
{
	[MapperProfile]
	public class UsuarioMProfile : AutoMapper.Profile
	{
		public UsuarioMProfile()
		{
			CreateMap<UsuarioDto, Usuario>()
				.ForMember(x => x.Nombre, m => m.MapFrom(y => y.Name))
				.ForMember(x => x.NombreUsuario, m => m.MapFrom(y => y.UserName))
				.ForMember(x => x.Email, m => m.MapFrom(y => y.Email))
				.ForMember(x => x.Contrasenia, m => m.MapFrom(y => y.Contrasenia))
				.ForMember(x => x.EsActivo, m => m.Ignore())
				.ReverseMap()
				.ForMember(x => x.Contrasenia, m => m.Ignore());

			CreateMap<RegistrarUsuarioRequest, Usuario>()
				.ForMember(x => x.Nombre, m => m.MapFrom(y => y.Name))
				.ForMember(x => x.NombreUsuario, m => m.MapFrom(y => y.UserName))
				.ForMember(x => x.Email, m => m.MapFrom(y => y.Email))
				.ForMember(x => x.Contrasenia, m => m.MapFrom(y => y.Contrasenia))
				.ForMember(x => x.EsActivo, m => m.Ignore());
		}
	}
}
