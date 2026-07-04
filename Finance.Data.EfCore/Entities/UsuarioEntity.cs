using Clean.Sdk.Data.EfCore.Entities;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.Entities
{
	public sealed class UsuarioEntity : Usuario, IDomainEntity
	{
		public object Id => base.Id;

		public UsuarioEntity(string nombre, string nombreUsuario, string contrasenia, bool esActivo) : base(nombre, nombreUsuario, contrasenia, esActivo)
		{
		}
	}
}