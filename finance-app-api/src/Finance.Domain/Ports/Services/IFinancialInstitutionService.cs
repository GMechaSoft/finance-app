using Finance.Domain.Models;

namespace Finance.Domain.Ports.Services
{
	/// <summary>Use cases of the catalog of <see cref="FinancialInstitution"/>, shared by every user.</summary>
	public interface IFinancialInstitutionService
	{
		/// <summary>Gets the whole catalog, ordered by type and then by name.</summary>
		Task<FinancialInstitution[]> ListAsync(CancellationToken cancellationToken = default);
	}
}
