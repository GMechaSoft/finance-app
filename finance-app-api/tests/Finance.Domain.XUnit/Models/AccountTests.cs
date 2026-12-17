using Finance.Domain.Models;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class AccountTests
{
	private static readonly Guid PersonId = Guid.NewGuid();
	private static readonly Guid EntityId = Guid.NewGuid();
	private static readonly DateOnly CutoffDate = new(2026, 11, 30);
	private static readonly DateOnly Date = new(2026, 12, 1);

	private static Account Rehydrated(string name = "Cuenta principal", AccountType type = AccountType.Debit, decimal balance = 100m)
		=> new(Guid.NewGuid(), name, type, PersonId, balance, balance, Currency.COP, EntityId, CutoffDate, "");

	[Fact]
	public void RegisterMovement_WhenBalanceMoves_ShouldKeepOpeningBalance()
	{
		// Arrange
		var account = new Account(Guid.NewGuid(), "Cuenta principal", AccountType.Debit, PersonId, 250m, 250m, Currency.COP, EntityId, CutoffDate, "");

		// Act
		account.RegisterMovement(new Note(50m, NoteType.Debit, Date, null, account.Id));

		// Assert
		Assert.Equal(200m, account.Balance);
		Assert.Equal(250m, account.InitialBalance);
	}

	[Fact]
	public void Constructor_WhenCreated_ShouldUseBalanceAsOpeningBalance()
	{
		// Act
		var account = new Account("Cuenta principal", AccountType.Debit, PersonId, 250m, Currency.COP, EntityId, CutoffDate, null);

		// Assert
		Assert.Equal(250m, account.InitialBalance);
	}

	[Theory]
	[InlineData(130, -30, false)]
	[InlineData(130, 0, true)]
	public void RecalculateBalance_WhenSumOfMovementsIsGiven_ShouldSetOpeningPlusMovements(int initialBalance, int movements, bool changed)
	{
		// Arrange: current balance 100.
		var account = new Account(Guid.NewGuid(), "Cuenta principal", AccountType.Debit, PersonId, 100m, initialBalance, Currency.COP, EntityId, CutoffDate, "");

		// Act
		bool result = account.RecalculateBalance(movements);

		// Assert
		Assert.Equal(changed, result);
		Assert.Equal(initialBalance + movements, account.Balance);
	}

	[Fact]
	public void RecalculateBalance_WhenNotesShowAnOverdraft_ShouldApplyItAnyway()
	{
		// Arrange: the notes are the source of truth, even if a lost update hid an overdraft.
		var account = Rehydrated(balance: 10m);

		// Act
		account.RecalculateBalance(-25m);

		// Assert
		Assert.Equal(-15m, account.Balance);
	}

	[Theory]
	[InlineData(AccountType.Debit, false)]
	[InlineData(AccountType.Investment, false)]
	[InlineData(AccountType.Wallet, false)]
	[InlineData(AccountType.Credit, true)]
	[InlineData(AccountType.Debt, true)]
	public void AllowsNegativeBalance_WhenTypeIsGiven_ShouldOnlyAllowLiabilities(AccountType type, bool expected)
	{
		// Act & Assert
		Assert.Equal(expected, type.AllowsNegativeBalance());
	}

	[Theory]
	[InlineData(AccountType.Credit)]
	[InlineData(AccountType.Debt)]
	public void Constructor_WhenLiabilityOpensWithDebt_ShouldAcceptNegativeBalance(AccountType type)
	{
		// Act
		var account = new Account("Tarjeta visa", type, PersonId, -250.50m, Currency.COP, EntityId, CutoffDate, null);

		// Assert
		Assert.Equal(-250.50m, account.Balance);
	}

	[Theory]
	[InlineData(AccountType.Debit)]
	[InlineData(AccountType.Wallet)]
	public void Constructor_WhenAssetOpensBelowZero_ShouldThrow(AccountType type)
	{
		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() =>
			new Account("Efectivo", type, PersonId, -1m, Currency.COP, EntityId, CutoffDate, null));
		Assert.Single(exception.Errors);
	}

	[Fact]
	public void RegisterMovement_WhenCreditCardPurchaseExceedsBalance_ShouldLeaveDebt()
	{
		// Arrange
		var account = Rehydrated(type: AccountType.Credit, balance: 0m);

		// Act: a purchase is a debit.
		account.RegisterMovement(new Note(80m, NoteType.Debit, Date, "Compra", account.Id));

		// Assert
		Assert.Equal(-80m, account.Balance);
	}

	[Fact]
	public void Update_WhenLiabilityWithDebtBecomesAsset_ShouldThrowAndKeepType()
	{
		// Arrange
		var account = Rehydrated(type: AccountType.Credit, balance: -10m);

		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			account.Update(account.Name, AccountType.Debit, Currency.COP, EntityId, CutoffDate, ""));

		// Assert
		Assert.Single(exception.Errors);
		Assert.StartsWith(FieldLabels.Type, exception.Errors[0].Message);
		Assert.Equal(AccountType.Credit, account.Type);
	}

	[Fact]
	public void Constructor_WhenDataIsValid_ShouldCreateAccountWithoutId()
	{
		// Act
		var account = new Account(" Cuenta principal ", AccountType.Debit, PersonId, 0m, Currency.COP, EntityId, CutoffDate, " ");

		// Assert
		Assert.Equal(Guid.Empty, account.Id);
		Assert.Equal("Cuenta principal", account.Name);
		Assert.Null(account.Remarks);
		Assert.Empty(account.Notes);
	}

	[Fact]
	public void Constructor_WhenDataIsInvalid_ShouldThrowOneErrorPerField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new Account(
			"", (AccountType)99, Guid.Empty, -1m, (Currency)99, Guid.Empty, DateOnly.MinValue, new string('x', Account.RemarksMaxLength + 1)));

		// Assert: the sign of the balance depends on the type, so with an invalid type only the type is reported.
		Assert.Equal(7, exception.Errors.Length);
	}

	[Fact]
	public void Constructor_WhenRequiredDataIsMissing_ShouldThrowOneRequiredErrorPerField()
	{
		// Act: null is "not given"; no field may fall back to a default (Currency 0 is USD, a valid currency).
		var exception = Assert.Throws<ValidationSetException>(() => new Account(null, null, null, null, null, null, null, null));

		// Assert: every field except the optional remark.
		Assert.Equal(7, exception.Errors.Length);
		Assert.All(exception.Errors, error => Assert.EndsWith("Es obligatorio", error.Message));
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Act
		var account = new Account(Guid.NewGuid(), "abc", AccountType.Credit, Guid.Empty, -5m, 0m, Currency.USD, Guid.Empty, DateOnly.MinValue, "");

		// Assert
		Assert.Equal(-5m, account.Balance);
	}

	[Fact]
	public void Constructor_WhenBalanceHasMoreDecimalsThanAllowed_ShouldThrow()
	{
		// Act & Assert
		var exception = Assert.Throws<ValidationSetException>(() =>
			new Account("Cuenta principal", AccountType.Debit, PersonId, 10.001m, Currency.COP, EntityId, CutoffDate, ""));
		Assert.Single(exception.Errors);
	}

	[Fact]
	public void Update_WhenDataIsValid_ShouldUpdateAllButPersonAndBalance()
	{
		// Arrange
		var account = Rehydrated();
		var otherEntity = Guid.NewGuid();

		// Act
		account.Update("Cuenta ahorros", AccountType.Investment, Currency.USD, otherEntity, CutoffDate.AddDays(1), " Nota ");

		// Assert
		Assert.Equal("Cuenta ahorros", account.Name);
		Assert.Equal(AccountType.Investment, account.Type);
		Assert.Equal(Currency.USD, account.Currency);
		Assert.Equal(otherEntity, account.FinancialInstitutionId);
		Assert.Equal(CutoffDate.AddDays(1), account.CutoffDate);
		Assert.Equal("Nota", account.Remarks);
		Assert.Equal(PersonId, account.PersonId);
		Assert.Equal(100m, account.Balance);
	}

	[Fact]
	public void Update_WhenDataIsInvalid_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var account = Rehydrated();

		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			account.Update("", AccountType.Investment, Currency.COP, EntityId, CutoffDate, ""));

		// Assert
		Assert.Single(exception.Errors);
		Assert.Equal("Cuenta principal", account.Name);
		Assert.Equal(AccountType.Debit, account.Type);
	}

	[Fact]
	public void Update_WhenUnchangedDataBreaksCurrentRules_ShouldOnlyValidateChangedData()
	{
		// Arrange: name shorter than the current minimum.
		var account = Rehydrated(name: "abc");

		// Act
		account.Update("abc", AccountType.Credit, Currency.COP, EntityId, CutoffDate, "");

		// Assert
		Assert.Equal(AccountType.Credit, account.Type);
	}

	[Theory]
	[InlineData(NoteType.Credit, 140)]
	[InlineData(NoteType.Debit, 60)]
	[InlineData(NoteType.Debit, 0)]
	public void RegisterMovement_WhenBalanceStaysAboveMinimum_ShouldApplyNote(NoteType type, int expectedBalance)
	{
		// Arrange
		var account = Rehydrated();
		decimal amount = Math.Abs(expectedBalance - account.Balance);

		// Act
		account.RegisterMovement(new Note(amount, type, Date, null, account.Id));

		// Assert
		Assert.Equal(expectedBalance, account.Balance);
	}

	[Fact]
	public void RegisterMovement_WhenDebitExceedsBalance_ShouldThrowAndKeepBalance()
	{
		// Arrange
		var account = Rehydrated();

		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			account.RegisterMovement(new Note(100.01m, NoteType.Debit, Date, null, account.Id)));

		// Assert
		Assert.Single(exception.Errors);
		Assert.Equal(100m, account.Balance);
	}

	[Fact]
	public void RegisterMovement_WhenNoteBelongsToAnotherAccount_ShouldThrowArgumentException()
	{
		// Arrange
		var account = Rehydrated();

		// Act & Assert
		Assert.Throws<ArgumentException>(() => account.RegisterMovement(new Note(10m, NoteType.Credit, Date, null, Guid.NewGuid())));
		Assert.Equal(100m, account.Balance);
	}

	[Fact]
	public void CorrectMovement_WhenNoteChangesFromDebitToCredit_ShouldReplaceItsEffect()
	{
		// Arrange: a 30 debit already moved the balance from 130 to 100.
		var account = Rehydrated();
		var note = new Note(Guid.NewGuid(), 30m, NoteType.Debit, Date, null, account.Id, null, null, null, null);
		decimal previous = note.SignedAmount;
		note.Update(20m, NoteType.Credit, Date, null, null, null);

		// Act
		account.CorrectMovement(previous, note);

		// Assert: 130 + 20.
		Assert.Equal(150m, account.Balance);
	}

	[Fact]
	public void VoidMovement_WhenCreditWasAlreadySpent_ShouldThrowAndKeepBalance()
	{
		// Arrange: removing a 150 credit would leave -50.
		var account = Rehydrated();
		var note = new Note(Guid.NewGuid(), 150m, NoteType.Credit, Date, null, account.Id, null, null, null, null);

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => account.VoidMovement(note));
		Assert.Equal(100m, account.Balance);
	}

	[Fact]
	public void VoidMovement_WhenDebitIsRemoved_ShouldGiveTheValueBack()
	{
		// Arrange
		var account = Rehydrated();

		// Act
		account.VoidMovement(new Note(Guid.NewGuid(), 40m, NoteType.Debit, Date, null, account.Id, null, null, null, null));

		// Assert
		Assert.Equal(140m, account.Balance);
	}
}
