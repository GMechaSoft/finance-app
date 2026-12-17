using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="EntidadFinanciera"/> and <see cref="EntidadFinancieraEntity"/>.</summary>
	public sealed class EntidadFinancieraMapper : IEntityMapper<EntidadFinanciera, EntidadFinancieraEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly EntidadFinancieraMapper Instance = new();

		private EntidadFinancieraMapper()
		{
		}

		/// <inheritdoc />
		public EntidadFinancieraEntity ToEntity(EntidadFinanciera model) => new()
		{
			Id = model.Id,
			Nombre = model.Nombre,
			Tipo = model.Tipo
		};

		/// <inheritdoc />
		public EntidadFinanciera ToModel(EntidadFinancieraEntity entity) => new(entity.Id, entity.Nombre, entity.Tipo);
	}
}
