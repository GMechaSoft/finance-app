using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CardStatementTests
{
	private static readonly RateInput Rate = new(2m, RateType.Monthly);
	private static readonly Guid AccountId = Guid.NewGuid();
	/// <summary>Closes on the 15th and is paid until the 5th.</summary>
	private static readonly CreditCard Card = new(AccountId, 15, 5, 5000000m, Rate, Rate);
	private static readonly DateOnly December = Date("2026-12-15");

	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	private static Note Purchase(decimal amount, int instalments, string date, string description = "Compra")
		=> new(amount, NoteType.Debit, Date(date), description, AccountId, plan: new PlanInput(instalments, new RateInput(2m, RateType.Monthly), false, null));

	private static Note Payment(decimal amount, string date) => new(amount, NoteType.Credit, Date(date), null, AccountId);

	private static CardStatement Statement(DateOnly closingDate, params Note[] notes) => new(Card, notes, closingDate);

	[Fact]
	public void Statement_WhenThereAreNewAndEarlierPurchases_ShouldBillTheRightInstalmentOfEach()
	{
		// Arrange
		Note[] notes = { Purchase(1200m, 3, "2026-12-05", "Nueva"), Purchase(600m, 2, "2026-11-10", "Anterior"), Purchase(90m, 1, "2026-12-16", "Futura"), Purchase(50m, 1, "2026-11-01", "Pagada") };

		// Act
		CardStatement statement = Statement(December, notes);

		// Assert: 400 + 8 of the new one; 300 + 6 of the second instalment.
		Assert.Equal(new[] { ("Nueva", 1, true), ("Anterior", 2, false) }, statement.Lines.Select(l => (l.Purchase.Note.Comment!, l.Instalment.Number, l.IsNew)));
		Assert.Equal((700m, 14m, 714m), (statement.InstalmentsAmount, statement.Interest, statement.Total));
		Assert.Equal((Date("2026-11-15"), Date("2027-01-15"), Date("2027-01-05")), (statement.PreviousClosingDate, statement.NextClosingDate, statement.PaymentDueDate));
	}

	[Fact]
	public void Statement_WhenTheNextOneIsRead_ShouldAdvanceEachPendingInstalmentByOne()
	{
		// Arrange
		Note[] notes = { Purchase(1200m, 3, "2026-12-05"), Purchase(600m, 2, "2026-11-10") };

		// Act
		CardStatement next = Statement(Statement(December, notes).NextClosingDate, notes);

		// Assert: the one of two instalments is over.
		Assert.Equal(2, Assert.Single(next.Lines).Instalment.Number);
	}

	[Theory]
	[InlineData("2026-12-15", 0, StatementStatus.Open)]
	[InlineData("2026-12-16", 0, StatementStatus.Pending)]
	[InlineData("2027-01-05", 407.99, StatementStatus.Pending)]
	[InlineData("2027-01-06", 407.99, StatementStatus.Overdue)]
	[InlineData("2027-01-06", 408, StatementStatus.Paid)]
	[InlineData("2026-12-20", 500, StatementStatus.Paid)]
	public void Status_WhenDayAndPaymentsVary_ShouldWarnOnlyIfSomethingIsLeft(string today, decimal paid, StatementStatus status)
	{
		// Arrange
		var notes = new List<Note> { Purchase(1200m, 3, "2026-12-05") };
		if (paid > 0) notes.Add(Payment(paid, "2026-12-16"));

		// Act
		CardStatement statement = Statement(December, notes.ToArray());

		// Assert
		Assert.Equal((status, Math.Min(paid, 408m), Math.Max(0m, 408m - paid)), (statement.Status(Date(today)), statement.Paid, statement.Pending));
	}

	[Fact]
	public void PreviousBalance_WhenAnEarlierStatementWasNotFullyPaid_ShouldCarryWhatIsLeft()
	{
		// Arrange: 100 billed in November and 60 of them paid; 50 more in December.
		Note[] notes = { Purchase(100m, 1, "2026-11-10"), Payment(60m, "2026-12-01"), Purchase(50m, 1, "2026-12-05"), Payment(50m, "2026-12-20") };

		// Act
		CardStatement statement = Statement(December, notes);

		// Assert
		Assert.Equal((40m, 50m, 50m, 40m), (statement.PreviousBalance, statement.Total, statement.Paid, statement.Pending));
	}

	[Fact]
	public void Paid_WhenPaidLateInTheNextPeriod_ShouldSettleTheOldestStatementFirst()
	{
		// Arrange: both statements, of 100 and 50, are paid together after the second one closes.
		Note[] notes = { Purchase(100m, 1, "2026-11-10"), Purchase(50m, 1, "2026-12-05"), Payment(170m, "2026-12-20") };

		// Act
		CardStatement november = Statement(Date("2026-11-15"), notes);
		CardStatement december = Statement(December, notes);
		CardStatement january = Statement(Date("2027-01-15"), notes);

		// Assert: the 20 left are in favour of the next one.
		Assert.Equal((100m, StatementStatus.Paid), (november.Paid, november.Status(Date("2026-12-21"))));
		Assert.Equal((100m, 150m, 0m), (december.PreviousBalance, december.Paid, december.Pending));
		Assert.Equal(-20m, january.PreviousBalance);
	}

	[Fact]
	public void PreviousBalance_WhenPaidBeforeItCloses_ShouldReduceWhatIsLeft()
	{
		// Act
		CardStatement statement = Statement(December, Purchase(50m, 1, "2026-12-05"), Payment(50m, "2026-12-06"));

		// Assert: the payment paid the principal, so nothing is left to bill.
		Assert.Equal((0m, 0m, StatementStatus.Paid), (statement.InstalmentsAmount, statement.Pending, statement.Status(Date("2026-12-16"))));
		Assert.Equal(50m, Assert.Single(statement.Lines).Instalment.Prepaid);
	}

	[Fact]
	public void PreviousBalance_WhenDebtFromBeforeTheAppIsADebit_ShouldIncludeIt()
	{
		// Arrange: the debt the card already had, registered as a debit without plan.
		var debt = new Note(300m, NoteType.Debit, Date("2026-11-01"), "Deuda previa", AccountId);

		// Act & Assert
		Assert.Equal((300m, 350m), (Statement(December, debt).PreviousBalance, Statement(December, debt, Purchase(50m, 1, "2026-12-05")).Pending));
	}

	[Fact]
	public void Interest_WhenCharged_ShouldNotBeBilledAgainAsAPurchase()
	{
		// Arrange
		Note interest = Note.ForInterest(AccountId, December, 8m);

		// Act
		CardStatement statement = Statement(December, Purchase(1200m, 3, "2026-12-05"), interest);

		// Assert
		Assert.Equal((408m, 8m, 8m), (statement.Total, statement.Interest, statement.RegisteredInterest));
		Assert.Equal((NoteType.Debit, December, "Intereses del corte 2026-12-15"), (interest.Type, interest.Date, interest.Comment));
	}

	[Fact]
	public void Total_WhenTheRegisteredInterestDiffers_ShouldChargeItInTheStatementAndTheNextOnes()
	{
		// Arrange: the bank charged 7 where the app computes 8, and that is what was paid.
		Note[] notes = { Purchase(1200m, 3, "2026-12-05"), Note.ForInterest(AccountId, December, 7m), Payment(407m, "2026-12-20") };

		// Act
		CardStatement statement = Statement(December, notes);
		CardStatement next = Statement(statement.NextClosingDate, notes);

		// Assert
		Assert.Equal((8m, 407m, 0m, StatementStatus.Paid), (statement.Interest, statement.Total, statement.Pending, statement.Status(Date("2026-12-21"))));
		Assert.Equal(0m, next.PreviousBalance);
	}

	[Fact]
	public void Total_WhenInterestIsRegisteredOnAStatementWithoutInstalments_ShouldChargeIt()
	{
		// Arrange: the only purchase was billed in November.
		Note[] notes = { Purchase(100m, 1, "2026-11-10"), Note.ForInterest(AccountId, December, 5m) };

		// Act & Assert
		Assert.Equal((5m, 105m), (Statement(December, notes).Total, Statement(Date("2027-01-15"), notes).PreviousBalance));
	}

	[Fact]
	public void PreviousBalance_WhenRegisteredInterestIsNotOnAStatementDay_ShouldIgnoreIt()
	{
		// Arrange: left over from before the statement day of the card changed.
		Note[] notes = { Purchase(100m, 1, "2026-11-10"), Note.ForInterest(AccountId, Date("2026-11-20"), 5m) };

		// Act & Assert
		Assert.Equal(100m, Statement(December, notes).PreviousBalance);
	}

	[Fact]
	public void Update_WhenNoteChargesInterest_ShouldRejectAnotherType()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 8m, NoteType.Debit, December, "Intereses", AccountId, null, null, null, null, null, December);

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => note.Update(8m, NoteType.Credit, December, "Intereses", null, null));
	}

	[Theory]
	[InlineData("2026-12-15", "2026-11-15")]
	[InlineData("2026-12-16", "2026-12-15")]
	public void LastClosedDate_WhenTodayIsAroundTheStatementDate_ShouldExcludeTheOneOfToday(string today, string closingDate)
	{
		// Act & Assert
		Assert.Equal(Date(closingDate), Card.LastClosedDate(Date(today)));
	}
}
