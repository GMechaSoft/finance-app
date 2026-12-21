using Finance.Domain.Models;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.XUnit.Models;

public class CreditCardTests
{
	private static readonly RateInput Annual = new(26.824179m, RateType.EffectiveAnnual);
	private static readonly RateInput Monthly = new(2m, RateType.Monthly);

	private static CreditCard Card(int closingDate = 15, int dueDate = 5, decimal creditLimit = 1000m)
		=> new(Guid.NewGuid(), closingDate, dueDate, creditLimit, Annual, Monthly);

	private static DateOnly Date(string iso) => DateOnly.ParseExact(iso, "yyyy-MM-dd");

	[Theory]
	[InlineData(2, 26.824179)]
	[InlineData(0, 0)]
	[InlineData(1.5, 19.561817)]
	[InlineData(2.1734, 29.435721)]
	public void InterestRate_WhenMonthly_ShouldConvertToAnnualAndBack(decimal monthly, decimal annual)
	{
		// Act
		var rate = InterestRate.FromMonthly(monthly);

		// Assert
		Assert.Equal(annual, rate.EffectiveAnnual, 4);
		Assert.Equal(monthly, rate.Monthly);
	}

	[Fact]
	public void InterestRate_WhenAnnualIsTypedAsMonthly_ShouldBeRejected()
	{
		// Act & Assert: 28 % a month is more than 1800 % a year.
		Assert.Throws<ValidationSetException>(() => new CreditCard(Guid.NewGuid(), 15, 5, 1000m, new RateInput(28m, RateType.Monthly), Monthly));
	}

	[Fact]
	public void Constructor_WhenDataIsValid_ShouldKeepTheAccountIdAndBothRates()
	{
		// Arrange
		var accountId = Guid.NewGuid();

		// Act
		var card = new CreditCard(accountId, 31, 15, 5000000m, Annual, Monthly);

		// Assert: both were typed in a different way and are the same rate.
		Assert.Equal((accountId, 31, 15, 5000000m), (card.Id, card.ClosingDay, card.PaymentDueDay, card.CreditLimit));
		Assert.Equal(2m, card.PurchaseRate.Monthly);
		Assert.Equal(card.PurchaseRate, card.AdvanceRate);
	}

	[Fact]
	public void Constructor_WhenEverythingIsMissing_ShouldReportEachField()
	{
		// Act
		var exception = Assert.Throws<ValidationSetException>(() => new CreditCard(null, null, null, null, null, null));

		// Assert: the id, two days, the limit, and the value and type of both rates.
		Assert.Equal(8, exception.Errors.Length);
	}

	[Theory]
	[InlineData(0, 5, 100)]
	[InlineData(32, 5, 100)]
	[InlineData(15, 0, 100)]
	[InlineData(15, 5, 0)]
	[InlineData(15, 5, 10.001)]
	public void Update_WhenDataIsInvalid_ShouldThrowAndChangeNothing(int closingDate, int dueDate, decimal creditLimit)
	{
		// Arrange
		CreditCard card = Card();

		// Act & Assert
		Assert.Throws<ValidationSetException>(() => card.Update(closingDate, dueDate, creditLimit, Annual, Annual));
		Assert.Equal((15, 5, 1000m), (card.ClosingDay, card.PaymentDueDay, card.CreditLimit));
	}

	[Theory]
	[InlineData(-300, 700)]
	[InlineData(0, 1000)]
	[InlineData(50, 1000)]
	[InlineData(-1200, -200)]
	public void AvailableCredit_WhenBalanceIsKnown_ShouldSubtractOnlyWhatIsOwed(decimal balance, decimal available)
	{
		// Arrange
		var account = new Account(Guid.NewGuid(), "Tarjeta", AccountType.Credit, Guid.NewGuid(), balance, Currency.COP, Guid.NewGuid(), new DateOnly(2026, 12, 15), null);

		// Act & Assert
		Assert.Equal(available, Card().AvailableCredit(account));
	}

	[Theory]
	[InlineData(15, "2026-12-15", "2026-12-15")]
	[InlineData(15, "2026-12-16", "2027-01-15")]
	[InlineData(31, "2027-02-10", "2027-02-28")]
	[InlineData(31, "2027-03-01", "2027-03-31")]
	public void ClosingDateFor_WhenDateIsGiven_ShouldReturnTheStatementThatBillsIt(int day, string date, string closingDate)
	{
		// Act & Assert
		Assert.Equal(Date(closingDate), Card(day).ClosingDateFor(Date(date)));
	}

	[Fact]
	public void NextClosingDate_WhenAShortMonthIsCrossed_ShouldReturnToTheDayOfTheCard()
	{
		// Arrange
		CreditCard card = Card(31);

		// Act
		DateOnly february = card.NextClosingDate(Date("2027-01-31"));

		// Assert
		Assert.Equal(Date("2027-02-28"), february);
		Assert.Equal(Date("2027-03-31"), card.NextClosingDate(february));
		Assert.Equal(Date("2027-01-31"), card.PreviousClosingDate(february));
	}

	[Theory]
	[InlineData(15, 5, "2026-12-15", "2027-01-05")]
	[InlineData(5, 25, "2026-12-05", "2026-12-25")]
	[InlineData(15, 15, "2026-12-15", "2027-01-15")]
	public void PaymentDueDate_WhenStatementCloses_ShouldBeTheNextPaymentDay(int closingDate, int dueDate, string date, string expected)
	{
		// Act & Assert
		Assert.Equal(Date(expected), Card(closingDate, dueDate).PaymentDueDate(Date(date)));
	}
}
