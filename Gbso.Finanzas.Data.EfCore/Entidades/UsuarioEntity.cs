using Clean.Sdk.Data.EfCore.Entities;
using Gbso.Finanzas.Domain.Modelo;

namespace Gbso.Finanzas.Data.EfCore.Entidades
{
	public sealed class UsuarioEntity : Usuario, IDomainEntity
	{
		public object Id => base.Id;

		public UsuarioEntity(string nombre, string nombreUsuario, string contrasenia, bool esActivo) : base(nombre, nombreUsuario, contrasenia, esActivo)
		{
		}
	}
}