using Finance.Application.Features.Rates;
using Finance.Domain.Models;

namespace Finance.Application.Features.Loans;

/// <summary>Conditions of a loan, with its regular payment and what it owes now.</summary>
public sealed record LoanDto
{
	/// <summary>What the loan is for.</summary>
	public LoanType Type { get; init; }
	/// <summary>Amount disbursed.</summary>
	public decimal Principal { get; init; }
	/// <summary>Date the money was disbursed.</summary>
	public DateOnly DisbursementDate { get; init; }
	/// <summary>Due date of the first instalment.</summary>
	public DateOnly FirstPaymentDate { get; init; }
	/// <summary>Day of the month on which instalments are due.</summary>
	public int PaymentDay { get; init; }
	/// <summary>Number of monthly instalments.</summary>
	public int InstalmentCount { get; init; }
	/// <summary>How the instalments are computed.</summary>
	public AmortizationMethod Method { get; init; }
	/// <summary>Interest rate in its three forms.</summary>
	public required RateDto Rate { get; init; }
	/// <summary>Whether the rate follows a market index.</summary>
	public bool IsVariableRate { get; init; }
	/// <summary>Index of a variable rate; absent for a fixed rate.</summary>
	public RateIndex? RateIndex { get; init; }
	/// <summary>Points over the index; absent for a fixed rate.</summary>
	public decimal? Spread { get; init; }
	/// <summary>How the interest of a period is computed from its days.</summary>
	public DayCountBasis DayCountBasis { get; init; }
	/// <summary>Decimal places to which the bank rounds.</summary>
	public int RoundingDecimals { get; init; }
	/// <summary>Expected payment of every instalment but the last.</summary>
	public decimal RegularPayment { get; init; }
	/// <summary>What the account says is owed now.</summary>
	public decimal OwedBalance { get; init; }

	internal static LoanDto From(Account account, Loan loan) => new()
	{
		Type = loan.Type,
		Principal = loan.Principal,
		DisbursementDate = loan.DisbursementDate,
		FirstPaymentDate = loan.FirstPaymentDate,
		PaymentDay = loan.PaymentDay,
		InstalmentCount = loan.InstalmentCount,
		Method = loan.Method,
		Rate = RateDto.From(loan.Rate),
		IsVariableRate = loan.IsVariableRate,
		RateIndex = loan.RateIndex,
		Spread = loan.Spread,
		DayCountBasis = loan.DayCountBasis,
		RoundingDecimals = loan.RoundingDecimals,
		RegularPayment = new AmortizationSchedule(loan).RegularPayment,
		OwedBalance = account.OwedBalance
	};
}
