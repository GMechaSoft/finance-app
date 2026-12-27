using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IAccountService"/>
	[Service]
	public sealed class AccountService : Service, IAccountService
	{
		private readonly IAccountRepository _accountRepository;
		private readonly IPersonRepository _personRepository;
		private readonly INoteRepository _noteRepository;
		private readonly IFinancialInstitutionRepository _financialInstitutionRepository;
		private readonly ICreditCardRepository _creditCardRepository;
		private readonly ILoanRepository _loanRepository;
		private readonly IScheduledMovementRepository _scheduledMovementRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public AccountService(
			IAccountRepository accountRepository,
			IPersonRepository personRepository,
			INoteRepository noteRepository,
			IFinancialInstitutionRepository financialInstitutionRepository,
			ICreditCardRepository creditCardRepository,
			ILoanRepository loanRepository,
			IScheduledMovementRepository scheduledMovementRepository,
			ILoggerService logger)
			: base(logger)
		{
			_accountRepository = accountRepository;
			_personRepository = personRepository;
			_noteRepository = noteRepository;
			_financialInstitutionRepository = financialInstitutionRepository;
			_creditCardRepository = creditCardRepository;
			_loanRepository = loanRepository;
			_scheduledMovementRepository = scheduledMovementRepository;
		}

		/// <inheritdoc />
		public async Task<Account> CreateAsync(Guid userId, Account account, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(account);
			await GetPersonForUserAsync(userId, account.PersonId, cancellationToken);
			await ValidateFinancialInstitutionAsync(account.FinancialInstitutionId, cancellationToken);

			Account registered = await _accountRepository.SaveAsync(account, cancellationToken);
			await _accountRepository.SaveChangesAsync(cancellationToken);
			return registered;
		}

		/// <inheritdoc />
		public async Task<Account> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
			=> Required(await _accountRepository.GetForUserAsync(userId, id, cancellationToken), id);

		/// <inheritdoc />
		public async Task<Account[]> ListAsync(Guid userId, Guid? personId = null, CancellationToken cancellationToken = default)
		{
			if (personId is not Guid id) return await _accountRepository.ListForUserAsync(userId, cancellationToken);

			await GetPersonForUserAsync(userId, id, cancellationToken);
			return await _accountRepository.GetByPersonIdAsync(id, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Account> UpdateAsync(Guid userId, Guid id, string? name, AccountType? type, Currency? currency, Guid? financialInstitutionId, DateOnly? cutoffDate, string? remarks, CancellationToken cancellationToken = default)
		{
			Account account = await GetByIdAsync(userId, id, cancellationToken);
			Guid previousEntity = account.FinancialInstitutionId;
			account.Update(name, type, currency, financialInstitutionId, cutoffDate, remarks);
			if (account.FinancialInstitutionId != previousEntity)
				await ValidateFinancialInstitutionAsync(account.FinancialInstitutionId, cancellationToken);
			if (account.Type != AccountType.Credit && await _creditCardRepository.GetByIdAsync(id, cancellationToken) is not null)
				throw new ConflictException(ValidationMessages.AccountHasCardData);
			if (account.Type != AccountType.Debt && await _loanRepository.GetByIdAsync(id, cancellationToken) is not null)
				throw new ConflictException(ValidationMessages.AccountHasLoanData);

			Account updated = await _accountRepository.UpdateAsync(account, cancellationToken);
			await _accountRepository.SaveChangesAsync(cancellationToken);
			return updated;
		}

		/// <inheritdoc />
		public async Task<Account> RecalculateBalanceAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			Account account = await GetByIdAsync(userId, id, cancellationToken);
			decimal previousBalance = account.Balance;
			decimal sum = await _noteRepository.SumMovementsAsync(id, cancellationToken);
			if (!account.RecalculateBalance(sum)) return account;

			Logger.LogWarning($"Balance of account {id} corrected from {previousBalance} to {account.Balance}");
			Account updated = await _accountRepository.UpdateAsync(account, cancellationToken);
			await _accountRepository.SaveChangesAsync(cancellationToken);
			return updated;
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			await GetByIdAsync(userId, id, cancellationToken);
			// The notes are the movements behind the balance: they must be deleted explicitly first (the FK is Restrict too).
			if (await _noteRepository.AnyByAccountIdAsync(id, cancellationToken))
				throw new ConflictException(ValidationMessages.AccountHasNotes);

			// A pending plan does not depend on its account (ADR-0022): it loses it and another one is chosen later.
			// A done plan cannot point here: its account has the note it produced.
			foreach (ScheduledMovement plan in await _scheduledMovementRepository.GetPendingByAccountIdAsync(id, cancellationToken))
			{
				plan.ForgetAccount(id);
				await _scheduledMovementRepository.UpdateAsync(plan, cancellationToken);
			}

			await _creditCardRepository.DeleteByIdAsync(id, cancellationToken);
			await _loanRepository.DeleteByIdAsync(id, cancellationToken);
			await _accountRepository.DeleteByIdAsync(id, cancellationToken);
			await _accountRepository.SaveChangesAsync(cancellationToken);
		}

		private async Task GetPersonForUserAsync(Guid userId, Guid personId, CancellationToken cancellationToken)
			=> Required(await _personRepository.GetForUserAsync(userId, personId, cancellationToken), personId);

		private async Task ValidateFinancialInstitutionAsync(Guid entityId, CancellationToken cancellationToken)
			=> Required(await _financialInstitutionRepository.GetByIdAsync(entityId, cancellationToken), entityId);
	}
}
