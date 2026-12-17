using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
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
		private readonly ICategoryRepository _categoryRepository;
		private readonly IConceptRepository _conceptRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public NoteService(
			INoteRepository noteRepository,
			IAccountRepository accountRepository,
			ICategoryRepository categoryRepository,
			IConceptRepository conceptRepository,
			ILoggerService logger)
			: base(logger)
		{
			_noteRepository = noteRepository;
			_accountRepository = accountRepository;
			_categoryRepository = categoryRepository;
			_conceptRepository = conceptRepository;
		}

		/// <inheritdoc />
		public async Task<Note> CreateAsync(Guid userId, Note note, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(note);
			Account account = await GetAccountForUserAsync(userId, note.AccountId, cancellationToken);
			await ValidateClassificationAsync(userId, note, previousCategory: null, previousConcept: null, cancellationToken);
			account.RegisterMovement(note);

			Note registered = await _noteRepository.SaveAsync(note, cancellationToken);
			await _accountRepository.UpdateAsync(account, cancellationToken);
			await _noteRepository.SaveChangesAsync(cancellationToken);
			return registered;
		}

		/// <inheritdoc />
		public async Task<(Note Source, Note Destination)> TransferAsync(
			Guid userId, Guid sourceAccountId, Guid destinationAccountId, decimal? amount, DateOnly? date, string? comment, CancellationToken cancellationToken = default)
		{
			Account source = await GetAccountForUserAsync(userId, sourceAccountId, cancellationToken);
			Account destination = await GetAccountForUserAsync(userId, destinationAccountId, cancellationToken);
			new ValidationSet(ValidationMessages.InvalidTransfer)
				.AddValidation(source.Id != destination.Id, ValidationMessages.TransferToSameAccount)
				.AddValidation(source.Currency == destination.Currency, ValidationMessages.TransferBetweenCurrencies)
				.ValidateAndThrow();

			var debit = new Note(amount, NoteType.Debit, date, comment, source.Id);
			var credit = new Note(amount, NoteType.Credit, date, comment, destination.Id);
			source.RegisterMovement(debit);
			destination.RegisterMovement(credit);

			// Persistence assigns the ids, so the debit is added first: its id identifies the transfer.
			debit = await _noteRepository.SaveAsync(debit, cancellationToken);
			debit.LinkTransfer(debit.Id, destination.Id);
			credit.LinkTransfer(debit.Id, source.Id);
			debit = await _noteRepository.UpdateAsync(debit, cancellationToken);
			credit = await _noteRepository.SaveAsync(credit, cancellationToken);
			await _accountRepository.UpdateAsync(source, cancellationToken);
			await _accountRepository.UpdateAsync(destination, cancellationToken);
			await _noteRepository.SaveChangesAsync(cancellationToken);
			return (debit, credit);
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
			await ValidateClassificationAsync(userId, note, previousCategory, previousConcept, cancellationToken);
			account.CorrectMovement(previousSignedAmount, note);

			if (await GetCounterpartAsync(note, cancellationToken) is (Note other, Account otherAccount))
			{
				decimal otherPreviousAmount = other.SignedAmount;
				other.Update(note.Amount, other.Type, note.Date, note.Comment, other.CategoryId, other.ConceptId);
				otherAccount.CorrectMovement(otherPreviousAmount, other);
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

			if (await GetCounterpartAsync(note, cancellationToken) is (Note other, Account otherAccount))
			{
				otherAccount.VoidMovement(other);
				await _noteRepository.DeleteByIdAsync(other.Id, cancellationToken);
				await _accountRepository.UpdateAsync(otherAccount, cancellationToken);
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

		private async Task<Account> GetAccountForUserAsync(Guid userId, Guid accountId, CancellationToken cancellationToken)
			=> Required(await _accountRepository.GetForUserAsync(userId, accountId, cancellationToken), accountId);

		/// <summary>
		/// Checks the category and concept that the note did not have before: they belong to the user, are active, and the
		/// concept is one of the category. What the note already had is not checked again, so a note classified with
		/// something deactivated later can still be corrected.
		/// </summary>
		private async Task ValidateClassificationAsync(Guid userId, Note note, Guid? previousCategory, Guid? previousConcept, CancellationToken cancellationToken)
		{
			var set = new ValidationSet(ValidationMessages.InvalidClassification);

			if (note.CategoryId is Guid categoryId && categoryId != previousCategory)
			{
				Category category = Required(await _categoryRepository.GetForUserAsync(userId, categoryId, cancellationToken), categoryId);
				set.AddValidation(category.IsActive, ValidationMessages.InactiveOption, FieldLabels.Category);
			}

			if (note.ConceptId is Guid conceptId && (conceptId != previousConcept || note.CategoryId != previousCategory))
			{
				Concept concept = Required(await _conceptRepository.GetForUserAsync(userId, conceptId, cancellationToken), conceptId);
				set.AddValidation(concept.CategoryId == note.CategoryId, ValidationMessages.ConceptOfAnotherCategory, FieldLabels.Concept)
					.AddValidation(concept.IsActive, ValidationMessages.InactiveOption, FieldLabels.Concept);
			}

			set.ValidateAndThrow();
		}
	}
}
