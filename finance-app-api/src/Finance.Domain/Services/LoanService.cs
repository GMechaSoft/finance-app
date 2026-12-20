using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ILoanService"/>
	[Service]
	public sealed class LoanService : Service, ILoanService
	{
		private readonly IAccountRepository _accountRepository;
		private readonly ILoanRepository _loanRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public LoanService(IAccountRepository accountRepository, ILoanRepository loanRepository, ILoggerService logger)
			: base(logger)
		{
			_accountRepository = accountRepository;
			_loanRepository = loanRepository;
		}

		/// <inheritdoc />
		public async Task<(Account Account, Loan? Loan)> GetAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
			=> (await GetAccountAsync(userId, accountId, cancellationToken), await _loanRepository.GetByIdAsync(accountId, cancellationToken));

		/// <inheritdoc />
		public async Task<(Account Account, Loan Loan)> GetRequiredAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
		{
			var (account, loan) = await GetAsync(userId, accountId, cancellationToken);
			ValidateType(account);
			return (account, loan ?? throw new ConflictException(ValidationMessages.LoanWithoutData));
		}

		/// <inheritdoc />
		public async Task<(Account Account, Loan Loan)> SaveAsync(Guid userId, Guid accountId, LoanInput? conditions, CancellationToken cancellationToken = default)
		{
			Account account = await GetAccountAsync(userId, accountId, cancellationToken);
			ValidateType(account);

			Loan? loan = await _loanRepository.GetByIdAsync(accountId, cancellationToken);
			if (loan is null)
			{
				loan = await _loanRepository.SaveAsync(new Loan(accountId, conditions), cancellationToken);
			}
			else
			{
				loan.Update(conditions);
				loan = await _loanRepository.UpdateAsync(loan, cancellationToken);
			}

			await _loanRepository.SaveChangesAsync(cancellationToken);
			return (account, loan);
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
		{
			await GetAccountAsync(userId, accountId, cancellationToken);
			await _loanRepository.DeleteByIdAsync(accountId, cancellationToken);
			await _loanRepository.SaveChangesAsync(cancellationToken);
		}

		private static void ValidateType(Account account)
		{
			if (account.Type != AccountType.Debt) throw new ConflictException(ValidationMessages.AccountIsNotLoan);
		}

		private async Task<Account> GetAccountAsync(Guid userId, Guid accountId, CancellationToken cancellationToken)
			=> Required(await _accountRepository.GetForUserAsync(userId, accountId, cancellationToken), accountId);
	}
}
