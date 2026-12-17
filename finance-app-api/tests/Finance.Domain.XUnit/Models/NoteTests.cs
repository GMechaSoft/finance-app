using Finance.Domain.Models;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class NoteTests
{
	private static readonly Guid AccountId = Guid.NewGuid();
	private static readonly DateOnly Date = new(2026, 12, 1);

	[Fact]
	public void Constructor_WhenCommentIsBlank_ShouldCreateNoteWithNullComment()
	{
		// Act
		var note = new Note(10m, NoteType.Credit, Date, "   ", AccountId);

		// Assert
		Assert.Equal(Guid.Empty, note.Id);
		Assert.Null(note.Comment);
		Assert.Equal(AccountId, note.AccountId);
	}

	[Fact]
	public void Constructor_WhenDataIsInvalid_ShouldThrowOneErrorPerField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new Note(
			0m, (NoteType)99, default, new string('x', Note.CommentMaxLength + 1), Guid.Empty));

		// Assert
		Assert.Equal(5, exception.Errors.Length);
	}

	[Fact]
	public void Update_WhenDateChanges_ShouldStoreNewDate()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 10m, NoteType.Debit, Date, null, AccountId, null, null, null, null);

		// Act
		note.Update(10m, NoteType.Debit, Date.AddDays(-3), null, null, null);

		// Assert
		Assert.Equal(Date.AddDays(-3), note.Date);
	}

	[Fact]
	public void Update_WhenDateIsRemoved_ShouldThrowAndKeepPreviousDate()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 10m, NoteType.Debit, Date, null, AccountId, null, null, null, null);

		// Act
		var exception = Assert.Throws<ValidationSetException>(() => note.Update(10m, NoteType.Debit, default, null, null, null));

		// Assert
		Assert.Single(exception.Errors);
		Assert.Equal(Date, note.Date);
	}

	[Fact]
	public void Constructor_WhenRehydrating_ShouldNotValidate()
	{
		// Act
		var note = new Note(Guid.NewGuid(), -3m, NoteType.Debit, Date, null, Guid.Empty, null, null, null, null);

		// Assert
		Assert.Equal(-3m, note.Amount);
	}

	[Fact]
	public void Update_WhenValueIsInvalid_ShouldThrowAndKeepPreviousData()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 10m, NoteType.Debit, Date, "Mercado", AccountId, null, null, null, null);

		// Act
		Assert.Throws<ValidationSetException>(() => note.Update(0m, NoteType.Credit, Date, "Otro", null, null));

		// Assert
		Assert.Equal(10m, note.Amount);
		Assert.Equal(NoteType.Debit, note.Type);
		Assert.Equal("Mercado", note.Comment);
	}

	[Fact]
	public void Update_WhenDataIsValid_ShouldUpdateAllButAccount()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 10m, NoteType.Debit, Date, "Mercado", AccountId, null, null, null, null);

		// Act
		note.Update(25m, NoteType.Credit, Date, null, null, null);

		// Assert
		Assert.Equal(25m, note.Amount);
		Assert.Equal(NoteType.Credit, note.Type);
		Assert.Null(note.Comment);
		Assert.Equal(AccountId, note.AccountId);
	}

	[Theory]
	[InlineData(NoteType.Credit, 10)]
	[InlineData(NoteType.Debit, -10)]
	public void SignedAmount_WhenTypeIsGiven_ShouldAddCreditsAndSubtractDebits(NoteType type, int expected)
	{
		// Arrange
		var note = new Note(10m, type, Date, null, AccountId);

		// Act & Assert
		Assert.Equal(expected, note.SignedAmount);
	}

	[Fact]
	public void Constructor_WhenAmountHasMoreDecimalsThanAllowed_ShouldThrow()
	{
		// Act & Assert: the column keeps two decimals; a third one would be rounded away silently.
		var exception = Assert.Throws<ValidationSetException>(() => new Note(10.005m, NoteType.Credit, Date, null, AccountId));
		Assert.Single(exception.Errors);
	}

	[Fact]
	public void Constructor_WhenConceptHasNoCategory_ShouldThrow()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() =>
			new Note(10m, NoteType.Debit, Date, null, AccountId, categoryId: null, conceptId: Guid.NewGuid()));

		// Assert
		Assert.Contains(exception.Errors, x => x.Message.Contains(FieldLabels.ConceptId));
	}

	[Fact]
	public void Update_WhenClassificationIsRemoved_ShouldLeaveItEmpty()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 10m, NoteType.Debit, Date, null, AccountId, Guid.NewGuid(), Guid.NewGuid(), null, null);

		// Act
		note.Update(10m, NoteType.Debit, Date, null, null, null);

		// Assert
		Assert.Null(note.CategoryId);
		Assert.Null(note.ConceptId);
	}

	[Fact]
	public void Update_WhenTransferChangesType_ShouldThrowAndAllowTheRest()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 10m, NoteType.Debit, Date, null, AccountId, null, null, null, null);
		note.LinkTransfer(note.Id, Guid.NewGuid());

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => note.Update(10m, NoteType.Credit, Date, null, null, null));
		note.Update(20m, NoteType.Debit, Date, null, null, null);
		Assert.Equal((20m, NoteType.Debit), (note.Amount, note.Type));
		Assert.Throws<InvalidOperationException>(() => note.LinkTransfer(Guid.NewGuid(), Guid.NewGuid()));
	}
}
