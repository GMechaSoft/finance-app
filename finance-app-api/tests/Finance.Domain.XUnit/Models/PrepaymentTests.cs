using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class PrepaymentTests
{
	private static readonly RateInput Rate = new(2m, RateType.Monthly);
	/// <summary>Closes on the 15th.</summary>
	private static readonly CreditCard Card = new(Guid.NewGuid(), 15, 5, 5000000m, Rate, Rate);

	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	/// <summary>1200 in 3 instalments at 2 % a month, bought on 5 December: rehydrated, so it has an id.</summary>
	private static Note Purchase(int instalments = 3, decimal amount = 1200m)
		=> new(Guid.NewGuid(), amount, NoteType.Debit, Date("2026-12-05"), "Nevera", Card.Id, null, null, null, null,
			new InstalmentPlan(instalments, 2m, isAdvance: false, filingNumber: null));

	private static Note Abono(Note purchase, decimal amount, string date, PrepaymentEffect effect = PrepaymentEffect.ReduceTerm)
		=> Note.ForPrepayment(Card.Id, purchase.Id, effect, amount, Date(date), comment: null);

	private static Loan Loan()
		=> new(Guid.NewGuid(), LoanType.Personal, 1_000_000m, Date("2026-01-15"), Date("2026-02-15"), 15, 12, AmortizationMethod.FixedInstalment,
			InterestRate.FromMonthly(2m), null, null, DayCountBasis.Thirty360, 0);

	private static Note LoanAbono(Loan loan, decimal amount, string date, PrepaymentEffect effect)
		=> Note.ForPrepayment(loan.Id, purchaseId: null, effect, amount, Date(date), comment: null);

	[Fact]
	public void CardPurchase_WhenPaidInFullEarly_ShouldChargeInterestOnlyUntilThatDayAndEnd()
	{
		// Arrange: after the first statement 800 are left; they are paid 15 days into the next period.
		Note purchase = Purchase();

		// Act
		var computed = new CardPurchase(purchase, Card, [Abono(purchase, 800m, "2026-12-30")]);

		// Assert: 800 x 2 % x 15/30 = 8.
		Assert.Equal(new PurchaseInstalment(2, Date("2027-01-15"), 0m, 0m, 8m, 800m), computed.Instalments[1]);
		Assert.Equal(2, computed.Instalments.Count);
		Assert.Equal((0m, 800m), (computed.OutstandingBalance(Date("2026-12-31")), computed.Prepaid));
	}

	[Theory]
	[InlineData(PrepaymentEffect.ReduceTerm, 400, 2)]
	[InlineData(PrepaymentEffect.ReduceInstalment, 200, 3)]
	public void CardPurchase_WhenPartlyPaidEarly_ShouldShortenItOrLowerTheInstalment(PrepaymentEffect effect, decimal instalment, int count)
	{
		// Arrange
		Note purchase = Purchase();

		// Act: 400 of the 800 left after the first statement.
		var computed = new CardPurchase(purchase, Card, [Abono(purchase, 400m, "2026-12-30", effect)]);

		// Assert: interest of 400 for a month, plus 400 for half of one.
		Assert.Equal((instalment, count), (computed.InstalmentAmount, computed.Instalments.Count(line => line.Amount > 0m)));
		Assert.Equal(12m, computed.Instalments[1].Interest);
		Assert.Equal(800m, computed.Prepaid + computed.Instalments.Skip(1).Sum(line => line.Amount));
		// What the first statement billed does not change.
		Assert.Equal(new PurchaseInstalment(1, Date("2026-12-15"), 1200m, 400m, 8m), computed.Instalments[0]);
	}

	[Fact]
	public void CardStatement_WhenThereIsAnEarlyPayment_ShouldNotCountItAsPayingWhatWasBilled()
	{
		// Arrange
		Note purchase = Purchase();
		Note abono = Abono(purchase, 800m, "2026-12-30");

		// Act
		var statement = new CardStatement(Card, [purchase, abono], Date("2026-12-15"));

		// Assert: the first instalment and its interest are still pending.
		Assert.Equal((408m, 0m), (statement.Pending, statement.Paid));
	}

	[Fact]
	public void Schedule_WhenTermIsReduced_ShouldKeepThePaymentAndEndEarlier()
	{
		// Arrange
		Loan loan = Loan();

		// Act: half a period after the first payment.
		var schedule = new AmortizationSchedule(loan, [LoanAbono(loan, 400_000m, "2026-03-01", PrepaymentEffect.ReduceTerm)]);

		// Assert
		Assert.True(schedule.Instalments.Count < 12);
		Assert.All(schedule.Instalments.SkipLast(1), line => Assert.Equal(94_560m, line.Payment));
		Assert.Equal(400_000m, schedule.TotalPrepaid);
		Assert.Equal(1_000_000m, schedule.TotalPrepaid + schedule.Instalments.Sum(line => line.Principal));
		Assert.Equal(0m, schedule.Instalments[^1].ClosingBalance);
		// 925 440 x 2 % x 16/30 + 525 440 x 2 % x 14/30.
		Assert.Equal(14_775m, schedule.Instalments[1].Interest);
	}

	[Fact]
	public void Schedule_WhenInstalmentIsReduced_ShouldKeepTheCountAndLowerThePayment()
	{
		// Arrange
		Loan loan = Loan();

		// Act
		var schedule = new AmortizationSchedule(loan, [LoanAbono(loan, 400_000m, "2026-03-01", PrepaymentEffect.ReduceInstalment)]);

		// Assert
		Assert.Equal(12, schedule.Instalments.Count);
		Assert.True(schedule.Instalments[1].Payment < 94_560m);
		Assert.Equal(1_000_000m, schedule.TotalPrepaid + schedule.Instalments.Sum(line => line.Principal));
		Assert.True(schedule.TotalInterest < new AmortizationSchedule(loan).TotalInterest);
	}

	[Fact]
	public void Schedule_WhenEverythingIsPaidEarly_ShouldEndWithTheInterestOfThoseDays()
	{
		// Arrange
		Loan loan = Loan();

		// Act
		var schedule = new AmortizationSchedule(loan, [LoanAbono(loan, 925_440m, "2026-03-01", PrepaymentEffect.ReduceTerm)]);

		// Assert: 925 440 x 2 % x 16/30.
		Assert.Equal(2, schedule.Instalments.Count);
		Assert.Equal((9_871m, 0m, 925_440m), (schedule.Instalments[1].Payment, schedule.Instalments[1].Principal, schedule.Instalments[1].Prepaid));
		Assert.Equal(0m, schedule.FinalAdjustment);
	}

	[Theory]
	[InlineData(null, 100, "2026-01-01")]
	[InlineData(PrepaymentEffect.ReduceTerm, 0, "2026-01-01")]
	[InlineData((PrepaymentEffect)9, 100, "2026-01-01")]
	public void ForPrepayment_WhenAValueIsNotValid_ShouldThrow(PrepaymentEffect? effect, decimal amount, string date)
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => Note.ForPrepayment(Card.Id, null, effect, amount, Date(date), null));
	}
}
