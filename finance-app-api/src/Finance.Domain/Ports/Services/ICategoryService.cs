using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Category"/>. Every method works only on those of <c>userId</c>: one of another user is
	/// reported as missing.
	/// </summary>
	public interface ICategoryService
	{
		/// <summary>Stores a new category.</summary>
		/// <exception cref="ConflictException">There is already one with that name, ignoring case.</exception>
		Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default);

		/// <summary>Gets every category of the user, active or not, ordered by name.</summary>
		Task<Category[]> ListAsync(Guid userId, CancellationToken cancellationToken = default);

		/// <summary>Renames a category. The notes that use it show the new name.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">There is already another one with that name, ignoring case.</exception>
		Task<Category> UpdateAsync(Guid userId, Guid id, string? name, CancellationToken cancellationToken = default);

		/// <summary>Activates or deactivates a category. An inactive one cannot be chosen, but the notes that use it keep it.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		Task<Category> ChangeStatusAsync(Guid userId, Guid id, bool activate, CancellationToken cancellationToken = default);

		/// <summary>Deletes a category without notes, together with its concepts.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">It has notes or scheduled movements: it can only be deactivated.</exception>
		Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
	}
}
