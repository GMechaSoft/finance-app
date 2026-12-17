using Finance.Data.EfCore.Sdk;
using Finance.Data.Entities;
using Finance.Data.Mappers;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Resources;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Repositories
{
	/// <summary>EF Core repository of users.</summary>
	[Repository]
	public sealed class UserRepository : EfRepository<User, UserEntity, IMainEfContext>, IUserRepository
	{
		/// <summary>Creates the repository over the main context.</summary>
		public UserRepository(IMainEfContext context, Lazy<IDateTimeProvider> dateTimeProvider)
			: base(context, UserMapper.Instance, dateTimeProvider)
		{
		}

		/// <inheritdoc />
		public Task DisableAsync(Guid id, CancellationToken cancellationToken = default)
			=> ChangeStatusAsync(id, asset: false, cancellationToken);

		/// <inheritdoc />
		public Task EnableAsync(Guid id, CancellationToken cancellationToken = default)
			=> ChangeStatusAsync(id, asset: true, cancellationToken);

		private async Task ChangeStatusAsync(Guid id, bool asset, CancellationToken cancellationToken)
		{
			if (id == Guid.Empty) throw new ArgumentNullException(nameof(id), "The id cannot be empty");
			User user = await GetByIdAsync(id, cancellationToken)
				?? throw new NotFoundException(Messages.NotFoundException, nameof(User));
			if (asset) user.Activate();
			else user.Deactivate();
			await UpdateAsync(user, cancellationToken);
			await SaveChangesAsync(cancellationToken);
		}

		/// <inheritdoc />
		public Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default)
			=> Context.Set<UserEntity>().AnyAsync(x => x.UserName == userName, cancellationToken);

		/// <inheritdoc />
		public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
			=> Context.Set<UserEntity>().AnyAsync(x => x.Email == email, cancellationToken);

		/// <inheritdoc />
		public async Task<User?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
		{
			// A user name never contains '@' (User validates it), so the identifier says which column to read.
			IQueryable<UserEntity> users = Context.Set<UserEntity>().AsNoTracking();
			users = User.EsEmail(identifier)
				? users.Where(x => x.Email == identifier)
				: users.Where(x => x.UserName == identifier);
			UserEntity? user = await users.SingleOrDefaultAsync(cancellationToken);
			return user is null ? null : Mapper.ToModel(user);
		}
	}
}
