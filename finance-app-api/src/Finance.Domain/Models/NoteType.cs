namespace Finance.Domain.Models
{
	/// <summary>Direction of a note on its account balance.</summary>
	public enum NoteType : short
	{
		/// <summary>Subtracts the amount from the balance.</summary>
		Debit = 1,
		/// <summary>Adds the amount to the balance.</summary>
		Credit = 2,
	}
}
