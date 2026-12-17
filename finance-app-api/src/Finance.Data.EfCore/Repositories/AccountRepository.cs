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
	internal sealed class AccountRepository : EfRepository<Account, AccountEntity, IMainEfContext>, IAccountRepository
	{
		public AccountRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, AccountMapper.Instance, dateTimeProvider)
		{
		}

		public async Task<Account[]> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
		{
			AccountEntity[] accounts = await Context.Set<AccountEntity>()
				.AsNoTracking()
				.Where(account => account.PersonId == personId)
				.OrderBy(account => account.Name)
				.ToArrayAsync(cancellationToken);
			return accounts.Select(Mapper.ToModel).ToArray();
		}

		public Task<bool> AnyByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
			=> Context.Set<AccountEntity>().AnyAsync(account => account.PersonId == personId, cancellationToken);

		public async Task<Account?> GetForUserAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			// Tracked, like GetByIdAsync: a later UpdateAsync finds the entity without another query.
			AccountEntity? account = await ForUser(Context.Set<AccountEntity>(), userId)
				.SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
			return account is null ? null : Mapper.ToModel(account);
		}

		public async Task<Account[]> ListForUserAsync(Guid userId, CancellationToken cancellationToken = default)
		{
			AccountEntity[] accounts = await ForUser(Context.Set<AccountEntity>().AsNoTracking(), userId)
				.OrderBy(account => account.Name)
				.ToArrayAsync(cancellationToken);
			return accounts.Select(Mapper.ToModel).ToArray();
		}

		/// <summary>Accounts whose person belongs to the user.</summary>
		private IQueryable<AccountEntity> ForUser(IQueryable<AccountEntity> accounts, Guid userId)
			=> accounts.Where(account => Context.Set<PersonEntity>().Any(p => p.Id == account.PersonId && p.UserId == userId));
	}
}
