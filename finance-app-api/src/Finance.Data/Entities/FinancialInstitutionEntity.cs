using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>Table of the catalog of financial entities. The provider layer configures it with the constants of <see cref="FinancialInstitution"/>.</summary>
	public sealed class FinancialInstitutionEntity : IDomainEntity
	{
		/// <summary>Id column: fixed by the seed.</summary>
		public Guid Id { get; set; }
		/// <summary>Name column.</summary>
		public required string Name { get; set; }
		/// <summary>Type column.</summary>
		public FinancialInstitutionType Type { get; set; }
	}
}
