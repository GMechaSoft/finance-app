using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class ScheduledMovementTests
{
	private static readonly Guid UserId = Guid.NewGuid();
	private static readonly Guid AccountId = Guid.NewGuid();
	private static readonly Guid OtherAccountId = Guid.NewGuid();
	private static readonly DateOnly Date = new(2026, 12, 5);

	private static ScheduledMovement Create(ScheduledMovementKind? kind = ScheduledMovementKind.Expense, decimal? amount = 100m, bool? isEstimate = false,
		Guid? accountId = null, Guid? destinationAccountId = null, Guid? categoryId = null, Guid? conceptId = null, string? comment = null)
		=> new(UserId, kind, Date, amount, isEstimate, isPreviousMonth: false, comment, accountId, destinationAccountId, categoryId, conceptId);

	/// <summary>A stored pending plan, as a mapper rehydrates it.</summary>
	private static ScheduledMovement Stored(Guid? noteId = null) => new(Guid.NewGuid(), UserId, ScheduledMovementKind.Transfer, Date, 100m, false, false,
		null, AccountId, OtherAccountId, null, null, noteId, noteId is null ? null : Date);

	[Fact]
	public void Constructor_WhenAccountsAreMissing_ShouldCreatePendingPlanWithTrimmedComment()
	{
		// Act
		ScheduledMovement plan = Create(comment: "  Arriendo ");

		// Assert
		Assert.Equal((Guid.Empty, UserId, "Arriendo", (Guid?)null, false), (plan.Id, plan.UserId, plan.Comment, plan.AccountId, plan.IsDone));
		Assert.Equal(NoteType.Debit, plan.NoteType);
	}

	[Theory]
	[InlineData(ScheduledMovementKind.Income, NoteType.Credit)]
	[InlineData(ScheduledMovementKind.Expense, NoteType.Debit)]
	[InlineData(ScheduledMovementKind.Transfer, NoteType.Debit)]
	public void NoteType_WhenKindIsGiven_ShouldBeTheEffectOnItsAccount(ScheduledMovementKind kind, NoteType expected)
	{
		// Act & Assert
		Assert.Equal(expected, Create(kind).NoteType);
	}

	[Fact]
	public void Constructor_WhenRequiredValueIsMissingOrInvalid_ShouldThrow()
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => Create(kind: null));
		Assert.Throws<ValidationSetException>(() => Create(kind: (ScheduledMovementKind)99));
		Assert.Throws<ValidationSetException>(() => Create(amount: null));
		Assert.Throws<ValidationSetException>(() => Create(amount: 0m));
		Assert.Throws<ValidationSetException>(() => Create(amount: 10.123m));
		Assert.Throws<ValidationSetException>(() => Create(isEstimate: null));
		Assert.Throws<ValidationSetException>(() => Create(comment: new string('x', ScheduledMovement.CommentMaxLength + 1)));
		Assert.Throws<ValidationSetException>(() => new ScheduledMovement(null, ScheduledMovementKind.Income, Date, 1m, false, false, null, null, null, null, null));
	}

	[Fact]
	public void Constructor_WhenAccountsDoNotFitTheKind_ShouldThrow()
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => Create(ScheduledMovementKind.Expense, destinationAccountId: OtherAccountId));
		Assert.Throws<ValidationSetException>(() => Create(ScheduledMovementKind.Transfer, accountId: AccountId, destinationAccountId: AccountId));
		Assert.Throws<ValidationSetException>(() => Create(accountId: Guid.Empty));
		Assert.Throws<ValidationSetException>(() => Create(conceptId: Guid.NewGuid()));
	}

	[Fact]
	public void Update_WhenPending_ShouldChangeEveryEditableValue()
	{
		// Arrange
		ScheduledMovement plan = Stored();

		// Act
		plan.Update(ScheduledMovementKind.Income, Date.AddDays(1), 80m, true, true, "Prima", null, null, null, null);

		// Assert
		Assert.Equal((ScheduledMovementKind.Income, Date.AddDays(1), 80m, true, true, "Prima", (Guid?)null, (Guid?)null),
			(plan.Kind, plan.Date, plan.Amount, plan.IsEstimate, plan.IsPreviousMonth, plan.Comment, plan.AccountId, plan.DestinationAccountId));
	}

	[Fact]
	public void Update_WhenKindNoLongerAllowsTheDestination_ShouldThrowAndChangeNothing()
	{
		// Arrange
		ScheduledMovement plan = Stored();

		// Act
		Assert.Throws<ValidationSetException>(() => plan.Update(ScheduledMovementKind.Expense, Date, 50m, false, false, null, AccountId, OtherAccountId, null, null));

		// Assert
		Assert.Equal((ScheduledMovementKind.Transfer, 100m), (plan.Kind, plan.Amount));
	}

	[Fact]
	public void MarkDoneAndReopen_WhenCalled_ShouldLinkAndUnlinkTheNoteAndKeepThePlannedValues()
	{
		// Arrange
		ScheduledMovement plan = Stored();
		var noteId = Guid.NewGuid();

		// Act & Assert
		plan.MarkDone(noteId, Date.AddDays(2));
		Assert.Equal((true, (Guid?)noteId, (DateOnly?)Date.AddDays(2), 100m, (Guid?)AccountId), (plan.IsDone, plan.NoteId, plan.DoneDate, plan.Amount, plan.AccountId));
		Assert.Throws<InvalidOperationException>(() => plan.MarkDone(Guid.NewGuid(), Date));
		Assert.Throws<InvalidOperationException>(() => plan.Update(ScheduledMovementKind.Transfer, Date, 1m, false, false, null, null, null, null, null));

		plan.Reopen();
		Assert.Equal((false, (Guid?)null, (DateOnly?)null), (plan.IsDone, plan.NoteId, plan.DoneDate));
	}

	[Fact]
	public void ForgetAccount_WhenTheAccountIsUsed_ShouldClearOnlyThatSide()
	{
		// Arrange
		ScheduledMovement plan = Stored();

		// Act
		plan.ForgetAccount(OtherAccountId);

		// Assert
		Assert.Equal(((Guid?)AccountId, (Guid?)null), (plan.AccountId, plan.DestinationAccountId));
	}
}
