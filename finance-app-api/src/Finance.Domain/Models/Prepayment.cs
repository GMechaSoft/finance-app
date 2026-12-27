namespace Finance.Domain.Models
{
	/// <summary>What an extra payment to the principal of a loan changes in what is left to pay.</summary>
	public enum PrepaymentEffect : short
	{
		/// <summary>The instalment stays and there are fewer of them.</summary>
		ReduceTerm = 1,
		/// <summary>The number of instalments stays and each one is smaller.</summary>
		ReduceInstalment = 2,
	}

	/// <summary>What is left to pay of a loan from a date on.</summary>
	/// <param name="InstalmentsLeft">Instalments that still pay principal.</param>
	/// <param name="NextInstalment">Whole payment of the next of them.</param>
	/// <param name="RemainingInterest">Interest still to be charged.</param>
	/// <param name="LastDate">Due date of the last instalment that pays principal; null when none is left.</param>
	public sealed record PlanOutlook(int InstalmentsLeft, decimal NextInstalment, decimal RemainingInterest, DateOnly? LastDate);

	/// <summary>The two ways of applying an extra payment, next to not making it, to choose before saving.</summary>
	/// <param name="Available">Most principal that can be paid early on that date.</param>
	/// <param name="Current">What is left without the payment.</param>
	/// <param name="ReduceTerm">What is left with fewer instalments.</param>
	/// <param name="ReduceInstalment">What is left with smaller instalments.</param>
	public sealed record PrepaymentOptions(decimal Available, PlanOutlook Current, PlanOutlook ReduceTerm, PlanOutlook ReduceInstalment);
}
