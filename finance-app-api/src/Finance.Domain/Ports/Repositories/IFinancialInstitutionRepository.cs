using Finance.Domain.Models;

namespace Finance.Domain.Ports.Repositories
{
	/// <summary>Read-only persistence port of the catalog of financial entities.</summary>
	/// <remarks>It does not extend <c>IRepository&lt;T&gt;</c>: the catalog only changes through migrations.</remarks>
	public interface IFinancialInstitutionRepository
	{
		/// <summary>Gets the whole catalog, ordered by type and then by name.</summary>
		Task<FinancialInstitution[]> ListAsync(CancellationToken cancellationToken = default);

		/// <summary>Gets an entity by its id; <see langword="null"/> if it is not in the catalog.</summary>
		Task<FinancialInstitution?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	}
}
