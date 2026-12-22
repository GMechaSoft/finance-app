using Finance.Domain.Resources;
using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// An income, expense or transfer the user expects in a month (ADR-0022). It is a plan, not a note: it moves no
	/// balance, and its accounts may be missing or change until it is done. Marking it done creates the note (or the
	/// transfer) and keeps the plan, linked to that note, so it can be compared with what really happened.
	/// </summary>
	public class ScheduledMovement : IDomainModel
	{
		/// <summary>Maximum length of the comment: the same as the note it becomes.</summary>
		public const int CommentMaxLength = Note.CommentMaxLength;
		/// <summary>Decimal places allowed in the amount: the same as the note it becomes.</summary>
		public const int AmountMaxDecimals = Note.AmountMaxDecimals;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>User that owns the plan. It never changes.</summary>
		public Guid UserId { get; private set; }
		/// <summary>Income, expense or transfer.</summary>
		public ScheduledMovementKind Kind { get; private set; }
		/// <summary>Day it is expected; it places the plan in its month.</summary>
		public DateOnly Date { get; private set; }
		/// <summary>Planned amount, greater than zero. The real one goes to the note when it is done.</summary>
		public decimal Amount { get; private set; }
		/// <summary>The amount is not known yet.</summary>
		public bool IsEstimate { get; private set; }
		/// <summary>It belongs to the period before its month.</summary>
		public bool IsPreviousMonth { get; private set; }
		/// <summary>Optional comment, copied to the note.</summary>
		public string? Comment { get; private set; }
		/// <summary>Account it is paid from or received into (the origin of a transfer); <see langword="null"/> while it is not decided.</summary>
		public Guid? AccountId { get; private set; }
		/// <summary>Destination of a transfer; <see langword="null"/> while it is not decided, and always in an income or expense.</summary>
		public Guid? DestinationAccountId { get; private set; }
		/// <summary>Category, copied to the note; <see langword="null"/> if it is not classified.</summary>
		public Guid? CategoryId { get; private set; }
		/// <summary>Concept inside the category; <see langword="null"/> if it has none.</summary>
		public Guid? ConceptId { get; private set; }
		/// <summary>Note it produced (for a transfer, its debit note); <see langword="null"/> while it is pending.</summary>
		public Guid? NoteId { get; private set; }
		/// <summary>Day it was marked done; <see langword="null"/> while it is pending.</summary>
		public DateOnly? DoneDate { get; private set; }

		/// <summary>It was marked done and its note exists.</summary>
		public bool IsDone => NoteId is not null;

		/// <summary>Effect on the balance of its account once it is done: an income adds, an expense or a transfer out subtracts.</summary>
		public NoteType NoteType => Kind == ScheduledMovementKind.Income ? NoteType.Credit : NoteType.Debit;

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a pending plan. Validates every value as a creation: a missing required one (<see langword="null"/>)
		/// is a validation error. The accounts are optional.
		/// </summary>
		public ScheduledMovement(Guid? userId, ScheduledMovementKind? kind, DateOnly? date, decimal? amount, bool? isEstimate, bool? isPreviousMonth,
			string? comment, Guid? accountId, Guid? destinationAccountId, Guid? categoryId, Guid? conceptId)
		{
			comment = comment.TrimToNull();

			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate)
				.AddRequiredValidation(userId, ValidationMessages.Required, FieldLabels.UserId,
					(s, value) => s.AddValidation(value != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.UserId));
			ValidateKind(set, kind);
			ValidateDate(set, date);
			ValidateAmount(set, amount);
			ValidateFlag(set, isEstimate, FieldLabels.IsEstimate);
			ValidateFlag(set, isPreviousMonth, FieldLabels.IsPreviousMonth);
			ValidateComment(set, comment);
			ValidateAccounts(set, kind, accountId, destinationAccountId);
			ValidateClassification(set, categoryId, conceptId);
			set.ValidateAndThrow();

			UserId = Validated.Required(userId);
			Kind = Validated.Required(kind);
			Date = Validated.Required(date);
			Amount = Validated.Required(amount);
			IsEstimate = Validated.Required(isEstimate);
			IsPreviousMonth = Validated.Required(isPreviousMonth);
			Comment = comment;
			AccountId = accountId;
			DestinationAccountId = destinationAccountId;
			CategoryId = categoryId;
			ConceptId = conceptId;
		}

		/// <summary>Rehydrates a stored plan without validating. Only for the data-layer mappers.</summary>
		public ScheduledMovement(Guid id, Guid userId, ScheduledMovementKind kind, DateOnly date, decimal amount, bool isEstimate, bool isPreviousMonth,
			string? comment, Guid? accountId, Guid? destinationAccountId, Guid? categoryId, Guid? conceptId, Guid? noteId, DateOnly? doneDate)
		{
			Id = id;
			UserId = userId;
			Kind = kind;
			Date = date;
			Amount = amount;
			IsEstimate = isEstimate;
			IsPreviousMonth = isPreviousMonth;
			Comment = comment;
			AccountId = accountId;
			DestinationAccountId = destinationAccountId;
			CategoryId = categoryId;
			ConceptId = conceptId;
			NoteId = noteId;
			DoneDate = doneDate;
		}

		/// <summary>
		/// Changes every editable value of a pending plan. Validates as an update and only what changes, except the rules
		/// that tie the kind to the accounts, which are always checked. If something is not valid, nothing changes.
		/// </summary>
		/// <exception cref="InvalidOperationException">The plan is done: what happened is corrected in its note.</exception>
		public void Update(ScheduledMovementKind? kind, DateOnly? date, decimal? amount, bool? isEstimate, bool? isPreviousMonth,
			string? comment, Guid? accountId, Guid? destinationAccountId, Guid? categoryId, Guid? conceptId)
		{
			if (IsDone) throw new InvalidOperationException("A done scheduled movement cannot change.");
			comment = comment.TrimToNull();

			var set = new ValidationSet(ValidationMessages.InvalidEntityToUpdate)
				.AddValidation(Id != Guid.Empty, ValidationMessages.Required, FieldLabels.Id)
				.IfChanged(Kind, kind, s => ValidateKind(s, kind))
				.IfChanged(Date, date, s => ValidateDate(s, date))
				.IfChanged(Amount, amount, s => ValidateAmount(s, amount))
				.IfChanged(IsEstimate, isEstimate, s => ValidateFlag(s, isEstimate, FieldLabels.IsEstimate))
				.IfChanged(IsPreviousMonth, isPreviousMonth, s => ValidateFlag(s, isPreviousMonth, FieldLabels.IsPreviousMonth))
				.IfChanged(Comment, comment, s => ValidateComment(s, comment))
				.IfChanged((CategoryId, ConceptId), (categoryId, conceptId), s => ValidateClassification(s, categoryId, conceptId));
			ValidateAccounts(set, kind, accountId, destinationAccountId);
			set.ValidateAndThrow();

			Kind = Validated.Required(kind);
			Date = Validated.Required(date);
			Amount = Validated.Required(amount);
			IsEstimate = Validated.Required(isEstimate);
			IsPreviousMonth = Validated.Required(isPreviousMonth);
			Comment = comment;
			AccountId = accountId;
			DestinationAccountId = destinationAccountId;
			CategoryId = categoryId;
			ConceptId = conceptId;
		}

		/// <summary>
		/// Marks the plan done with the note it produced. The plan keeps its planned amount, date and accounts; the real
		/// ones are those of the note.
		/// </summary>
		/// <exception cref="InvalidOperationException">It is already done.</exception>
		public void MarkDone(Guid noteId, DateOnly doneDate)
		{
			if (IsDone) throw new InvalidOperationException("The scheduled movement is already done.");
			NoteId = noteId;
			DoneDate = doneDate;
		}

		/// <summary>Makes a done plan pending again, because its note was deleted: the payment did not happen.</summary>
		public void Reopen()
		{
			NoteId = null;
			DoneDate = null;
		}

		/// <summary>Drops an account that is being deleted from a pending plan. Another one is chosen later.</summary>
		public void ForgetAccount(Guid accountId)
		{
			if (AccountId == accountId) AccountId = null;
			if (DestinationAccountId == accountId) DestinationAccountId = null;
		}

		private static ValidationSet ValidateKind(ValidationSet set, ScheduledMovementKind? kind)
			=> set.AddRequiredValidation(kind, ValidationMessages.Required, FieldLabels.Type,
				(s, value) => s.AddValidation(Enum.IsDefined(value), ValidationMessages.InvalidValue, FieldLabels.Type));

		private static ValidationSet ValidateDate(ValidationSet set, DateOnly? date)
			=> set.AddRequiredValidation(date, ValidationMessages.Required, FieldLabels.Date,
				(s, value) => s.AddValidation(value > DateOnly.MinValue, ValidationMessages.InvalidValue, FieldLabels.Date));

		private static ValidationSet ValidateAmount(ValidationSet set, decimal? amount)
			=> set.AddRequiredValidation(amount, ValidationMessages.Required, FieldLabels.Amount, (s, value) => s
				.AddValidation(value > 0, ValidationMessages.GreaterThan, FieldLabels.Amount, 0)
				.AddValidation(decimal.Round(value, AmountMaxDecimals) == value, ValidationMessages.MaxDecimals, FieldLabels.Amount, AmountMaxDecimals));

		private static ValidationSet ValidateFlag(ValidationSet set, bool? flag, string label)
			=> set.AddValidation(flag is not null, ValidationMessages.Required, label);

		private static ValidationSet ValidateComment(ValidationSet set, string? comment)
			=> set.IfPresent(comment, (s, value) => s.AddValidation(value.Length <= CommentMaxLength,
				ValidationMessages.MaxLength, FieldLabels.Comment, CommentMaxLength));

		/// <summary>Both accounts are optional; only a transfer has a destination, and it cannot be its own origin.</summary>
		private static ValidationSet ValidateAccounts(ValidationSet set, ScheduledMovementKind? kind, Guid? accountId, Guid? destinationAccountId)
			=> set
				.AddValidation(accountId != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.AccountId)
				.AddValidation(destinationAccountId != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.DestinationAccountId)
				.AddValidation(destinationAccountId is null || kind is null or ScheduledMovementKind.Transfer,
					ValidationMessages.DestinationOnlyForTransfer, FieldLabels.DestinationAccountId)
				.AddValidation(accountId is null || accountId != destinationAccountId, ValidationMessages.TransferToSameAccount, FieldLabels.DestinationAccountId);

		/// <summary>Both are optional, but a concept only makes sense inside its category. The service checks that they exist and match.</summary>
		private static ValidationSet ValidateClassification(ValidationSet set, Guid? categoryId, Guid? conceptId)
			=> set.AddValidation(conceptId is null || categoryId is not null, ValidationMessages.ConceptWithoutCategory, FieldLabels.ConceptId);
	}
}
