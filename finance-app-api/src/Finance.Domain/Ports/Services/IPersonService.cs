using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Person"/>. Every method works only on the persons of <c>userId</c>:
	/// a person of another user is reported as missing.
	/// </summary>
	public interface IPersonService
	{
		/// <summary>Stores a new person for its <see cref="Person.UserId"/>.</summary>
		/// <returns>The stored person, with its id.</returns>
		Task<Person> CreateAsync(Person person, CancellationToken cancellationToken = default);

		/// <summary>Gets a person of the user.</summary>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user.</exception>
		Task<Person> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Gets every person of the user.</summary>
		Task<Person[]> ListAsync(Guid userId, CancellationToken cancellationToken = default);

		/// <summary>Updates the names of a person of the user (see <see cref="Person.Update"/>).</summary>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user.</exception>
		Task<Person> UpdateAsync(Guid userId, Guid id, string? name, string? middleName, string? firstSurname, string? secondSurname, CancellationToken cancellationToken = default);

		/// <summary>Deletes a person of the user that has no accounts.</summary>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The person still has accounts.</exception>
		Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
	}
}
