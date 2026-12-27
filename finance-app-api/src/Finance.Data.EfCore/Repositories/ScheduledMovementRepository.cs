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
	internal sealed class ScheduledMovementRepository : EfRepository<ScheduledMovement, ScheduledMovementEntity, IMainEfContext>, IScheduledMovementRepository
	{
		public ScheduledMovementRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, ScheduledMovementMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<ScheduledMovement?> GetForUserAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync or DeleteByIdAsync finds the entity without another query.
			ScheduledMovementEntity? entity = await Set.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public Task<ScheduledMovement[]> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default)
			=> ListForUserAsync(userId, from: null, to: null, accountId: null, done: null, cancellationToken);

		public Task<ScheduledMovement[]> ListForUserAsync(Guid userId, DateOnly? from, DateOnly? to, Guid? accountId, bool? done, CancellationToken cancellationToken = default)
		{
			IQueryable<ScheduledMovementEntity> query = Set.Where(x => x.UserId == userId);
			if (from is DateOnly first) query = query.Where(x => x.Date >= first);
			if (to is DateOnly last) query = query.Where(x => x.Date <= last);
			if (accountId is Guid account) query = query.Where(x => x.AccountId == account || x.DestinationAccountId == account);
			if (done is bool isDone) query = query.Where(x => (x.NoteId != null) == isDone);
			return ListAsync(query, cancellationToken);
		}

		public async Task<ScheduledMovement?> GetByNoteIdAsync(Guid noteId, CancellationToken cancellationToken = default)
		{
			ScheduledMovementEntity? entity = await Set.SingleOrDefaultAsync(x => x.NoteId == noteId, cancellationToken);
			return entity is null ? null : Mapper.ToModel(entity);
		}

		public async Task<ScheduledMovement[]> GetPendingByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default)
		{
			ScheduledMovementEntity[] entities = await Set
				.Where(x => x.NoteId == null && (x.AccountId == accountId || x.DestinationAccountId == accountId))
				.ToArrayAsync(cancellationToken);
			return entities.Select(Mapper.ToModel).ToArray();
		}

		public Task<bool> AnyByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
			=> Set.AnyAsync(x => x.CategoryId == categoryId, cancellationToken);

		public Task<bool> AnyByConceptIdAsync(Guid conceptId, CancellationToken cancellationToken = default)
			=> Set.AnyAsync(x => x.ConceptId == conceptId, cancellationToken);

		private DbSet<ScheduledMovementEntity> Set => Context.Set<ScheduledMovementEntity>();

		/// <summary>Oldest first: what is due comes first. The id (sequential) breaks ties between plans of the same day.</summary>
		private async Task<ScheduledMovement[]> ListAsync(IQueryable<ScheduledMovementEntity> query, CancellationToken cancellationToken)
		{
			ScheduledMovementEntity[] entities = await query
				.AsNoTracking()
				.OrderBy(x => x.Date).ThenBy(x => x.Id)
				.ToArrayAsync(cancellationToken);
			return entities.Select(Mapper.ToModel).ToArray();
		}
	}
}
