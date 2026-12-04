using Finance.Domain.Models;

namespace Finance.Application.Features.Usuarios
{
	public class UsuarioMapProfile : AutoMapper.Profile
	{
		public UsuarioMapProfile()
		{
			// Only the profile goes out to the client: PerfilUsuarioDto has no password field.
			CreateMap<Usuario, PerfilUsuarioDto>()
				.ForMember(x => x.Name, m => m.MapFrom(y => y.Nombre))
				.ForMember(x => x.UserName, m => m.MapFrom(y => y.NombreUsuario));

			// No RegistrarUsuarioCommand → Usuario map: the handler builds the model
			// because it has to hash the password with IHasherProvider first.
		}
	}
}
