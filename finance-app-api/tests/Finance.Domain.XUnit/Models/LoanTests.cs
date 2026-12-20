using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class LoanTests
{
	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	private static LoanInput Conditions(
		string disbursement = "2026-01-15", string firstPayment = "2026-02-15", int paymentDay = 15,
		bool variable = false, RateIndex? index = null, decimal? spread = null)
		=> new(LoanType.Personal, 1_000_000m, Date(disbursement), Date(firstPayment), paymentDay, 12, AmortizationMethod.FixedInstalment,
			new RateInput(24m, RateType.NominalAnnual), variable, index, spread, DayCountBasis.Thirty360, 0);

	[Theory]
	[InlineData(24, 2, 26.824179)]
	[InlineData(18.1234, 1.510283, 19.707257)]
	[InlineData(0, 0, 0)]
	public void InterestRate_WhenNominalAnnual_ShouldConvertToTheOthersAndBack(decimal nominal, decimal monthly, decimal annual)
	{
		// Act
		var rate = InterestRate.FromNominalAnnual(nominal);

		// Assert
		Assert.Equal((monthly, nominal), (rate.Monthly, rate.NominalAnnual));
		Assert.Equal(annual, rate.EffectiveAnnual, 5);
	}

	[Fact]
	public void InterestRate_WhenNominalAnnualHasMoreThanFourDecimals_ShouldBeRejected()
	{
		// Arrange
		var set = new ValidationSet("x");

		// Act
		InterestRate.Validate(set, new RateInput(18.12345m, RateType.NominalAnnual), "Tasa");

		// Assert
		Assert.False(set.IsValid);
	}

	[Fact]
	public void Constructor_WhenConditionsAreValid_ShouldKeepThemWithAFixedRate()
	{
		// Arrange
		var accountId = Guid.NewGuid();

		// Act
		var loan = new Loan(accountId, Conditions());

		// Assert
		Assert.Equal((accountId, 1_000_000m, 2m, false, (RateIndex?)null, (decimal?)null),
			(loan.Id, loan.Principal, loan.Rate.Monthly, loan.IsVariableRate, loan.RateIndex, loan.Spread));
	}

	[Fact]
	public void Constructor_WhenEverythingIsMissing_ShouldReportEachField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new Loan(null, null));

		// Assert: id, type, method, basis, principal, instalments, rounding, rate value and type, two dates, payment day, variable flag.
		Assert.Equal(13, exception.Errors.Length);
	}

	[Theory]
	[InlineData("2026-01-15", "2026-01-15", 15)]
	[InlineData("2026-01-15", "2026-01-10", 10)]
	[InlineData("2026-01-15", "2027-02-15", 15)]
	[InlineData("2026-01-15", "2026-02-15", 20)]
	[InlineData("2026-01-15", "2026-02-27", 31)]
	public void Constructor_WhenFirstPaymentIsOutOfPlace_ShouldBeRejected(string disbursement, string firstPayment, int paymentDay)
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new Loan(Guid.NewGuid(), Conditions(disbursement, firstPayment, paymentDay)));
	}

	[Fact]
	public void Constructor_WhenPaymentDayIsPastTheEndOfTheMonth_ShouldAcceptTheLastDay()
	{
		// Act
		var loan = new Loan(Guid.NewGuid(), Conditions("2026-01-31", "2026-02-28", 31));

		// Assert
		Assert.Equal(new[] { Date("2026-02-28"), Date("2026-03-31"), Date("2026-04-30") }, new[] { loan.DueDate(1), loan.DueDate(2), loan.DueDate(3) });
	}

	[Theory]
	[InlineData(false, RateIndex.Ibr, null)]
	[InlineData(false, null, 2.5)]
	[InlineData(true, null, 2.5)]
	[InlineData(true, RateIndex.Ibr, null)]
	public void Constructor_WhenIndexAndSpreadDoNotMatchTheKindOfRate_ShouldBeRejected(bool variable, RateIndex? index, double? spread)
	{
		// Act & Assert
		Assert.Throws<ValidationSetException>(() => new Loan(Guid.NewGuid(), Conditions(variable: variable, index: index, spread: (decimal?)spread)));
	}

	[Fact]
	public void Constructor_WhenRateIsVariable_ShouldKeepItsIndexAndSpread()
	{
		// Act
		var loan = new Loan(Guid.NewGuid(), Conditions(variable: true, index: RateIndex.Ibr, spread: 8.5m));

		// Assert
		Assert.Equal((true, RateIndex.Ibr, 8.5m), (loan.IsVariableRate, loan.RateIndex, loan.Spread));
	}

	[Fact]
	public void Update_WhenConditionsAreInvalid_ShouldThrowAndChangeNothing()
	{
		// Arrange
		var loan = new Loan(Guid.NewGuid(), Conditions());

		// Act
		Assert.Throws<ValidationSetException>(() => loan.Update(Conditions() with { Principal = 0m, InstalmentCount = 24 }));

		// Assert
		Assert.Equal((1_000_000m, 12), (loan.Principal, loan.InstalmentCount));
	}
}
