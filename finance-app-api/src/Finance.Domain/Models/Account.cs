using Finance.Domain.Sdk.Helpers;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Financial account of a person. Its <see cref="Type"/> decides the balance rule
	/// (see <see cref="AccountTypeRules.AllowsNegativeBalance"/>): in an asset account
	/// (debit, investment, wallet) the balance never goes below <see cref="MinBalance"/>; in a liability one
	/// (credit, debt) a negative balance is what is owed.
	/// </summary>
	public class Account : IDomainModel
	{
		/// <summary>Minimum length of the name.</summary>
		public const int NameMinLength = 4;
		/// <summary>Maximum length of the name.</summary>
		public const int NameMaxLength = 50;
		/// <summary>Maximum length of the remarks.</summary>
		public const int RemarksMaxLength = 250;
		/// <summary>Minimum balance allowed.</summary>
		/// <remarks>Only for the types that do not allow a negative balance.</remarks>
		public const decimal MinBalance = 0m;
		/// <summary>Decimal places allowed in the balance (and in the value of the notes that move it).</summary>
		public const int BalanceMaxDecimals = 2;

		/// <summary>Identifier. Empty until persistence assigns it.</summary>
		public Guid Id { get; private set; }
		/// <summary>Name of the account.</summary>
		public string Name { get; private set; }
		/// <summary>Type of account.</summary>
		public AccountType Type { get; private set; }
		/// <summary>Person that owns the account. It never changes.</summary>
		public Guid PersonId { get; private set; }
		/// <summary>Notes of the account.</summary>
		public List<Note> Notes { get; private set; }
		/// <summary>
		/// Current balance. It is set when the account is created and afterwards only changes through its notes
		/// (<see cref="RegisterMovement"/>, <see cref="CorrectMovement"/>, <see cref="VoidMovement"/>).
		/// </summary>
		public decimal Balance { get; private set; }
		/// <summary>What is owed on a liability: its negative balance as a positive amount, or 0.</summary>
		public decimal OwedBalance => Math.Max(0m, -Balance);
		/// <summary>
		/// Opening balance, set when the account is created. It never changes: together with the notes it allows recalculating
		/// <see cref="Balance"/> (ver <see cref="RecalculateBalance"/>).
		/// </summary>
		public decimal InitialBalance { get; private set; }
		/// <summary>Currency of the account.</summary>
		public Currency Currency { get; private set; }
		/// <summary>Id of the <see cref="FinancialInstitution"/> where the account is.</summary>
		public Guid FinancialInstitutionId { get; private set; }
		/// <summary>Cutoff date.</summary>
		public DateOnly CutoffDate { get; private set; }
		/// <summary>Free remarks; <see langword="null"/> if there are none.</summary>
		public string? Remarks { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates a new account. Validates all the data as a creation: a missing required value
		/// (<see langword="null"/>, or blank text) is a validation error.
		/// </summary>
		public Account(string? name, AccountType? type, Guid? personId, decimal? balance, Currency? currency, Guid? financialInstitutionId, DateOnly? cutoffDate, string? remarks)
		{
			name = name.TrimToNull();
			remarks = remarks.TrimToNull();

			ValidateCreation(name, type, personId, balance, currency, financialInstitutionId, cutoffDate, remarks).ValidateAndThrow();

			Name = Validated.Required(name);
			Type = Validated.Required(type);
			PersonId = Validated.Required(personId);
			Notes = new List<Note>();
			Balance = Validated.Required(balance);
			InitialBalance = Balance;
			Currency = Validated.Required(currency);
			FinancialInstitutionId = Validated.Required(financialInstitutionId);
			CutoffDate = Validated.Required(cutoffDate);
			Remarks = remarks;
		}

		/// <summary>
		/// Rehydrates a stored account. It does not validate: the data was validated on the way in.
		/// Only for the mappers of the data layer.
		/// </summary>
		public Account(Guid id, string name, AccountType type, Guid personId, decimal balance, decimal initialBalance, Currency currency, Guid financialInstitutionId, DateOnly cutoffDate, string? remarks)
		{
			Id = id;
			Name = name;
			Type = type;
			PersonId = personId;
			Notes = new List<Note>();
			Balance = balance;
			InitialBalance = initialBalance;
			Currency = currency;
			FinancialInstitutionId = financialInstitutionId;
			CutoffDate = cutoffDate;
			Remarks = remarks;
		}

		/// <summary>
		/// Updates the editable data: everything except the owner and the balance, which only changes through
		/// the notes. Validates as an update and only the fields that change. If anything is invalid nothing changes.
		/// </summary>
		public void Update(string? name, AccountType? type, Currency? currency, Guid? financialInstitutionId, DateOnly? cutoffDate, string? remarks)
		{
			name = name.TrimToNull();
			remarks = remarks.TrimToNull();

			ValidateUpdate(this, name, type, currency, financialInstitutionId, cutoffDate, remarks).ValidateAndThrow();

			Name = Validated.Required(name);
			Type = Validated.Required(type);
			Currency = Validated.Required(currency);
			FinancialInstitutionId = Validated.Required(financialInstitutionId);
			CutoffDate = Validated.Required(cutoffDate);
			Remarks = remarks;
		}

		/// <summary>
		/// Applies a new note of this account to the balance.
		/// </summary>
		/// <exception cref="ArgumentException">The note belongs to another account.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below <see cref="MinBalance"/>; nothing changes.</exception>
		public void RegisterMovement(Note note)
		{
			EnsureBelongs(note);
			AdjustBalance(note.SignedAmount);
		}

		/// <summary>
		/// Replaces the effect of a corrected note on the balance: removes the old one and applies the new one in a single step.
		/// </summary>
		/// <param name="previousSignedAmount"><see cref="Note.SignedAmount"/> of the note before the correction.</param>
		/// <param name="correctedNote">The corrected note.</param>
		/// <exception cref="ArgumentException">The note belongs to another account.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below <see cref="MinBalance"/>; nothing changes.</exception>
		public void CorrectMovement(decimal previousSignedAmount, Note correctedNote)
		{
			EnsureBelongs(correctedNote);
			AdjustBalance(correctedNote.SignedAmount - previousSignedAmount);
		}

		/// <summary>
		/// Removes from the balance the effect of a note of this account that is about to be deleted.
		/// </summary>
		/// <exception cref="ArgumentException">The note belongs to another account.</exception>
		/// <exception cref="ValidationSetException">The balance would drop below <see cref="MinBalance"/>; nothing changes.</exception>
		public void VoidMovement(Note note)
		{
			EnsureBelongs(note);
			AdjustBalance(-note.SignedAmount);
		}

		/// <summary>
		/// Recomputes the balance from scratch: <see cref="InitialBalance"/> plus the signed value of every note
		/// of the account. It repairs a balance that drifted, for example when two movements were stored at the
		/// same time and one update was lost. The notes are the source of truth, so the result is applied even if
		/// it breaks the balance rule of the type: that would reveal an overdraft that already happened.
		/// </summary>
		/// <param name="movementsSum">Sum of <see cref="Note.SignedAmount"/> of every note of the account.</param>
		/// <returns><see langword="true"/> if the balance changed.</returns>
		public bool RecalculateBalance(decimal movementsSum)
		{
			decimal recalculated = InitialBalance + movementsSum;
			bool changed = recalculated != Balance;
			Balance = recalculated;
			return changed;
		}

		private void EnsureBelongs(Note note)
		{
			ArgumentNullException.ThrowIfNull(note);
			if (Id == Guid.Empty || note.AccountId != Id)
				throw new ArgumentException($"The note belongs to account {note.AccountId}, not to {Id}.", nameof(note));
		}

		private void AdjustBalance(decimal change)
		{
			decimal newBalance = Balance + change;
			new ValidationSet(ValidationMessages.InvalidEntityToUpdate)
				.AddValidation(Type.AllowsNegativeBalance() || newBalance >= MinBalance,
					ValidationMessages.InsufficientBalance, FieldLabels.Balance, MinBalance)
				.ValidateAndThrow();
			Balance = newBalance;
		}

		private static ValidationSet ValidateCreation(string? name, AccountType? type, Guid? personId, decimal? balance, Currency? currency, Guid? financialInstitutionId, DateOnly? cutoffDate, string? remarks)
		{
			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate);
			ValidateName(set, name);
			ValidateType(set, type);
			ValidatePerson(set, personId);
			ValidateBalance(set, balance, type);
			ValidateCurrency(set, currency);
			ValidateFinancialInstitution(set, financialInstitutionId);
			ValidateCutoffDate(set, cutoffDate);
			ValidateRemarks(set, remarks);
			return set;
		}

		private static ValidationSet ValidateUpdate(Account actual, string? name, AccountType? type, Currency? currency, Guid? financialInstitutionId, DateOnly? cutoffDate, string? remarks)
		{
			return new ValidationSet(ValidationMessages.InvalidEntityToUpdate)
				.AddValidation(actual.Id != Guid.Empty, ValidationMessages.Required, FieldLabels.Id)
				.IfChanged(actual.Name, name, set => ValidateName(set, name))
				.IfChanged(actual.Type, type, set => ValidateTypeChange(set, type, actual.Balance))
				.IfChanged(actual.Currency, currency, set => ValidateCurrency(set, currency))
				.IfChanged(actual.FinancialInstitutionId, financialInstitutionId, set => ValidateFinancialInstitution(set, financialInstitutionId))
				.IfChanged(actual.CutoffDate, cutoffDate, set => ValidateCutoffDate(set, cutoffDate))
				.IfChanged(actual.Remarks, remarks, set => ValidateRemarks(set, remarks));
		}

		private static ValidationSet ValidateName(ValidationSet set, string? name)
			=> set.AddRequiredValidation(name, ValidationMessages.Required, FieldLabels.Name, (s, value) => s.AddLengthBetweenValidation(
				value, NameMinLength, NameMaxLength, ValidationMessages.LengthRange, FieldLabels.Name, NameMinLength, NameMaxLength));

		private static ValidationSet ValidateType(ValidationSet set, AccountType? type)
			=> set.AddRequiredValidation(type, ValidationMessages.Required, FieldLabels.Type,
				(s, value) => s.AddValidation(Enum.IsDefined(value), ValidationMessages.InvalidValue, FieldLabels.Type));

		/// <summary>The new type must be valid and allow the balance that the account already has.</summary>
		private static ValidationSet ValidateTypeChange(ValidationSet set, AccountType? type, decimal balance)
		{
			ValidateType(set, type);
			if (type is not { } newValue || !Enum.IsDefined(newValue)) return set;
			return set.AddValidation(newValue.AllowsNegativeBalance() || balance >= MinBalance,
				ValidationMessages.NegativeBalanceNotAllowed, FieldLabels.Type, newValue.Label());
		}

		private static ValidationSet ValidatePerson(ValidationSet set, Guid? personId)
			=> set.AddRequiredValidation(personId, ValidationMessages.Required, FieldLabels.PersonId,
				(s, value) => s.AddValidation(value != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.PersonId));

		/// <summary>
		/// The sign rule needs a known type: when the type is missing or invalid that error is reported on its own
		/// and the balance is only checked for its decimals.
		/// </summary>
		private static ValidationSet ValidateBalance(ValidationSet set, decimal? balance, AccountType? type)
			=> set.AddRequiredValidation(balance, ValidationMessages.Required, FieldLabels.Balance, (s, value) => s
				.AddValidation(type is not { } known || !Enum.IsDefined(known) || known.AllowsNegativeBalance() || value >= MinBalance,
					ValidationMessages.GreaterThanOrEqualTo, FieldLabels.Balance, MinBalance)
				.AddValidation(decimal.Round(value, BalanceMaxDecimals) == value,
					ValidationMessages.MaxDecimals, FieldLabels.Balance, BalanceMaxDecimals));

		private static ValidationSet ValidateCurrency(ValidationSet set, Currency? currency)
			=> set.AddRequiredValidation(currency, ValidationMessages.Required, FieldLabels.Currency,
				(s, value) => s.AddValidation(Enum.IsDefined(value), ValidationMessages.InvalidValue, FieldLabels.Currency));

		private static ValidationSet ValidateFinancialInstitution(ValidationSet set, Guid? financialInstitutionId)
			=> set.AddRequiredValidation(financialInstitutionId, ValidationMessages.Required, FieldLabels.FinancialInstitutionId,
				(s, value) => s.AddValidation(value != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.FinancialInstitutionId));

		private static ValidationSet ValidateCutoffDate(ValidationSet set, DateOnly? cutoffDate)
			=> set.AddRequiredValidation(cutoffDate, ValidationMessages.Required, FieldLabels.CutoffDate,
				(s, value) => s.AddValidation(value > DateOnly.MinValue, ValidationMessages.InvalidValue, FieldLabels.CutoffDate));

		private static ValidationSet ValidateRemarks(ValidationSet set, string? remarks)
			=> set.IfPresent(remarks, (s, value) => s.AddValidation(value.Length <= RemarksMaxLength,
				ValidationMessages.MaxLength, FieldLabels.Remarks, RemarksMaxLength));
	}
}
