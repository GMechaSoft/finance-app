using Finance.Domain.Models;
using MediatR;

namespace Finance.Application.Features.Loans;

/// <summary>Stores the conditions of a loan, or replaces them. Any field may be missing: the validators report it.</summary>
public sealed record SaveLoanCommand : IRequest<LoanDto>
{
	/// <summary>Account of the loan; the route sets it.</summary>
	public Guid AccountId { get; init; }
	/// <summary>What the loan is for (required).</summary>
	public LoanType? Type { get; init; }
	/// <summary>Amount disbursed (required, more than 0).</summary>
	public decimal? Principal { get; init; }
	/// <summary>Date the money was disbursed (required).</summary>
	public DateOnly? DisbursementDate { get; init; }
	/// <summary>Due date of the first instalment, after the disbursement (required).</summary>
	public DateOnly? FirstPaymentDate { get; init; }
	/// <summary>Day of the month on which instalments are due, from 1 to 31 (required).</summary>
	public int? PaymentDay { get; init; }
	/// <summary>Number of monthly instalments (required).</summary>
	public int? InstalmentCount { get; init; }
	/// <summary>How the instalments are computed (required).</summary>
	public AmortizationMethod? Method { get; init; }
	/// <summary>Interest rate: effective annual, monthly or nominal annual (required).</summary>
	public RateInput? Rate { get; init; }
	/// <summary>Whether the rate follows a market index (required).</summary>
	public bool? IsVariableRate { get; init; }
	/// <summary>Index of a variable rate; only for a variable rate.</summary>
	public RateIndex? RateIndex { get; init; }
	/// <summary>Points over the index of a variable rate; only for a variable rate.</summary>
	public decimal? Spread { get; init; }
	/// <summary>How the interest of a period is computed from its days (required).</summary>
	public DayCountBasis? DayCountBasis { get; init; }
	/// <summary>Decimal places to which the bank rounds, from 0 to 2 (required).</summary>
	public int? RoundingDecimals { get; init; }

	internal LoanInput ToInput()
		=> new(Type, Principal, DisbursementDate, FirstPaymentDate, PaymentDay, InstalmentCount, Method, Rate, IsVariableRate, RateIndex, Spread, DayCountBasis, RoundingDecimals);
}
