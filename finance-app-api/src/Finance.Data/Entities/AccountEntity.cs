using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of accounts. The provider layer configures its constraints with the constants of
	/// <see cref="Account"/>.
	/// </summary>
	public sealed class AccountEntity : IAuditableEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>Name column.</summary>
		public required string Name { get; set; }
		/// <summary>Type column.</summary>
		public AccountType Type { get; set; }
		/// <summary>PersonId column.</summary>
		public Guid PersonId { get; set; }
		/// <summary>Balance column.</summary>
		public decimal Balance { get; set; }
		/// <summary>InitialBalance column: opening balance, it never changes.</summary>
		public decimal InitialBalance { get; set; }
		/// <summary>Currency column.</summary>
		public Currency Currency { get; set; }
		/// <summary>FinancialInstitutionId column.</summary>
		public Guid FinancialInstitutionId { get; set; }
		/// <summary>CutoffDate column.</summary>
		public DateOnly CutoffDate { get; set; }
		/// <summary>Remarks column; NULL if there are none.</summary>
		public string? Remarks { get; set; }
	}
}
