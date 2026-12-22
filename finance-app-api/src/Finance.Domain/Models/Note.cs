using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Debit or credit movement on an account.
	/// </summary>
	public class Note : IDomainModel
	{
		/// <summary>Maximum length of the comment.</summary>
		public const int CommentMaxLength = 500;
		/// <summary>Decimal places allowed in the value: the same as the account balance it is added to.</summary>
		public const int AmountMaxDecimals = Account.BalanceMaxDecimals;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>Amount of the movement; the type says whether it adds or subtracts.</summary>
		public decimal Amount { get; private set; }
		/// <summary>Debit or credit.</summary>
		public NoteType Type { get; private set; }
		/// <summary>Optional comment.</summary>
		public string? Comment { get; private set; }
		/// <summary>Date when the movement happened.</summary>
		public DateOnly Date { get; private set; }
		/// <summary>Account it belongs to. It never changes.</summary>
		public Guid AccountId { get; private set; }
		/// <summary>Id of its <see cref="Category"/>; <see langword="null"/> if it is not classified.</summary>
		public Guid? CategoryId { get; private set; }
		/// <summary>Id of its <see cref="Concept"/>, which belongs to the category; <see langword="null"/> if it has none.</summary>
		public Guid? ConceptId { get; private set; }
		/// <summary>Shared by the two notes of a transfer: the id of the debit one. <see langword="null"/> if it is not part of a transfer.</summary>
		public Guid? TransferId { get; private set; }
		/// <summary>Account of the other note of the transfer; <see langword="null"/> if it is not part of one.</summary>
		public Guid? CounterpartAccountId { get; private set; }
		/// <summary>Instalments of a card purchase; <see langword="null"/> in any other note.</summary>
		public InstalmentPlan? InstalmentPlan { get; private set; }
		/// <summary>Statement date of the card whose interest this note charges; <see langword="null"/> in any other note.</summary>
		public DateOnly? InterestClosingDate { get; private set; }

		/// <summary>
		/// Effect of the note on the account balance: a credit (deposit) adds and a debit (charge) subtracts.
		/// </summary>
		public decimal SignedAmount => Type == NoteType.Credit ? Amount : -Amount;

		/// <summary>Set on an extra payment to the principal of a loan; null on every other note.</summary>
		public PrepaymentEffect? PrepaymentEffect { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a new note. Validates all the data as a creation: a missing required value
		/// (<see langword="null"/>) is a validation error. With <paramref name="plan"/> it is a card purchase:
		/// a debit with a comment.
		/// </summary>
		public Note(decimal? amount, NoteType? type, DateOnly? date, string? comment, Guid? accountId, Guid? categoryId = null, Guid? conceptId = null, PlanInput? plan = null)
		{
			comment = comment.TrimToNull();

			ValidatePurchase(ValidateCreation(amount, type, date, comment, accountId, categoryId, conceptId), plan, plan is not null, type, comment)
				.ValidateAndThrow();

			Amount = Validated.Required(amount);
			Type = Validated.Required(type);
			Date = Validated.Required(date);
			Comment = comment;
			AccountId = Validated.Required(accountId);
			CategoryId = categoryId;
			ConceptId = conceptId;
			InstalmentPlan = plan is null ? null : new InstalmentPlan(plan);
		}

		/// <summary>
		/// Rehydrates a stored note. It does not validate: the data was validated on the way in.
		/// Only for the mappers of the data layer.
		/// </summary>
		public Note(Guid id, decimal amount, NoteType type, DateOnly date, string? comment, Guid accountId, Guid? categoryId, Guid? conceptId, Guid? transferId, Guid? counterpartAccountId, InstalmentPlan? instalmentPlan = null, DateOnly? interestClosingDate = null, PrepaymentEffect? prepaymentEffect = null)
		{
			Id = id;
			Amount = amount;
			Type = type;
			Date = date;
			Comment = comment;
			AccountId = accountId;
			CategoryId = categoryId;
			ConceptId = conceptId;
			TransferId = transferId;
			CounterpartAccountId = counterpartAccountId;
			InstalmentPlan = instalmentPlan;
			InterestClosingDate = interestClosingDate;
			PrepaymentEffect = prepaymentEffect;
		}

		/// <summary>Creates the debit that charges to a card the interest of a statement, dated on the day it closes.</summary>
		public static Note ForInterest(Guid accountId, DateOnly closingDate, decimal amount)
			=> new(amount, NoteType.Debit, closingDate, string.Format(ValidationMessages.StatementInterest, closingDate), accountId) { InterestClosingDate = closingDate };

		/// <summary>
		/// A credit that pays principal of a loan early. A card needs none: whatever a payment exceeds what was billed goes
		/// to principal (<see cref="CardLedger"/>).
		/// </summary>
		/// <exception cref="ValidationSetException">A value is missing or not valid.</exception>
		public static Note ForPrepayment(Guid accountId, PrepaymentEffect? effect, decimal? amount, DateOnly? date, string? comment)
		{
			comment = comment.TrimToNull() ?? ValidationMessages.PrepaymentComment;

			ValidateCreation(amount, NoteType.Credit, date, comment, accountId, categoryId: null, conceptId: null)
				.AddRequiredValidation(effect, ValidationMessages.Required, FieldLabels.PrepaymentEffect,
					(s, value) => s.AddValidation(Enum.IsDefined(value), ValidationMessages.InvalidValue, FieldLabels.PrepaymentEffect))
				.ValidateAndThrow();

			return new Note(amount, NoteType.Credit, date, comment, accountId) { PrepaymentEffect = Validated.Required(effect) };
		}

		/// <summary>
		/// Updates the editable data (everything but the account). Validates as an update
		/// and only the data that changes. If something is not valid, nothing changes.
		/// </summary>
		/// <remarks>Without <paramref name="plan"/>, a purchase keeps the instalments it has.</remarks>
		public void Update(decimal? amount, NoteType? type, DateOnly? date, string? comment, Guid? categoryId, Guid? conceptId, PlanInput? plan = null)
		{
			comment = comment.TrimToNull();

			ValidatePurchase(ValidateUpdate(this, amount, type, date, comment, categoryId, conceptId), plan, plan is not null || InstalmentPlan is not null, type, comment)
				.ValidateAndThrow();

			Amount = Validated.Required(amount);
			Type = Validated.Required(type);
			Date = Validated.Required(date);
			Comment = comment;
			CategoryId = categoryId;
			ConceptId = conceptId;
			if (plan is not null) InstalmentPlan = new InstalmentPlan(plan);
		}

		/// <summary>
		/// Makes the note one of the two sides of a transfer. From then on its type cannot change, because it is the
		/// direction of the transfer.
		/// </summary>
		/// <exception cref="InvalidOperationException">It is already part of a transfer.</exception>
		public void LinkTransfer(Guid transferId, Guid counterpartAccountId)
		{
			if (TransferId is not null) throw new InvalidOperationException("The note is already part of a transfer.");
			TransferId = transferId;
			CounterpartAccountId = counterpartAccountId;
		}

		private static ValidationSet ValidateCreation(decimal? amount, NoteType? type, DateOnly? date, string? comment, Guid? accountId, Guid? categoryId, Guid? conceptId)
		{
			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate);
			ValidateAmount(set, amount);
			ValidateType(set, type);
			ValidateDate(set, date);
			ValidateComment(set, comment);
			ValidateAccount(set, accountId);
			ValidateClassification(set, categoryId, conceptId);
			return set;
		}

		private static ValidationSet ValidateUpdate(Note actual, decimal? amount, NoteType? type, DateOnly? date, string? comment, Guid? categoryId, Guid? conceptId)
		{
			return new ValidationSet(ValidationMessages.InvalidEntityToUpdate)
				.AddValidation(actual.Id != Guid.Empty, ValidationMessages.Required, FieldLabels.Id)
				.IfChanged(actual.Amount, amount, set => ValidateAmount(set, amount))
				.IfChanged(actual.Type, type, set => ValidateType(set, type)
					.AddValidation(actual.TransferId is null, ValidationMessages.TransferTypeIsFixed, FieldLabels.Type)
					.AddValidation(actual.InterestClosingDate is null, ValidationMessages.InterestTypeIsFixed, FieldLabels.Type)
					.AddValidation(actual.PrepaymentEffect is null, ValidationMessages.PrepaymentTypeIsFixed, FieldLabels.Type))
				.IfChanged(actual.Date, date, set => ValidateDate(set, date))
				.IfChanged(actual.Comment, comment, set => ValidateComment(set, comment))
				.IfChanged((actual.CategoryId, actual.ConceptId), (categoryId, conceptId), set => ValidateClassification(set, categoryId, conceptId));
		}

		/// <summary>A purchase is a debit with a description. Its plan is only validated when it is a new one.</summary>
		private static ValidationSet ValidatePurchase(ValidationSet set, PlanInput? plan, bool isPurchase, NoteType? type, string? comment)
		{
			if (!isPurchase) return set;
			if (plan is not null) InstalmentPlan.Validate(set, plan);
			return set
				.AddValidation(type is null or NoteType.Debit, ValidationMessages.PurchaseTypeIsFixed, FieldLabels.Type)
				.AddValidation(comment is not null, ValidationMessages.Required, FieldLabels.Comment);
		}

		private static ValidationSet ValidateAmount(ValidationSet set, decimal? amount)
			=> set.AddRequiredValidation(amount, ValidationMessages.Required, FieldLabels.Amount, (s, presente) => s
				.AddValidation(presente > 0, ValidationMessages.GreaterThan, FieldLabels.Amount, 0)
				.AddValidation(decimal.Round(presente, AmountMaxDecimals) == presente,
					ValidationMessages.MaxDecimals, FieldLabels.Amount, AmountMaxDecimals));

		private static ValidationSet ValidateType(ValidationSet set, NoteType? type)
			=> set.AddRequiredValidation(type, ValidationMessages.Required, FieldLabels.Type,
				(s, presente) => s.AddValidation(Enum.IsDefined(presente), ValidationMessages.InvalidValue, FieldLabels.Type));

		private static ValidationSet ValidateDate(ValidationSet set, DateOnly? date)
			=> set.AddRequiredValidation(date, ValidationMessages.Required, FieldLabels.Date,
				(s, presente) => s.AddValidation(presente > DateOnly.MinValue, ValidationMessages.InvalidValue, FieldLabels.Date));

		private static ValidationSet ValidateComment(ValidationSet set, string? comment)
			=> set.IfPresent(comment, (s, presente) => s.AddValidation(presente.Length <= CommentMaxLength,
				ValidationMessages.MaxLength, FieldLabels.Comment, CommentMaxLength));

		private static ValidationSet ValidateAccount(ValidationSet set, Guid? accountId)
			=> set.AddRequiredValidation(accountId, ValidationMessages.Required, FieldLabels.AccountId,
				(s, presente) => s.AddValidation(presente != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.AccountId));

		/// <summary>Both are optional, but a concept only makes sense inside its category. The service checks that they exist and match.</summary>
		private static ValidationSet ValidateClassification(ValidationSet set, Guid? categoryId, Guid? conceptId)
			=> set.AddValidation(conceptId is null || categoryId is not null, ValidationMessages.ConceptWithoutCategory, FieldLabels.ConceptId);
	}
}
