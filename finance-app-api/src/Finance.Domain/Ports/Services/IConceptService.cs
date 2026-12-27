using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Concept"/>. Every method works only on those of <c>userId</c>: one of another user is
	/// reported as missing.
	/// </summary>
	public interface IConceptService
	{
		/// <summary>Stores a new concept.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">There is already one with that name, ignoring case.</exception>
		Task<Concept> CreateAsync(Guid userId, Concept concept, CancellationToken cancellationToken = default);

		/// <summary>Gets every concept of the user, or only those of one of its categories, active or not, ordered by name.</summary>
		/// <exception cref="NotFoundException">A category is given and it does not exist or belongs to another user.</exception>
		Task<Concept[]> ListAsync(Guid userId, Guid? categoryId = null, CancellationToken cancellationToken = default);

		/// <summary>Renames a concept. The notes that use it show the new name.</summary>
		/// <exception cref="NotFoundException">The concept does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">There is already another one with that name, ignoring case.</exception>
		Task<Concept> UpdateAsync(Guid userId, Guid id, string? name, CancellationToken cancellationToken = default);

		/// <summary>Activates or deactivates a concept. An inactive one cannot be chosen, but the notes that use it keep it.</summary>
		/// <exception cref="NotFoundException">The concept does not exist or belongs to another user.</exception>
		Task<Concept> ChangeStatusAsync(Guid userId, Guid id, bool activate, CancellationToken cancellationToken = default);

		/// <summary>Deletes a concept without notes.</summary>
		/// <exception cref="NotFoundException">The concept does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">It has notes or scheduled movements: it can only be deactivated.</exception>
		Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
	}
}
