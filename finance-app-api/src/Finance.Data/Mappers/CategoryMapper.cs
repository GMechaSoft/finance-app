using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="Category"/> and <see cref="CategoryEntity"/>.</summary>
	public sealed class CategoryMapper : IEntityMapper<Category, CategoryEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly CategoryMapper Instance = new();

		private CategoryMapper()
		{
		}

		/// <inheritdoc />
		public CategoryEntity ToEntity(Category model) => new()
		{
			Id = model.Id,
			UserId = model.UserId,
			Name = model.Name,
			IsActive = model.IsActive
		};

		/// <inheritdoc />
		public Category ToModel(CategoryEntity entity) => new(entity.Id, entity.UserId, entity.Name, entity.IsActive);
	}
}
