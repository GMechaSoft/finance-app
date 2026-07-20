using Clean.Sdk.Data.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	public sealed class UsuarioEntity : Usuario, IDomainEntity
	{
		public UsuarioEntity(string nombre, string nombreUsuario, string email, string contrasenia, bool esActivo)
			: base(nombre, nombreUsuario, email, contrasenia, esActivo)
		{
		}
	}
}