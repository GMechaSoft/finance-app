namespace Finance.Domain.Models
{
	/// <summary>What a scheduled movement becomes when it is done.</summary>
	public enum ScheduledMovementKind : short
	{
		/// <summary>Money that comes in: a credit note in its account.</summary>
		Income = 1,
		/// <summary>Money that goes out: a debit note in its account.</summary>
		Expense = 2,
		/// <summary>Money moved between two accounts of the user: a transfer (ADR-0015).</summary>
		Transfer = 3,
	}
}
