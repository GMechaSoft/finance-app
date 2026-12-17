using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of users. The provider layer configures its constraints (lengths, required columns, indexes)
	/// with the constants of <see cref="Domain.Models.User"/>.
	/// </summary>
	public sealed class UserEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>Name column.</summary>
		public required string Name { get; set; }
		/// <summary>UserName column.</summary>
		public required string UserName { get; set; }
		/// <summary>Email column.</summary>
		public required string Email { get; set; }
		/// <summary>Hash of the password (salted PBKDF2), never the plaintext password.</summary>
		public required string Password { get; set; }
		/// <summary>IsActive column.</summary>
		public bool IsActive { get; set; }
	}
}
