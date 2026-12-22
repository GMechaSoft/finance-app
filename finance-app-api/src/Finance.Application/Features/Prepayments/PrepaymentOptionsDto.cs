using Finance.Domain.Models;

namespace Finance.Application.Features.Prepayments;

/// <summary>The two ways of applying an early payment, next to not making it.</summary>
public sealed record PrepaymentOptionsDto
{
	/// <summary>Most that can be paid early on that date.</summary>
	public decimal Available { get; init; }
	/// <summary>What is left without the payment.</summary>
	public required PlanOutlook Current { get; init; }
	/// <summary>What is left with fewer instalments.</summary>
	public required PlanOutlook ReduceTerm { get; init; }
	/// <summary>What is left with smaller instalments.</summary>
	public required PlanOutlook ReduceInstalment { get; init; }

	internal static PrepaymentOptionsDto From(PrepaymentOptions options) => new()
	{
		Available = options.Available,
		Current = options.Current,
		ReduceTerm = options.ReduceTerm,
		ReduceInstalment = options.ReduceInstalment
	};
}
