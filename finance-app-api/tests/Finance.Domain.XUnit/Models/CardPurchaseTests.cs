using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CardPurchaseTests
{
	private static readonly RateInput Rate = new(2m, RateType.Monthly);
	/// <summary>Closes on the 15th.</summary>
	private static readonly CreditCard Card = new(Guid.NewGuid(), 15, 5, 5000000m, Rate, Rate);

	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	private static Note Note(decimal amount, int? instalments, string date = "2026-12-05", bool? advance = false, decimal? rate = 2m, string? description = "Nevera", NoteType type = NoteType.Debit, string? filingNumber = null)
		=> new(amount, type, Date(date), description, Card.Id, plan: new PlanInput(instalments, rate is null ? null : new RateInput(rate, RateType.Monthly), advance, filingNumber));

	private static CardPurchase Purchase(decimal amount, int instalments, string date = "2026-12-05", bool advance = false)
		=> new(Note(amount, instalments, date, advance), Card);

	[Fact]
	public void Instalments_WhenPurchaseIsDeferred_ShouldChargeProportionalInterestFirstAndOnTheBalanceAfterwards()
	{
		// Act: 10 days from the purchase to the first statement.
		CardPurchase purchase = Purchase(1200m, 3);

		// Assert: 1200 x 2 % x 10/30 = 8; 800 x 2 % = 16; 400 x 2 % = 8.
		Assert.Equal(
			new[]
			{
				new PurchaseInstalment(1, Date("2026-12-15"), 1200m, 400m, 8m),
				new PurchaseInstalment(2, Date("2027-01-15"), 800m, 400m, 16m),
				new PurchaseInstalment(3, Date("2027-02-15"), 400m, 400m, 8m)
			},
			purchase.Instalments);
		Assert.Equal((400m, 32m, 408m), (purchase.InstalmentAmount, purchase.TotalInterest, purchase.Instalments[0].Total));
	}

	[Theory]
	[InlineData(false, 0)]
	[InlineData(true, 8)]
	public void Instalments_WhenThereIsOne_ShouldChargeInterestOnlyToAnAdvance(bool advance, decimal interest)
	{
		// Act & Assert
		Assert.Equal(interest, Assert.Single(Purchase(1200m, 1, advance: advance).Instalments).Interest);
	}

	[Theory]
	[InlineData("2026-12-15", "2026-12-15", 0)]
	[InlineData("2026-12-16", "2027-01-15", 24)]
	public void Instalments_WhenPurchaseIsAroundTheStatementDate_ShouldBeBilledInTheRightOne(string date, string closingDate, decimal interest)
	{
		// Act
		PurchaseInstalment first = Purchase(1200m, 3, date).Instalments[0];

		// Assert
		Assert.Equal((Date(closingDate), interest), (first.ClosingDate, first.Interest));
	}

	[Theory]
	[InlineData(100, 3, 33.33, 33.34)]
	[InlineData(0.05, 10, 0, 0.05)]
	public void Instalments_WhenValueIsNotDivisible_ShouldAddUpToTheValue(decimal amount, int instalments, decimal instalment, decimal last)
	{
		// Act
		CardPurchase purchase = Purchase(amount, instalments);

		// Assert
		Assert.Equal((instalment, last), (purchase.InstalmentAmount, purchase.Instalments[^1].Amount));
		Assert.Equal(amount, purchase.Instalments.Sum(c => c.Amount));
	}

	[Theory]
	[InlineData("2026-12-15", 0, 1200)]
	[InlineData("2026-12-16", 1, 800)]
	[InlineData("2027-01-16", 2, 400)]
	[InlineData("2028-01-01", 3, 0)]
	public void OutstandingBalance_WhenStatementsClose_ShouldSubtractTheBilledInstalments(string today, int billed, decimal balance)
	{
		// Arrange
		CardPurchase purchase = Purchase(1200m, 3);

		// Act & Assert
		Assert.Equal((billed, balance), (purchase.BilledInstalments(Date(today)), purchase.OutstandingBalance(Date(today))));
	}

	[Fact]
	public void Constructor_WhenDebitHasNoPlan_ShouldBeOneInstalmentWithoutInterest()
	{
		// Act
		var purchase = new CardPurchase(new Note(50m, NoteType.Debit, Date("2026-12-05"), null, Card.Id), Card);

		// Assert
		Assert.Equal(new PurchaseInstalment(1, Date("2026-12-15"), 50m, 50m, 0m), Assert.Single(purchase.Instalments));
	}

	[Fact]
	public void Constructor_WhenNoteIsACreditOrOfAnotherAccount_ShouldThrow()
	{
		// Act & Assert
		Assert.Throws<ArgumentException>(() => new CardPurchase(new Note(50m, NoteType.Credit, Date("2026-12-05"), null, Card.Id), Card));
		Assert.Throws<ArgumentException>(() => new CardPurchase(new Note(50m, NoteType.Debit, Date("2026-12-05"), null, Guid.NewGuid()), Card));
	}

	[Fact]
	public void NoteConPlan_WhenDataIsMissing_ShouldReportEachField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => Note(100m, instalments: null, advance: null, rate: null, description: " "));

		// Assert: instalments, rate, type of the rate, advance and description.
		Assert.Equal(5, exception.Errors.Length);
	}

	[Theory]
	[InlineData(0, 2, NoteType.Debit, 1)]
	[InlineData(121, 2, NoteType.Debit, 1)]
	[InlineData(3, -1, NoteType.Debit, 1)]
	[InlineData(3, 6, NoteType.Debit, 1)]
	[InlineData(3, 2.1234567, NoteType.Debit, 1)]
	[InlineData(3, 2, NoteType.Credit, 1)]
	[InlineData(3, 2, NoteType.Debit, 51)]
	public void NoteConPlan_WhenDataIsInvalid_ShouldThrow(int instalments, decimal rate, NoteType type, int filingNumberLength)
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => Note(100m, instalments, rate: rate, type: type, filingNumber: new string('1', filingNumberLength)));
	}

	[Theory]
	[InlineData(28.5)]
	[InlineData(24.36)]
	[InlineData(0)]
	[InlineData(100)]
	public void NoteConPlan_WhenRateIsAnnual_ShouldStoreTheEquivalentMonthlyAndGiveBackTheAnnual(decimal annual)
	{
		// Act
		InstalmentPlan plan = PlanWithRate(new RateInput(annual, RateType.EffectiveAnnual));

		// Assert
		Assert.Equal(InterestRate.FromEffectiveAnnual(annual).Monthly, plan.MonthlyRate);
		Assert.Equal(annual, plan.EffectiveAnnualRate);
	}

	[Fact]
	public void NoteConPlan_WhenRateIsMonthly_ShouldKeepItAsTyped()
	{
		// Act & Assert
		Assert.Equal(2.123456m, PlanWithRate(new RateInput(2.123456m, RateType.Monthly)).MonthlyRate);
	}

	[Theory]
	[InlineData(100.01, RateType.EffectiveAnnual)]
	[InlineData(28.5, RateType.Monthly)]
	[InlineData(28.5, null)]
	[InlineData(28.5, (RateType)9)]
	public void NoteConPlan_WhenRateDoesNotFitItsType_ShouldThrow(decimal value, RateType? type)
	{
		// Act & Assert
		Assert.Single(Assert.Throws<ValidationSetException>(() => PlanWithRate(new RateInput(value, type))).Errors);
	}

	private static InstalmentPlan PlanWithRate(RateInput rate)
		=> new Note(100m, NoteType.Debit, Date("2026-12-05"), "Nevera", Card.Id, plan: new PlanInput(3, rate, false, null)).InstalmentPlan!;

	[Fact]
	public void Update_WhenNoteIsAPurchase_ShouldKeepThePlanAndWhatMakesItAPurchase()
	{
		// Arrange
		var note = new Note(Guid.NewGuid(), 100m, NoteType.Debit, Date("2026-12-05"), "Nevera", Card.Id, null, null, null, null, new InstalmentPlan(3, 2m, false, "R-1"));

		// Act
		note.Update(200m, NoteType.Debit, note.Date, "Nevera nueva", null, null);

		// Assert
		Assert.Equal(new InstalmentPlan(3, 2m, false, "R-1"), note.InstalmentPlan);
		Assert.Throws<ValidationSetException>(() => note.Update(200m, NoteType.Credit, note.Date, "Nevera", null, null));
		Assert.Throws<ValidationSetException>(() => note.Update(200m, NoteType.Debit, note.Date, null, null, null));
		note.Update(200m, NoteType.Debit, note.Date, "Nevera", null, null, new PlanInput(6, new RateInput(1.5m, RateType.Monthly), false, null));
		Assert.Equal(new InstalmentPlan(6, 1.5m, false, null), note.InstalmentPlan);
	}
}
