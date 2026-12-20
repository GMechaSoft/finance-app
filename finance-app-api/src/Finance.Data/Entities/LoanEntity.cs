using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Table with the conditions of the loans, 1:1 with the accounts table.</summary>
	public sealed class LoanEntity : IDomainEntity
	{
		/// <summary>AccountId column: primary key and foreign key to the account.</summary>
		public Guid Id { get; set; }
		/// <summary>Type column: what the loan is for.</summary>
		public short Type { get; set; }
		/// <summary>Principal column: amount disbursed.</summary>
		public decimal Principal { get; set; }
		/// <summary>DisbursementDate column.</summary>
		public DateOnly DisbursementDate { get; set; }
		/// <summary>FirstPaymentDate column.</summary>
		public DateOnly FirstPaymentDate { get; set; }
		/// <summary>PaymentDay column.</summary>
		public int PaymentDay { get; set; }
		/// <summary>InstalmentCount column.</summary>
		public int InstalmentCount { get; set; }
		/// <summary>Method column: amortization method.</summary>
		public short Method { get; set; }
		/// <summary>RateAnnual column: effective annual percentage.</summary>
		public decimal RateAnnual { get; set; }
		/// <summary>RateIndex column; NULL for a fixed rate, which is how a fixed rate is told from a variable one.</summary>
		public short? RateIndex { get; set; }
		/// <summary>Spread column: points over the index; NULL for a fixed rate.</summary>
		public decimal? Spread { get; set; }
		/// <summary>DayCountBasis column.</summary>
		public short DayCountBasis { get; set; }
		/// <summary>RoundingDecimals column.</summary>
		public int RoundingDecimals { get; set; }
	}
}
