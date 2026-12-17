using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of persons. The provider layer configures its constraints with the constants of
	/// <see cref="Domain.Models.Person"/>.
	/// </summary>
	public sealed class PersonEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>UserId column: owner of the person.</summary>
		public Guid UserId { get; set; }
		/// <summary>Name column.</summary>
		public required string Name { get; set; }
		/// <summary>MiddleName column; NULL if there is none.</summary>
		public string? MiddleName { get; set; }
		/// <summary>FirstSurname column.</summary>
		public required string FirstSurname { get; set; }
		/// <summary>SecondSurname column; NULL if there is none.</summary>
		public string? SecondSurname { get; set; }
	}
}
