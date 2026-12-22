using System.Globalization;
using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

/// <summary>
/// Gets the plans of the authenticated user, oldest first. <paramref name="Month"/> (<c>yyyy-MM</c>) keeps those of a
/// month, <paramref name="AccountId"/> those that use an account as origin or destination, and <paramref name="Done"/>
/// only the done or only the pending ones. A missing filter does not restrict.
/// </summary>
public sealed record ListScheduledMovementsQuery(string? Month = null, Guid? AccountId = null, bool? Done = null) : IRequest<ScheduledMovementDto[]>
{
	/// <summary>Format of <see cref="Month"/>.</summary>
	public const string MonthFormat = "yyyy-MM";

	/// <summary>First day of <see cref="Month"/>; <see langword="null"/> when it is missing or does not have the format.</summary>
	public DateOnly? FirstDayOfMonth
		=> DateOnly.TryParseExact(Month, MonthFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? day : null;
}
