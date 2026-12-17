namespace Finance.Domain.Models
{
	/// <summary>
	/// Type of account. It is a tag on a single class, <see cref="CuentaContable"/>: the rules that
	/// depend on the type are in <see cref="TipoCuentaReglas"/> (see docs/adr/0009).
	/// </summary>
	public enum TipoCuenta : short
	{
		/// <summary>Savings or checking account (asset).</summary>
		Debito = 1,
		/// <summary>Credit card or line of credit (liability).</summary>
		Credito = 2,
		/// <summary>Loan or other debt (liability).</summary>
		Deuda = 3,
		/// <summary>Investment (asset).</summary>
		Inversion = 4,
		/// <summary>Efectivo o billetera digital (activo).</summary>
		Billetera = 5,
	}

	/// <summary>
	/// Business rules that depend on the <see cref="TipoCuenta"/>.
	/// </summary>
	public static class TipoCuentaReglas
	{
		/// <summary>
		/// Whether the account is a liability: its balance can be negative and is then what is owed.
		/// A debit (purchase, charge) lowers it and a credit (payment) raises it, same as in an asset.
		/// </summary>
		public static bool AdmiteSaldoNegativo(this TipoCuenta tipo) => tipo is TipoCuenta.Credito or TipoCuenta.Deuda;
	}
}
