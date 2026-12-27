using Finance.Data.Sdk.Entities;

namespace Finance.Data.Entities
{
	/// <summary>Row of a session that a browser keeps.</summary>
	public class RememberedSessionEntity : IDomainEntity
	{
		/// <inheritdoc />
		public Guid Id { get; set; }

		/// <summary>User who signed in.</summary>
		public Guid UserId { get; set; }

		/// <summary>Hash of the secret in use.</summary>
		public required string SecretHash { get; set; }

		/// <summary>Hash of the secret replaced by the last renewal.</summary>
		public string? PreviousSecretHash { get; set; }

		/// <summary>When the secret was last replaced (UTC).</summary>
		public DateTime RenewedAt { get; set; }

		/// <summary>When the session ends (UTC).</summary>
		public DateTime ExpiresAt { get; set; }
	}
}
