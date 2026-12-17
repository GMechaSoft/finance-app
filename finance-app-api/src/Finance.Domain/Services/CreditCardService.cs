using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ICreditCardService"/>
	[Service]
	public sealed class CreditCardService : Service, ICreditCardService
	{
		private readonly IAccountRepository _accountRepository;
		private readonly ICreditCardRepository _creditCardRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public CreditCardService(
			IAccountRepository accountRepository,
			ICreditCardRepository creditCardRepository,
			ILoggerService logger)
			: base(logger)
		{
			_accountRepository = accountRepository;
			_creditCardRepository = creditCardRepository;
		}

		/// <inheritdoc />
		public async Task<(Account Account, CreditCard? Card)> GetAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
			=> (await GetAccountAsync(userId, accountId, cancellationToken), await _creditCardRepository.GetByIdAsync(accountId, cancellationToken));

		/// <inheritdoc />
		public async Task<(Account Account, CreditCard Card)> GetRequiredAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
		{
			var (account, card) = await GetAsync(userId, accountId, cancellationToken);
			ValidateType(account);
			return (account, card ?? throw new ConflictException(ValidationMessages.CardWithoutData));
		}

		/// <inheritdoc />
		public async Task<(Account Account, CreditCard Card)> SaveAsync(
			Guid userId, Guid accountId, int? closingDay, int? paymentDueDay, decimal? creditLimit, RateInput? purchaseRate, RateInput? advanceRate, CancellationToken cancellationToken = default)
		{
			Account account = await GetAccountAsync(userId, accountId, cancellationToken);
			ValidateType(account);

			CreditCard? card = await _creditCardRepository.GetByIdAsync(accountId, cancellationToken);
			if (card is null)
			{
				card = await _creditCardRepository.SaveAsync(
					new CreditCard(accountId, closingDay, paymentDueDay, creditLimit, purchaseRate, advanceRate), cancellationToken);
			}
			else
			{
				card.Update(closingDay, paymentDueDay, creditLimit, purchaseRate, advanceRate);
				card = await _creditCardRepository.UpdateAsync(card, cancellationToken);
			}

			await _creditCardRepository.SaveChangesAsync(cancellationToken);
			return (account, card);
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
		{
			await GetAccountAsync(userId, accountId, cancellationToken);
			await _creditCardRepository.DeleteByIdAsync(accountId, cancellationToken);
			await _creditCardRepository.SaveChangesAsync(cancellationToken);
		}

		private static void ValidateType(Account account)
		{
			if (account.Type != AccountType.Credit) throw new ConflictException(ValidationMessages.AccountIsNotCard);
		}

		private async Task<Account> GetAccountAsync(Guid userId, Guid accountId, CancellationToken cancellationToken)
			=> Required(await _accountRepository.GetForUserAsync(userId, accountId, cancellationToken), accountId);
	}
}
