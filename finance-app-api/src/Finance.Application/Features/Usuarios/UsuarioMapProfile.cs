using Finance.Domain.Models;

namespace Finance.Application.Features.Usuarios
{
	public class UsuarioMapProfile : AutoMapper.Profile
	{
		public UsuarioMapProfile()
		{
			// La contraseña nunca sale hacia el cliente.
			CreateMap<Usuario, UsuarioDto>()
				.ForMember(x => x.Name, m => m.MapFrom(y => y.Nombre))
				.ForMember(x => x.UserName, m => m.MapFrom(y => y.NombreUsuario))
				.ForMember(x => x.Contrasenia, m => m.Ignore());

			// No hay mapeo RegistrarUsuarioCommand → Usuario: el handler construye el modelo
			// porque antes tiene que hashear la contraseña con IHasherProvider.
		}
	}
}
