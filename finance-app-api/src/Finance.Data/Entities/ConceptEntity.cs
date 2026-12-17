using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Table of concepts. The provider layer configures it with the constants of <see cref="Domain.Models.Concept"/>.</summary>
	public sealed class ConceptEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>CategoryId column: owner.</summary>
		public Guid CategoryId { get; set; }
		/// <summary>Name column.</summary>
		public required string Name { get; set; }
		/// <summary>IsActive column.</summary>
		public bool IsActive { get; set; }
	}
}
