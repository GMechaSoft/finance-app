using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Attributes;
using Finance.Domain.Sdk.Ports;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	[Repository]
	internal sealed class RememberedSessionRepository : EfRepository<RememberedSession, RememberedSessionEntity, IMainEfContext>, IRememberedSessionRepository
	{
		public RememberedSessionRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, RememberedSessionMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<bool> TryRenewAsync(RememberedSession session, CancellationToken cancellationToken = default)
		{
			try
			{
				await UpdateAsync(session, cancellationToken);
				await SaveChangesAsync(cancellationToken);
				return true;
			}
			catch (DbUpdateConcurrencyException exception)
			{
				foreach (var entry in exception.Entries) entry.State = EntityState.Detached;
				return false;
			}
		}

		public async Task DeleteExpiredAsync(Guid userId, DateTime now, CancellationToken cancellationToken = default)
		{
			DbSet<RememberedSessionEntity> set = Context.Set<RememberedSessionEntity>();
			set.RemoveRange(await set.Where(x => x.UserId == userId && x.ExpiresAt <= now).ToArrayAsync(cancellationToken));
		}

		public override async Task<bool> DeleteByIdAsync(object id, CancellationToken cancellationToken = default)
		{
			// Ending a session must win over a renewal that is being stored at the same time: read the row again.
			RememberedSessionEntity? entity = await FindEntityAsync(id, cancellationToken);
			if (entity is null) return false;
			await Context.Entry(entity).ReloadAsync(cancellationToken);
			return await base.DeleteByIdAsync(id, cancellationToken);
		}
	}
}
