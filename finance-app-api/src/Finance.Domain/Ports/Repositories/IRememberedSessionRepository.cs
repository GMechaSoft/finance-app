using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <summary>Stored sessions.</summary>
	public interface IRememberedSessionRepository : IRepository<RememberedSession>
	{
		/// <summary>
		/// Stores a renewed session and commits, unless another request renewed or ended it in the meantime.
		/// </summary>
		/// <returns>Whether it was stored.</returns>
		Task<bool> TryRenewAsync(RememberedSession session, CancellationToken cancellationToken = default);

		/// <summary>Marks for deletion the sessions of a user that have ended.</summary>
		Task DeleteExpiredAsync(Guid userId, DateTime now, CancellationToken cancellationToken = default);
	}
}
