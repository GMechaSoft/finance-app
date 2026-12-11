namespace Finance.Domain.Models
{
	/// <summary>Direction of a note on its account balance.</summary>
	public enum TipoNota : short
	{
		/// <summary>Subtracts the amount from the balance.</summary>
		Debito = 1,
		/// <summary>Adds the amount to the balance.</summary>
		Credito = 2,
	}
}
