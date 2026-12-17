using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Table with the data that only credit cards have, 1:1 with the accounts table.</summary>
	public sealed class CreditCardEntity : IDomainEntity
	{
		/// <summary>AccountId column: primary key and foreign key to the account.</summary>
		public Guid Id { get; set; }
		/// <summary>ClosingDay column.</summary>
		public int ClosingDay { get; set; }
		/// <summary>PaymentDueDay column.</summary>
		public int PaymentDueDay { get; set; }
		/// <summary>CreditLimit column.</summary>
		public decimal CreditLimit { get; set; }
		/// <summary>PurchaseRateAnnual column: effective annual percentage.</summary>
		public decimal PurchaseRateAnnual { get; set; }
		/// <summary>AdvanceRateAnnual column: effective annual percentage.</summary>
		public decimal AdvanceRateAnnual { get; set; }
	}
}
