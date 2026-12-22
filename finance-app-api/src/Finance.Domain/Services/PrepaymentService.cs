using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IPrepaymentService"/>
	[Service]
	public sealed class PrepaymentService : Service, IPrepaymentService
	{
		private readonly IAccountService _accountService;
		private readonly ICreditCardService _creditCardService;
		private readonly ILoanService _loanService;
		private readonly INoteService _noteService;

		/// <summary>Creates the service with the ones of accounts, cards, loans and notes, and the logger.</summary>
		public PrepaymentService(IAccountService accountService, ICreditCardService creditCardService, ILoanService loanService, INoteService noteService, ILoggerService logger)
			: base(logger)
		{
			_accountService = accountService;
			_creditCardService = creditCardService;
			_loanService = loanService;
			_noteService = noteService;
		}

		/// <inheritdoc />
		public async Task<PrepaymentOptions> PreviewAsync(Guid userId, Guid accountId, Guid? purchaseId, decimal? amount, DateOnly? date, CancellationToken cancellationToken = default)
		{
			Account account = await _accountService.GetByIdAsync(userId, accountId, cancellationToken);
			if (account.Type is not (AccountType.Credit or AccountType.Debt)) throw new ConflictException(ValidationMessages.AccountNotPrepayable);

			Note[] notes = await _noteService.ListAsync(userId, accountId, cancellationToken);
			Note With(PrepaymentEffect effect) => Note.ForPrepayment(accountId, purchaseId, effect, amount, date, comment: null);
			Note term = With(PrepaymentEffect.ReduceTerm);
			Note instalment = With(PrepaymentEffect.ReduceInstalment);

			if (account.Type == AccountType.Credit)
			{
				var (_, card) = await _creditCardService.GetRequiredAsync(userId, accountId, cancellationToken);
				CardPurchase current = PrepaymentRules.ValidateOnCard(card, term, notes);
				PlanOutlook Outlook(Note prepayment) => new CardPurchase(current.Note, card, notes.Append(prepayment)).OutlookFrom(term.Date);
				return new PrepaymentOptions(current.PrepayableAt(term.Date), current.OutlookFrom(term.Date), Outlook(term), Outlook(instalment));
			}

			var (_, loan) = await _loanService.GetRequiredAsync(userId, accountId, cancellationToken);
			AmortizationSchedule schedule = PrepaymentRules.ValidateOnLoan(loan, term, notes);
			PlanOutlook LoanOutlook(Note prepayment) => new AmortizationSchedule(loan, notes.Append(prepayment)).OutlookFrom(term.Date);
			return new PrepaymentOptions(schedule.PrepayableAt(term.Date), schedule.OutlookFrom(term.Date), LoanOutlook(term), LoanOutlook(instalment));
		}
	}
}
