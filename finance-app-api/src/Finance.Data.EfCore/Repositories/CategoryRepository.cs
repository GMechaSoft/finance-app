using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Ports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class CategoryRepository : EfRepository<Category, CategoryEntity, IMainEfContext>, ICategoryRepository
	{
		public CategoryRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, CategoryMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<Category?> GetForUserAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			CategoryEntity? entity = await ForUser(userId).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public Task<Category[]> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default)
			=> ListAsync(ForUser(userId), cancellationToken);

		public Task<bool> NameExistsAsync(Guid userId, string name, Guid excludedId, CancellationToken cancellationToken = default)
		{
			string wanted = name.ToLower();
			return Context.Set<CategoryEntity>()
				.AnyAsync(x => x.UserId == userId && x.Id != excludedId && x.Name.ToLower() == wanted, cancellationToken);
		}

		private IQueryable<CategoryEntity> ForUser(Guid userId)
			=> Context.Set<CategoryEntity>().Where(x => x.UserId == userId);

		private async Task<Category[]> ListAsync(IQueryable<CategoryEntity> query, CancellationToken cancellationToken)
		{
			CategoryEntity[] entities = await query.AsNoTracking().OrderBy(x => x.Name).ToArrayAsync(cancellationToken);
			return entities.Select(Mapper.ToModel).ToArray();
		}
	}
}
