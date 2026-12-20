using Finance.Domain.Models;

namespace Finance.Domain.XUnit.Models;

public class AmortizationScheduleTests
{
	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	private static Loan Loan(
		decimal monthlyRate = 2m, int roundingDecimals = 0, string disbursement = "2026-01-15", string firstPayment = "2026-02-15", int paymentDay = 15,
		DayCountBasis basis = DayCountBasis.Thirty360, decimal principal = 1_000_000m, int instalments = 12)
		=> new(Guid.NewGuid(), LoanType.Personal, principal, Date(disbursement), Date(firstPayment), paymentDay, instalments, AmortizationMethod.FixedInstalment,
			InterestRate.FromMonthly(monthlyRate), null, null, basis, roundingDecimals);

	[Fact]
	public void Constructor_WhenFirstPeriodIsAMonth_ShouldGiveTheFrenchInstalmentRoundedToThePeso()
	{
		// Act
		var schedule = new AmortizationSchedule(Loan());

		// Assert: C = P · i / (1 − (1 + i)^−n) = 94 559.60, rounded to the peso.
		Assert.Equal(94_560m, schedule.RegularPayment);
		Assert.Equal(new LoanInstalment(1, Date("2026-02-15"), 30, 1_000_000m, 94_560m, 20_000m, 74_560m, 925_440m), schedule.Instalments[0]);
		Assert.Equal(new LoanInstalment(2, Date("2026-03-15"), 30, 925_440m, 94_560m, 18_509m, 76_051m, 849_389m), schedule.Instalments[1]);
		Assert.Equal(new LoanInstalment(12, Date("2027-01-15"), 30, 92_701m, 94_555m, 1_854m, 92_701m, 0m), schedule.Instalments[^1]);
		Assert.Equal((134_715m, -5m), (schedule.TotalInterest, schedule.FinalAdjustment));
	}

	[Fact]
	public void Constructor_WhenRoundedToCents_ShouldKeepEveryCentOfThePrincipal()
	{
		// Act
		var schedule = new AmortizationSchedule(Loan(roundingDecimals: 2));

		// Assert
		Assert.Equal((94_559.60m, 134_715.17m, -0.03m), (schedule.RegularPayment, schedule.TotalInterest, schedule.FinalAdjustment));
		Assert.Equal(1_000_000m, schedule.Instalments.Sum(instalment => instalment.Principal));
		Assert.Equal(schedule.TotalInterest + 1_000_000m, schedule.TotalPaid);
	}

	[Fact]
	public void Constructor_WhenFirstPeriodIsLonger_ShouldChargeItsDaysInTheFirstInstalmentAndRaiseThePayment()
	{
		// Act: 46 days on the monthly rate.
		var schedule = new AmortizationSchedule(Loan(disbursement: "2026-01-10", firstPayment: "2026-02-25", paymentDay: 25, basis: DayCountBasis.ActualDaysMonthlyRate));

		// Assert: C = P · (1 + i·46/30) · (1 + i)^11 · i / ((1 + i)^12 − 1) = 95 548.46.
		Assert.Equal(95_548m, schedule.RegularPayment);
		Assert.Equal((46, 30_667m, 64_881m), (schedule.Instalments[0].Days, schedule.Instalments[0].Interest, schedule.Instalments[0].Principal));
		Assert.Equal(0m, schedule.Instalments[^1].ClosingBalance);
	}

	[Fact]
	public void Constructor_WhenBasisCountsActualDays_ShouldChargeEachMonthByItsLength()
	{
		// Act
		var schedule = new AmortizationSchedule(Loan(basis: DayCountBasis.ActualDaysMonthlyRate));

		// Assert: January has 31 days and from February 15 to March 15 there are 28.
		(LoanInstalment january, LoanInstalment february) = (schedule.Instalments[0], schedule.Instalments[1]);
		Assert.Equal((31, 20_667m), (january.Days, january.Interest));
		Assert.Equal((28, decimal.Round(february.OpeningBalance * 0.02m * 28 / 30, 0, MidpointRounding.AwayFromZero)), (february.Days, february.Interest));
		Assert.Equal(0m, schedule.Instalments[^1].ClosingBalance);
	}

	[Fact]
	public void Constructor_WhenBasisIsEffectiveAnnualOnActualDays_ShouldCompoundTheDays()
	{
		// Act
		var schedule = new AmortizationSchedule(Loan(basis: DayCountBasis.ActualDaysEffectiveAnnual));

		// Assert: 31 days of January, compounded from 26.824179 % a year.
		decimal expected = decimal.Round(1_000_000m * (decimal)(Math.Pow(1.26824179, 31d / 365) - 1), 0, MidpointRounding.AwayFromZero);
		Assert.Equal((31, expected), (schedule.Instalments[0].Days, schedule.Instalments[0].Interest));
	}

	[Fact]
	public void Constructor_WhenRateIsZero_ShouldSplitThePrincipalEvenly()
	{
		// Act
		var schedule = new AmortizationSchedule(Loan(monthlyRate: 0m, principal: 1_200m));

		// Assert
		Assert.All(schedule.Instalments, instalment => Assert.Equal((100m, 0m), (instalment.Payment, instalment.Interest)));
	}

	[Theory]
	[InlineData("2026-01-15", "2026-03-15", 60)]
	[InlineData("2026-01-31", "2026-02-28", 28)]
	[InlineData("2026-01-30", "2026-03-31", 60)]
	[InlineData("2026-12-20", "2027-01-05", 15)]
	public void DaysBetween_WhenThirty360_ShouldCountMonthsOf30Days(string from, string to, int days)
	{
		// Act & Assert
		Assert.Equal(days, AmortizationSchedule.DaysBetween(Date(from), Date(to), DayCountBasis.Thirty360));
	}

	[Fact]
	public void Constructor_WhenThirty360AndPaymentDayIsTheLastOne_ShouldChargeAWholeMonthEveryTime()
	{
		// Act
		var schedule = new AmortizationSchedule(Loan(disbursement: "2026-01-31", firstPayment: "2026-02-28", paymentDay: 31));

		// Assert: the first period is 28 days in 30E/360; the others are whole months, February included.
		Assert.Equal(28, schedule.Instalments[0].Days);
		Assert.All(schedule.Instalments.Skip(1), instalment => Assert.Equal(30, instalment.Days));
	}
}
