using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Loan"/>. Every method works only on the accounts of <c>userId</c>: one of another user
	/// is reported as missing.
	/// </summary>
	public interface ILoanService
	{
		/// <summary>Gets the conditions of a loan, with the account that holds its balance.</summary>
		/// <returns>The loan is <see langword="null"/> when its conditions have not been stored: they are optional.</returns>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task<(Account Account, Loan? Loan)> GetAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default);

		/// <summary>Gets the conditions of a loan when they are needed to go on.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a loan, or its conditions are missing.</exception>
		Task<(Account Account, Loan Loan)> GetRequiredAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default);

		/// <summary>Stores the conditions of a loan, or replaces them.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The account is not a loan.</exception>
		/// <exception cref="ValidationSetException">The conditions are invalid.</exception>
		Task<(Account Account, Loan Loan)> SaveAsync(Guid userId, Guid accountId, LoanInput? conditions, CancellationToken cancellationToken = default);

		/// <summary>Deletes the conditions of a loan, if there are any. The account stays.</summary>
		/// <exception cref="NotFoundException">The account does not exist or belongs to another user.</exception>
		Task DeleteAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default);
	}
}
