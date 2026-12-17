using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="Categoria"/> and <see cref="CategoriaEntity"/>.</summary>
	public sealed class CategoriaMapper : IEntityMapper<Categoria, CategoriaEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly CategoriaMapper Instance = new();

		private CategoriaMapper()
		{
		}

		/// <inheritdoc />
		public CategoriaEntity ToEntity(Categoria model) => new()
		{
			Id = model.Id,
			UsuarioId = model.UsuarioId,
			Nombre = model.Nombre,
			EsActiva = model.EsActiva
		};

		/// <inheritdoc />
		public Categoria ToModel(CategoriaEntity entity) => new(entity.Id, entity.UsuarioId, entity.Nombre, entity.EsActiva);
	}
}
