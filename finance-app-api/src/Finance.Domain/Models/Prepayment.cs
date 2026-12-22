namespace Finance.Domain.Models
{
	/// <summary>What an early payment of principal changes in what is left to pay.</summary>
	public enum PrepaymentEffect : short
	{
		/// <summary>The instalment stays and there are fewer of them.</summary>
		ReduceTerm = 1,
		/// <summary>The number of instalments stays and each one is smaller.</summary>
		ReduceInstalment = 2,
	}

	/// <summary>
	/// What makes a credit note an early payment of principal (docs/adr/0023). On a card it names the purchase it pays; on
	/// a loan there is none.
	/// </summary>
	/// <param name="Effect">What it changes in the instalments that are left.</param>
	/// <param name="PurchaseId">The debit note of the card purchase it pays; null on a loan.</param>
	public sealed record Prepayment(PrepaymentEffect Effect, Guid? PurchaseId);

	/// <summary>What is left to pay of a purchase or a loan from a date on.</summary>
	/// <param name="InstalmentsLeft">Instalments that still pay principal.</param>
	/// <param name="NextInstalment">Value of the next of them: principal on a card, the whole payment on a loan.</param>
	/// <param name="RemainingInterest">Interest still to be charged.</param>
	/// <param name="LastDate">Date of the last instalment that pays principal; null when none is left.</param>
	public sealed record PlanOutlook(int InstalmentsLeft, decimal NextInstalment, decimal RemainingInterest, DateOnly? LastDate);

	/// <summary>The two ways of applying an early payment, next to not making it, to choose before saving.</summary>
	/// <param name="Available">Most that can be paid early on that date.</param>
	/// <param name="Current">What is left without the payment.</param>
	/// <param name="ReduceTerm">What is left with fewer instalments.</param>
	/// <param name="ReduceInstalment">What is left with smaller instalments.</param>
	public sealed record PrepaymentOptions(decimal Available, PlanOutlook Current, PlanOutlook ReduceTerm, PlanOutlook ReduceInstalment);
}
