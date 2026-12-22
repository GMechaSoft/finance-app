using Finance.Application.Features.ScheduledMovements;

namespace Finance.Application.XUnit.Features;

public class ListScheduledMovementsQueryTests
{
	[Theory]
	[InlineData("2026-12", 2026, 12)]
	[InlineData("2027-01", 2027, 1)]
	public void FirstDayOfMonth_WhenMonthHasTheFormat_ShouldBeItsFirstDay(string month, int year, int number)
	{
		// Act & Assert
		Assert.Equal(new DateOnly(year, number, 1), new ListScheduledMovementsQuery(month).FirstDayOfMonth);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("2026-13")]
	[InlineData("12-2026")]
	[InlineData("2026-12-01")]
	public void FirstDayOfMonth_WhenMonthIsMissingOrHasAnotherFormat_ShouldBeNull(string? month)
	{
		// Act & Assert
		Assert.Null(new ListScheduledMovementsQuery(month).FirstDayOfMonth);
	}
}
