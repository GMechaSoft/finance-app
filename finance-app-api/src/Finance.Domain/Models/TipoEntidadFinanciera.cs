namespace Finance.Domain.Models
{
	/// <summary>Kind of <see cref="EntidadFinanciera"/>. The numeric order is the order of the catalog.</summary>
	public enum TipoEntidadFinanciera : short
	{
		/// <summary>Bank or financing company.</summary>
		Banco = 1,
		/// <summary>Digital wallet.</summary>
		BilleteraDigital = 2,
		/// <summary>Cash: the money is not held by any institution.</summary>
		Efectivo = 3,
		/// <summary>Any institution that is not in the catalog.</summary>
		Otra = 4,
	}
}
