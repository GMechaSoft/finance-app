using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class PrepaymentTests
{
	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	private static Loan Loan()
		=> new(Guid.NewGuid(), LoanType.Personal, 1_000_000m, Date("2026-01-15"), Date("2026-02-15"), 15, 12, AmortizationMethod.FixedInstalment,
			InterestRate.FromMonthly(2m), null, null, DayCountBasis.Thirty360, 0);

	private static Note Abono(Loan loan, decimal amount, string date, PrepaymentEffect effect)
		=> Note.ForPrepayment(loan.Id, effect, amount, Date(date), comment: null);

	[Fact]
	public void Schedule_WhenTermIsReduced_ShouldKeepThePaymentAndEndEarlier()
	{
		// Arrange
		Loan loan = Loan();

		// Act: half a period after the first payment.
		var schedule = new AmortizationSchedule(loan, [Abono(loan, 400_000m, "2026-03-01", PrepaymentEffect.ReduceTerm)]);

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
		var schedule = new AmortizationSchedule(loan, [Abono(loan, 400_000m, "2026-03-01", PrepaymentEffect.ReduceInstalment)]);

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
		var schedule = new AmortizationSchedule(loan, [Abono(loan, 925_440m, "2026-03-01", PrepaymentEffect.ReduceTerm)]);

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
		Assert.Throws<ValidationSetException>(() => Note.ForPrepayment(Guid.NewGuid(), effect, amount, Date(date), null));
	}
}
