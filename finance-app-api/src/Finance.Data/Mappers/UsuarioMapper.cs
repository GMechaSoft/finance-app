using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Convierte entre <see cref="Usuario"/> y <see cref="UsuarioEntity"/>.
	/// </summary>
	public sealed class UsuarioMapper : IEntityMapper<Usuario, UsuarioEntity>
	{
		/// <summary>Instancia compartida: el mapper no tiene estado.</summary>
		public static readonly UsuarioMapper Instance = new();

		private UsuarioMapper()
		{
		}

		/// <inheritdoc />
		public UsuarioEntity ToEntity(Usuario model) => new()
		{
			Id = model.Id,
			Nombre = model.Nombre,
			NombreUsuario = model.NombreUsuario,
			Email = model.Email,
			Contrasenia = model.Contrasenia,
			EsActivo = model.EsActivo
		};

		/// <inheritdoc />
		public Usuario ToModel(UsuarioEntity entity)
			=> new(entity.Id, entity.Nombre, entity.NombreUsuario, entity.Email, entity.Contrasenia, entity.EsActivo);
	}
}
