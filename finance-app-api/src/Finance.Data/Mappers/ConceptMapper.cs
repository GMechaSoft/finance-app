using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="Concept"/> and <see cref="ConceptEntity"/>.</summary>
	public sealed class ConceptMapper : IEntityMapper<Concept, ConceptEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly ConceptMapper Instance = new();

		private ConceptMapper()
		{
		}

		/// <inheritdoc />
		public ConceptEntity ToEntity(Concept model) => new()
		{
			Id = model.Id,
			CategoryId = model.CategoryId,
			Name = model.Name,
			IsActive = model.IsActive
		};

		/// <inheritdoc />
		public Concept ToModel(ConceptEntity entity) => new(entity.Id, entity.CategoryId, entity.Name, entity.IsActive);
	}
}
