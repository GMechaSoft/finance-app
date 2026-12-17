using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>An account belongs to the user that owns its person.</remarks>
	public interface IAccountRepository : IRepository<Account>, IUserOwnedRepository<Account>
	{
		/// <summary>Gets the accounts of a person.</summary>
		Task<Account[]> GetByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether the person has at least one account.</summary>
		Task<bool> AnyByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);
	}
}
