using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="INoteService"/>
	/// <remarks>
	/// The repositories share the same unit of work, so a single <c>SaveChangesAsync</c> stores the note
	/// and the new balance of its account together, and both sides of a transfer.
	/// </remarks>
	[Service]
	public sealed class NoteService : Service, INoteService
	{
		private readonly INoteRepository _noteRepository;
		private readonly IAccountRepository _accountRepository;
		private readonly IScheduledMovementRepository _scheduledMovementRepository;
		private readonly ICreditCardRepository _creditCardRepository;
		private readonly ILoanRepository _loanRepository;
		private readonly ClassificationRules _classification;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public NoteService(
			INoteRepository noteRepository,
			IAccountRepository accountRepository,
			ICategoryRepository categoryRepository,
			IConceptRepository conceptRepository,
			IScheduledMovementRepository scheduledMovementRepository,
			ICreditCardRepository creditCardRepository,
			ILoanRepository loanRepository,
			ILoggerService logger)
			: base(logger)
		{
			_noteRepository = noteRepository;
			_accountRepository = accountRepository;
			_scheduledMovementRepository = scheduledMovementRepository;
			_creditCardRepository = creditCardRepository;
			_loanRepository = loanRepository;
			_classification = new ClassificationRules(categoryRepository, conceptRepository);
		}

		/// <inheritdoc />
		public async Task<Note> CreateAsync(Guid userId, Note note, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(note);
			Note registered = await StageAsync(userId, note, previousCategory: null, previousConcept: null, cancellationToken);
			await _noteRepository.SaveChangesAsync(cancellationToken);
			return registered;
		}

		/// <inheritdoc />
		public async Task<(Note Source, Note Destination)> TransferAsync(
			Guid userId, Guid sourceAccountId, Guid destinationAccountId, decimal? amount, DateOnly? date, string? comment, CancellationToken cancellationToken = default)
		{
			var notes = await StageTransferAsync(userId, sourceAccountId, destinationAccountId, amount, date, comment, categoryId: null, conceptId: null, cancellationToken);
			await _noteRepository.SaveChangesAsync(cancellationToken);
			return notes;
		}

		/// <inheritdoc />
		public async Task<Note> PrepayAsync(Guid userId, Note prepayment, Guid? sourceAccountId, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(prepayment);
			if (prepayment.Prepayment is null) throw new ArgumentException("The note is not a prepayment.", nameof(prepayment));
			if (sourceAccountId is not Guid source) return await CreateAsync(userId, prepayment, cancellationToken);

			var (_, destination) = await StageTransferAsync(
				userId, source, prepayment.AccountId, prepayment.Amount, prepayment.Date, prepayment.Comment, categoryId: null, conceptId: null, cancellationToken, prepayment);
			await _noteRepository.SaveChangesAsync(cancellationToken);
			return destination;
		}

		/// <inheritdoc />
		public async Task<ScheduledMovement> RegisterScheduledAsync(
			Guid userId, ScheduledMovement plan, decimal? amount, DateOnly? date, Guid? accountId, Guid? destinationAccountId, DateOnly today, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(plan);
			if (plan.IsDone) throw new ConflictException(ValidationMessages.ScheduledMovementIsDone);

			bool isTransfer = plan.Kind == ScheduledMovementKind.Transfer;
			new ValidationSet(ValidationMessages.InvalidScheduledMovementDone)
				.AddValidation(accountId is not null, ValidationMessages.Required, isTransfer ? FieldLabels.SourceAccountId : FieldLabels.AccountId)
				.AddValidation(!isTransfer || destinationAccountId is not null, ValidationMessages.Required, FieldLabels.DestinationAccountId)
				.AddValidation(isTransfer || destinationAccountId is null, ValidationMessages.DestinationOnlyForTransfer, FieldLabels.DestinationAccountId)
				.ValidateAndThrow();

			// The plan already chose its category and concept, so they are not checked again as new choices: a plan
			// classified with something deactivated later can still be done.
			Note produced = isTransfer
				? (await StageTransferAsync(userId, Validated.Required(accountId), Validated.Required(destinationAccountId), amount, date, plan.Comment, plan.CategoryId, plan.ConceptId, cancellationToken)).Source
				: await StageAsync(userId, new Note(amount, plan.NoteType, date, plan.Comment, accountId, plan.CategoryId, plan.ConceptId), plan.CategoryId, plan.ConceptId, cancellationToken);

			plan.MarkDone(produced.Id, today);
			ScheduledMovement done = await _scheduledMovementRepository.UpdateAsync(plan, cancellationToken);
			await _noteRepository.SaveChangesAsync(cancellationToken);
			return done;
		}

		/// <inheritdoc />
		public async Task<Note> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
			=> Required(await _noteRepository.GetForUserAsync(userId, id, cancellationToken), id);

		/// <inheritdoc />
		public async Task<Note[]> ListAsync(Guid userId, Guid? accountId = null, CancellationToken cancellationToken = default)
		{
			if (accountId is not Guid id) return await _noteRepository.ListForUserAsync(userId, cancellationToken);

			await GetAccountForUserAsync(userId, id, cancellationToken);
			return await _noteRepository.GetByAccountIdAsync(id, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<Note> UpdateAsync(Guid userId, Guid id, decimal? amount, NoteType? type, DateOnly? date, string? comment, Guid? categoryId, Guid? conceptId, PlanInput? plan = null, CancellationToken cancellationToken = default)
		{
			Note note = await GetByIdAsync(userId, id, cancellationToken);
			Account account = await GetRequiredAsync(_accountRepository, note.AccountId, cancellationToken);

			decimal previousSignedAmount = note.SignedAmount;
			(Guid? previousCategory, Guid? previousConcept) = (note.CategoryId, note.ConceptId);
			note.Update(amount, type, date, comment, categoryId, conceptId, plan);
			await _classification.ValidateAsync(userId, note.CategoryId, note.ConceptId, previousCategory, previousConcept, cancellationToken);
			account.CorrectMovement(previousSignedAmount, note);
			await ValidatePrepaymentsAsync(account, note, cancellationToken);

			if (await GetCounterpartAsync(note, cancellationToken) is (Note other, Account otherAccount))
			{
				decimal otherPreviousAmount = other.SignedAmount;
				other.Update(note.Amount, other.Type, note.Date, note.Comment, other.CategoryId, other.ConceptId);
				otherAccount.CorrectMovement(otherPreviousAmount, other);
				await ValidatePrepaymentsAsync(otherAccount, other, cancellationToken);
				await _noteRepository.UpdateAsync(other, cancellationToken);
				await _accountRepository.UpdateAsync(otherAccount, cancellationToken);
			}

			Note updated = await _noteRepository.UpdateAsync(note, cancellationToken);
			await _accountRepository.UpdateAsync(account, cancellationToken);
			await _noteRepository.SaveChangesAsync(cancellationToken);
			return updated;
		}

		/// <inheritdoc />
		public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
		{
			Note note = await GetByIdAsync(userId, id, cancellationToken);
			Account account = await GetRequiredAsync(_accountRepository, note.AccountId, cancellationToken);
			account.VoidMovement(note);
			await EnsureWithoutPrepaymentsAsync(account, note, cancellationToken);

			if (await GetCounterpartAsync(note, cancellationToken) is (Note other, Account otherAccount))
			{
				otherAccount.VoidMovement(other);
				await EnsureWithoutPrepaymentsAsync(otherAccount, other, cancellationToken);
				await _noteRepository.DeleteByIdAsync(other.Id, cancellationToken);
				await _accountRepository.UpdateAsync(otherAccount, cancellationToken);
			}

			// A plan done with this note (with the debit of its transfer, whose id is the TransferId) is pending again.
			if (await _scheduledMovementRepository.GetByNoteIdAsync(note.TransferId ?? note.Id, cancellationToken) is ScheduledMovement plan)
			{
				plan.Reopen();
				await _scheduledMovementRepository.UpdateAsync(plan, cancellationToken);
			}

			await _noteRepository.DeleteByIdAsync(id, cancellationToken);
			await _accountRepository.UpdateAsync(account, cancellationToken);
			await _noteRepository.SaveChangesAsync(cancellationToken);
		}

		/// <summary>The other note of the transfer and its account, or <see langword="null"/> if the note is not part of one.</summary>
		private async Task<(Note Note, Account Account)?> GetCounterpartAsync(Note note, CancellationToken cancellationToken)
		{
			if (note.TransferId is not Guid transferId) return null;

			// Both accounts were of the user when the transfer was made, and an account never changes its owner.
			Note other = Required(await _noteRepository.GetCounterpartAsync(transferId, note.Id, cancellationToken), transferId);
			return (other, await GetRequiredAsync(_accountRepository, other.AccountId, cancellationToken));
		}

		/// <summary>
		/// Adds a note on an account of the user and applies it to the balance, without saving: the caller saves the unit of work.
		/// </summary>
		private async Task<Note> StageAsync(Guid userId, Note note, Guid? previousCategory, Guid? previousConcept, CancellationToken cancellationToken)
		{
			Account account = await GetAccountForUserAsync(userId, note.AccountId, cancellationToken);
			await _classification.ValidateAsync(userId, note.CategoryId, note.ConceptId, previousCategory, previousConcept, cancellationToken);
			account.RegisterMovement(note);
			await ValidatePrepaymentsAsync(account, note, cancellationToken);

			Note registered = await _noteRepository.SaveAsync(note, cancellationToken);
			await _accountRepository.UpdateAsync(account, cancellationToken);
			return registered;
		}

		/// <summary>
		/// Adds the two linked notes of a transfer and applies them to both balances, without saving. The category and
		/// concept, when given, were already checked by the caller and go to both notes.
		/// </summary>
		private async Task<(Note Source, Note Destination)> StageTransferAsync(
			Guid userId, Guid sourceAccountId, Guid destinationAccountId, decimal? amount, DateOnly? date, string? comment, Guid? categoryId, Guid? conceptId, CancellationToken cancellationToken,
			Note? prepayment = null)
		{
			Account source = await GetAccountForUserAsync(userId, sourceAccountId, cancellationToken);
			Account destination = await GetAccountForUserAsync(userId, destinationAccountId, cancellationToken);
			new ValidationSet(ValidationMessages.InvalidTransfer)
				.AddValidation(source.Id != destination.Id, ValidationMessages.TransferToSameAccount)
				.AddValidation(source.Currency == destination.Currency, ValidationMessages.TransferBetweenCurrencies)
				.ValidateAndThrow();

			var debit = new Note(amount, NoteType.Debit, date, comment, source.Id, categoryId, conceptId);
			// The credit of an early payment already comes built, with the purchase it pays and its effect.
			Note credit = prepayment ?? new Note(amount, NoteType.Credit, date, comment, destination.Id, categoryId, conceptId);
			source.RegisterMovement(debit);
			destination.RegisterMovement(credit);
			await ValidatePrepaymentsAsync(destination, credit, cancellationToken);

			// Persistence assigns the ids, so the debit is added first: its id identifies the transfer.
			debit = await _noteRepository.SaveAsync(debit, cancellationToken);
			debit.LinkTransfer(debit.Id, destination.Id);
			credit.LinkTransfer(debit.Id, source.Id);
			debit = await _noteRepository.UpdateAsync(debit, cancellationToken);
			credit = await _noteRepository.SaveAsync(credit, cancellationToken);
			await _accountRepository.UpdateAsync(source, cancellationToken);
			await _accountRepository.UpdateAsync(destination, cancellationToken);
			return (debit, credit);
		}

		// A card purchase with early payments is not deleted before them.
		private async Task EnsureWithoutPrepaymentsAsync(Account account, Note note, CancellationToken cancellationToken)
		{
			if (account.Type == AccountType.Credit && CardPurchase.IsPurchase(note)
				&& (await _noteRepository.GetByAccountIdAsync(account.Id, cancellationToken)).Any(other => other.Prepayment?.PurchaseId == note.Id))
				throw new ConflictException(ValidationMessages.PurchaseHasPrepayments);
		}

		// An early payment must fit what its purchase or loan has left, and a card purchase with early payments must still
		// have room for them after it is corrected.
		private async Task ValidatePrepaymentsAsync(Account account, Note note, CancellationToken cancellationToken)
		{
			bool isPurchase = account.Type == AccountType.Credit && CardPurchase.IsPurchase(note) && note.Id != Guid.Empty;
			if (note.Prepayment is null && !isPurchase) return;

			Note[] others = (await _noteRepository.GetByAccountIdAsync(account.Id, cancellationToken)).Where(other => other.Id != note.Id).ToArray();
			if (note.Prepayment is null)
			{
				Note[] prepayments = others.Where(other => other.Prepayment?.PurchaseId == note.Id).ToArray();
				if (prepayments.Length == 0) return;

				CreditCard purchaseCard = await _creditCardRepository.GetByIdAsync(account.Id, cancellationToken)
					?? throw new ConflictException(ValidationMessages.CardWithoutData);
				var purchase = new CardPurchase(note, purchaseCard, prepayments);
				if (purchase.Excess.Count > 0 || prepayments.Any(prepayment => prepayment.Date < note.Date))
					throw new ConflictException(ValidationMessages.PurchaseDoesNotCoverPrepayments);
				return;
			}

			switch (account.Type)
			{
				case AccountType.Credit:
					CreditCard card = await _creditCardRepository.GetByIdAsync(account.Id, cancellationToken)
						?? throw new ConflictException(ValidationMessages.CardWithoutData);
					PrepaymentRules.ValidateOnCard(card, note, others);
					break;
				case AccountType.Debt:
					Loan loan = await _loanRepository.GetByIdAsync(account.Id, cancellationToken)
						?? throw new ConflictException(ValidationMessages.LoanWithoutData);
					PrepaymentRules.ValidateOnLoan(loan, note, others);
					break;
				default:
					throw new ConflictException(ValidationMessages.AccountNotPrepayable);
			}
		}

		private async Task<Account> GetAccountForUserAsync(Guid userId, Guid accountId, CancellationToken cancellationToken)
			=> Required(await _accountRepository.GetForUserAsync(userId, accountId, cancellationToken), accountId);
	}
}
