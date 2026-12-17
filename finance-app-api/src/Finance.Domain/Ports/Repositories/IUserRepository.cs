using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <summary>Persistence port of users.</summary>
	public interface IUserRepository : IRepository<User>
	{
		/// <summary>
		/// Gets the user whose user name or email equals <paramref name="identifier"/>, already normalized
		/// with <see cref="User.NormalizeIdentifier"/>; <see langword="null"/> if there is none.
		/// </summary>
		Task<User?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken = default);
		/// <summary>Activates the user and stores the change.</summary>
		Task EnableAsync(Guid id, CancellationToken cancellationToken = default);
		/// <summary>Deactivates the user and stores the change.</summary>
		Task DisableAsync(Guid id, CancellationToken cancellationToken = default);
		/// <summary>Whether a user with <paramref name="userName"/> exists.</summary>
		Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);
		/// <summary>Whether a user with <paramref name="email"/> exists.</summary>
		Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
	}
}
