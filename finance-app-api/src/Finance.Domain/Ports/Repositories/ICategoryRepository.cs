using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>Lists come ordered by name.</remarks>
	public interface ICategoryRepository : IRepository<Category>, IUserOwnedRepository<Category>
	{
		/// <summary>Tells whether another one of the same user has that name, ignoring case.</summary>
		/// <param name="userId">The user.</param>
		/// <param name="name">The name to look for.</param>
		/// <param name="excludedId">The one being renamed; <see cref="Guid.Empty"/> for a new one.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task<bool> NameExistsAsync(Guid userId, string name, Guid excludedId, CancellationToken cancellationToken = default);
	}
}
