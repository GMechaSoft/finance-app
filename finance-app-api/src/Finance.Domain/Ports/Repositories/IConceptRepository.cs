using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>A concept belongs to the user that owns its category. Lists come ordered by name.</remarks>
	public interface IConceptRepository : IRepository<Concept>, IUserOwnedRepository<Concept>
	{
		/// <summary>Gets the concepts of a category.</summary>
		Task<Concept[]> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether another one of the same category has that name, ignoring case.</summary>
		/// <param name="categoryId">The category.</param>
		/// <param name="name">The name to look for.</param>
		/// <param name="excludedId">The one being renamed; <see cref="Guid.Empty"/> for a new one.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task<bool> NameExistsAsync(Guid categoryId, string name, Guid excludedId, CancellationToken cancellationToken = default);
	}
}
