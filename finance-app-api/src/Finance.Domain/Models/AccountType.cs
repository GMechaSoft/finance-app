using Finance.Domain.Resources;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Type of account. It is a tag on a single class, <see cref="Account"/>: the rules that
	/// depend on the type are in <see cref="AccountTypeRules"/> (see docs/adr/0009).
	/// </summary>
	public enum AccountType : short
	{
		/// <summary>Savings or checking account (asset).</summary>
		Debit = 1,
		/// <summary>Credit card or line of credit (liability).</summary>
		Credit = 2,
		/// <summary>Loan or other debt (liability).</summary>
		Debt = 3,
		/// <summary>Investment (asset).</summary>
		Investment = 4,
		/// <summary>Cash or digital wallet (asset).</summary>
		Wallet = 5,
	}

	/// <summary>
	/// Business rules that depend on the <see cref="AccountType"/>.
	/// </summary>
	public static class AccountTypeRules
	{
		/// <summary>
		/// Whether the account is a liability: its balance can be negative and is then what is owed.
		/// A debit (purchase, charge) lowers it and a credit (payment) raises it, same as in an asset.
		/// </summary>
		public static bool AllowsNegativeBalance(this AccountType type) => type is AccountType.Credit or AccountType.Debt;

		/// <summary>Name of the type as the user reads it in a message.</summary>
		internal static string Label(this AccountType type)
			=> FieldLabels.ResourceManager.GetString($"AccountType{type}", FieldLabels.Culture) ?? type.ToString();
	}
}
