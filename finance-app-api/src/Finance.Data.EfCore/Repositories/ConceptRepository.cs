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
	internal sealed class ConceptRepository : EfRepository<Concept, ConceptEntity, IMainEfContext>, IConceptRepository
	{
		public ConceptRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, ConceptMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<Concept?> GetForUserAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			ConceptEntity? entity = await ForUser(userId).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public Task<Concept[]> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default)
			=> ListAsync(ForUser(userId), cancellationToken);

		public Task<Concept[]> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
			=> ListAsync(Context.Set<ConceptEntity>().Where(x => x.CategoryId == categoryId), cancellationToken);

		public Task<bool> NameExistsAsync(Guid categoryId, string name, Guid excludedId, CancellationToken cancellationToken = default)
		{
			string wanted = name.ToLower();
			return Context.Set<ConceptEntity>()
				.AnyAsync(x => x.CategoryId == categoryId && x.Id != excludedId && x.Name.ToLower() == wanted, cancellationToken);
		}

		private IQueryable<ConceptEntity> ForUser(Guid userId)
			=> Context.Set<ConceptEntity>().Where(x => Context.Set<CategoryEntity>().Any(c => c.Id == x.CategoryId && c.UserId == userId));

		private async Task<Concept[]> ListAsync(IQueryable<ConceptEntity> query, CancellationToken cancellationToken)
		{
			ConceptEntity[] entities = await query.AsNoTracking().OrderBy(x => x.Name).ToArrayAsync(cancellationToken);
			return entities.Select(Mapper.ToModel).ToArray();
		}
	}
}
