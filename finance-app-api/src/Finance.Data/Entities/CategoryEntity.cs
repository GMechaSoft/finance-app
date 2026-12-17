using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Table of categories. The provider layer configures it with the constants of <see cref="Domain.Models.Category"/>.</summary>
	public sealed class CategoryEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>UserId column: owner.</summary>
		public Guid UserId { get; set; }
		/// <summary>Name column.</summary>
		public required string Name { get; set; }
		/// <summary>IsActive column.</summary>
		public bool IsActive { get; set; }
	}
}
