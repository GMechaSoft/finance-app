namespace Finance.Domain.Models
{
	/// <summary>Kind of <see cref="FinancialInstitution"/>. The numeric order is the order of the catalog.</summary>
	public enum FinancialInstitutionType : short
	{
		/// <summary>Bank or financing company.</summary>
		Bank = 1,
		/// <summary>Digital wallet.</summary>
		DigitalWallet = 2,
		/// <summary>Cash: the money is not held by any institution.</summary>
		Cash = 3,
		/// <summary>Any institution that is not in the catalog.</summary>
		Other = 4,
	}
}
