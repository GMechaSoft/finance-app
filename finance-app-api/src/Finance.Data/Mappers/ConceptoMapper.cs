using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="Concepto"/> and <see cref="ConceptoEntity"/>.</summary>
	public sealed class ConceptoMapper : IEntityMapper<Concepto, ConceptoEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly ConceptoMapper Instance = new();

		private ConceptoMapper()
		{
		}

		/// <inheritdoc />
		public ConceptoEntity ToEntity(Concepto model) => new()
		{
			Id = model.Id,
			CategoriaId = model.CategoriaId,
			Nombre = model.Nombre,
			EsActivo = model.EsActivo
		};

		/// <inheritdoc />
		public Concepto ToModel(ConceptoEntity entity) => new(entity.Id, entity.CategoriaId, entity.Nombre, entity.EsActivo);
	}
}
