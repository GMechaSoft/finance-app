using Finance.Domain.Models;

namespace Finance.Application.Features.Loans;

/// <summary>Expected instalments of a loan, computed from its conditions.</summary>
public sealed record LoanScheduleDto
{
	/// <summary>Payment of every instalment but the last.</summary>
	public decimal RegularPayment { get; init; }
	/// <summary>What the last payment differs from the regular one: rounding, and months that are not 30 days long.</summary>
	public decimal FinalAdjustment { get; init; }
	/// <summary>Interest of the whole loan.</summary>
	public decimal TotalInterest { get; init; }
	/// <summary>Everything paid over the loan.</summary>
	public decimal TotalPaid { get; init; }
	/// <summary>Principal paid early.</summary>
	public decimal TotalPrepaid { get; init; }
	/// <summary>Every instalment, in order.</summary>
	public required IReadOnlyList<LoanInstalment> Instalments { get; init; }

	internal static LoanScheduleDto From(AmortizationSchedule schedule) => new()
	{
		RegularPayment = schedule.RegularPayment,
		FinalAdjustment = schedule.FinalAdjustment,
		TotalInterest = schedule.TotalInterest,
		TotalPaid = schedule.TotalPaid,
		TotalPrepaid = schedule.TotalPrepaid,
		Instalments = schedule.Instalments
	};
}
