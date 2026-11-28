using Finance.Domain.Models;

namespace Finance.Application.Features.Usuarios
{
	public class UsuarioMapProfile : AutoMapper.Profile
	{
		public UsuarioMapProfile()
		{
			CreateMap<UsuarioDto, Usuario>()
				.ForMember(x => x.Nombre, m => m.MapFrom(y => y.Name))
				.ForMember(x => x.NombreUsuario, m => m.MapFrom(y => y.UserName))
				.ForMember(x => x.Email, m => m.MapFrom(y => y.Email))
				.ForMember(x => x.Contrasenia, m => m.MapFrom(y => y.Contrasenia))
				.ForMember(x => x.EsActivo, m => m.Ignore())
				.ReverseMap()
				.ForMember(x => x.Contrasenia, m => m.Ignore());

			CreateMap<RegistrarUsuarioCommand, Usuario>()
				.ForMember(x => x.Nombre, m => m.MapFrom(y => y.Name))
				.ForMember(x => x.NombreUsuario, m => m.MapFrom(y => y.UserName))
				.ForMember(x => x.Email, m => m.MapFrom(y => y.Email))
				.ForMember(x => x.Contrasenia, m => m.MapFrom(y => y.Contrasenia))
				.ForMember(x => x.EsActivo, m => m.Ignore());
		}
	}
}
