using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="ICardStatementService"/>
	[Service]
	public sealed class CardStatementService : Service, ICardStatementService
	{
		private readonly ICreditCardService _creditCardService;
		private readonly INoteService _noteService;
		private readonly IScheduledMovementService _scheduledMovementService;

		/// <summary>Creates the service with the ones of cards, notes and scheduled movements, and the logger.</summary>
		public CardStatementService(ICreditCardService creditCardService, INoteService noteService, IScheduledMovementService scheduledMovementService, ILoggerService logger)
			: base(logger)
		{
			_creditCardService = creditCardService;
			_noteService = noteService;
			_scheduledMovementService = scheduledMovementService;
		}

		/// <inheritdoc />
		public async Task<CardStatement> GetAsync(Guid userId, Guid accountId, DateOnly? date, DateOnly today, CancellationToken cancellationToken = default)
			=> (await ReadAsync(userId, accountId, date, today, cancellationToken)).Statement;

		/// <inheritdoc />
		public async Task<CardStatement> RegisterInterestAsync(Guid userId, Guid accountId, DateOnly? date, DateOnly today, CancellationToken cancellationToken = default)
		{
			var (statement, notes) = await ReadAsync(userId, accountId, date, today, cancellationToken);
			if (!statement.IsClosed(today)) throw new ConflictException(ValidationMessages.StatementStillOpen);
			if (statement.Interest == statement.RegisteredInterest) return statement;

			Note? registered = notes.SingleOrDefault(note => note.InterestClosingDate == statement.ClosingDate);
			if (registered is null)
				await _noteService.CreateAsync(userId, Note.ForInterest(accountId, statement.ClosingDate, statement.Interest), cancellationToken);
			else if (statement.Interest == 0m)
				await _noteService.DeleteAsync(userId, registered.Id, cancellationToken);
			else
				await _noteService.UpdateAsync(
					userId, registered.Id, statement.Interest, registered.Type, registered.Date, registered.Comment, registered.CategoryId, registered.ConceptId, plan: null, cancellationToken);

			return await GetAsync(userId, accountId, statement.ClosingDate, today, cancellationToken);
		}

		/// <inheritdoc />
		public async Task<ScheduledMovement> SchedulePaymentAsync(Guid userId, Guid accountId, DateOnly? date, DateOnly today, CancellationToken cancellationToken = default)
		{
			CardStatement statement = await GetAsync(userId, accountId, date, today, cancellationToken);
			new ValidationSet(ValidationMessages.InvalidEntityToCreate)
				.AddValidation(statement.Pending > 0m, ValidationMessages.StatementNothingPending)
				.ValidateAndThrow();

			var payment = new ScheduledMovement(userId, ScheduledMovementKind.Transfer, statement.PaymentDueDate, statement.Pending, isEstimate: false, isPreviousMonth: false,
				string.Format(ValidationMessages.StatementPayment, statement.ClosingDate), accountId: null, destinationAccountId: accountId, categoryId: null, conceptId: null);
			return await _scheduledMovementService.CreateAsync(payment, cancellationToken);
		}

		private async Task<(CardStatement Statement, Note[] Notes)> ReadAsync(Guid userId, Guid accountId, DateOnly? date, DateOnly today, CancellationToken cancellationToken)
		{
			var (_, card) = await _creditCardService.GetRequiredAsync(userId, accountId, cancellationToken);
			Note[] notes = await _noteService.ListAsync(userId, accountId, cancellationToken);
			DateOnly closingDate = date is DateOnly chosen ? card.ClosingDateFor(chosen) : card.LastClosedDate(today);
			return (new CardStatement(card, notes, closingDate), notes);
		}
	}
}
