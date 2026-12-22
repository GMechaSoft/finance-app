using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Account"/>. Every method works only on the accounts of <c>userId</c>
	/// (those of its persons): an account or person of another user is reported as missing.
	/// </summary>
	public interface IAccountService
	{
		/// <summary>Stores a new account for a person of the user.</summary>
		/// <returns>The stored account, with its id.</returns>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user, or the financial entity is not in the catalog.</exception>
		Task<Account> CreateAsync(Guid userId, Account account, CancellationToken cancellationToken = default);

		/// <summary>Gets an account of the user.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task<Account> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Gets every account of the user, or only those of one of its persons.</summary>
		/// <exception cref="NotFoundException">A person is given and it does not exist or belongs to another user.</exception>
		Task<Account[]> ListAsync(Guid userId, Guid? personId = null, CancellationToken cancellationToken = default);

		/// <summary>Updates the editable data of an account of the user (see <see cref="Account.Update"/>).</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user, or the new financial entity is not in the catalog.</exception>
		/// <exception cref="ValidationSetException">The data is invalid, or the new type does not allow the current balance.</exception>
		/// <exception cref="ConflictException">The account has card data and the new type is not <see cref="AccountType.Credit"/>.</exception>
		Task<Account> UpdateAsync(Guid userId, Guid id, string? name, AccountType? type, Currency? currency, Guid? financialInstitutionId, DateOnly? cutoffDate, string? remarks, CancellationToken cancellationToken = default);

		/// <summary>
		/// Recomputes the balance of an account of the user from its opening balance and its stored notes
		/// (see <see cref="Account.RecalculateBalance"/>), and stores it.
		/// </summary>
		/// <returns>The account with the recomputed balance.</returns>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task<Account> RecalculateBalanceAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deletes an account of the user that has no notes, with its card data. Pending scheduled movements that use it
		/// lose it and stay (ADR-0022).
		/// </summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account still has notes.</exception>
		Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
	}
}
