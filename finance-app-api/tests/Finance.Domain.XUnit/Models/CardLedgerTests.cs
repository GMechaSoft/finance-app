using Finance.Domain.Models;

namespace Finance.Domain.XUnit.Models;

public class CardLedgerTests
{
	private static readonly RateInput Rate = new(2m, RateType.Monthly);
	/// <summary>Closes on the 15th.</summary>
	private static readonly CreditCard Card = new(Guid.NewGuid(), 15, 5, 5000000m, Rate, Rate);

	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	/// <summary>A purchase at 2 % a month.</summary>
	private static Note Purchase(decimal amount, int instalments, string date)
		=> new(Guid.NewGuid(), amount, NoteType.Debit, Date(date), "Nevera", Card.Id, null, null, null, null,
			new InstalmentPlan(instalments, 2m, isAdvance: false, filingNumber: null));

	private static Note Payment(decimal amount, string date) => new(amount, NoteType.Credit, Date(date), "Pago", Card.Id);

	[Fact]
	public void Payment_WhenItOnlyCoversWhatWasBilled_ShouldLeaveTheInstalmentsAsTheyWere()
	{
		// Arrange
		Note purchase = Purchase(1200m, 3, "2026-12-05");

		// Act
		var ledger = new CardLedger(Card, [purchase, Payment(408m, "2026-12-30")]);

		// Assert
		Assert.Equal(new CardPurchase(purchase, Card).Instalments, Assert.Single(ledger.Purchases).Instalments);
	}

	[Fact]
	public void Payment_WhenItExceedsWhatWasBilled_ShouldShortenThePurchaseAndKeepTheInstalment()
	{
		// Act: 408 cover the first statement and 400 pay principal 15 days into the next period.
		var ledger = new CardLedger(Card, [Purchase(1200m, 3, "2026-12-05"), Payment(808m, "2026-12-30")]);

		// Assert: interest of 400 for a month, plus 400 for half of one.
		CardPurchase purchase = Assert.Single(ledger.Purchases);
		Assert.Equal(new PurchaseInstalment(2, Date("2027-01-15"), 400m, 400m, 12m, 400m), purchase.Instalments[1]);
		Assert.Equal(2, purchase.Instalments.Count);
		Assert.Equal((0m, 400m), (purchase.OutstandingBalance(Date("2027-01-16")), purchase.Prepaid));
	}

	[Fact]
	public void Payment_WhenTheRegisteredInterestDiffers_ShouldPayPrincipalWithWhatExceedsIt()
	{
		// Arrange: 408 were computed for the first statement and the bank charged 407.
		Note interest = Note.ForInterest(Card.Id, Date("2026-12-15"), 7m);

		// Act
		var ledger = new CardLedger(Card, [Purchase(1200m, 3, "2026-12-05"), interest, Payment(807m, "2026-12-30")]);

		// Assert
		Assert.Equal(400m, Assert.Single(ledger.Purchases).Prepaid);
	}

	[Fact]
	public void Payment_WhenThereAreSeveralPurchases_ShouldPayTheOldestFirst()
	{
		// Arrange: nothing billed yet.
		Note newer = Purchase(600m, 3, "2026-12-08");
		Note older = Purchase(500m, 5, "2026-12-02");

		// Act
		var ledger = new CardLedger(Card, [newer, older, Payment(700m, "2026-12-10")]);

		// Assert
		Assert.Equal([(older.Id, 500m), (newer.Id, 200m)], ledger.Purchases.OrderBy(purchase => purchase.Note.Date).Select(purchase => (purchase.Note.Id, purchase.Prepaid)));
	}

	[Fact]
	public void Payment_WhenItExceedsEverything_ShouldStayInFavour()
	{
		// Act
		var statement = new CardStatement(Card, [Purchase(100m, 1, "2026-12-05"), Payment(150m, "2026-12-10"), Purchase(80m, 1, "2026-12-20")], Date("2027-01-15"));

		// Assert: the 50 left over pay part of the later purchase.
		Assert.Equal((-50m, 80m, 30m), (statement.PreviousBalance, statement.Total, statement.Pending));
	}

	[Fact]
	public void Statement_WhenAPaymentPaidPrincipalEarly_ShouldStillAskForWhatWasBilledBefore()
	{
		// Arrange: before the first statement closes, 800 pay principal.
		Note[] notes = [Purchase(1200m, 3, "2026-12-05"), Payment(800m, "2026-12-10")];

		// Act
		var statement = new CardStatement(Card, notes, Date("2026-12-15"));

		// Assert: what is left of the principal is billed, with the interest of the 800 until the day they were paid.
		Assert.Equal((0m, 400m, 400m), (statement.Paid, statement.InstalmentsAmount, statement.Pending - statement.Interest));
		Assert.Equal(5.33m, statement.Interest);
	}
}
