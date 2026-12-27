using Finance.Domain.Sdk.Model;

namespace Finance.Domain.Models
{
	/// <summary>
	/// A sign in that a browser keeps (ADR-0024). The browser holds a secret that changes each time it is used; only its
	/// hash is stored. It ends at a fixed date, however often it is renewed.
	/// </summary>
	public class RememberedSession : IDomainModel
	{
		/// <summary>
		/// How long the replaced secret is still accepted: two tabs or a retry can present it just after a renewal.
		/// </summary>
		public static readonly TimeSpan PreviousSecretGrace = TimeSpan.FromSeconds(30);

		/// <summary>Id of the session, assigned by persistence.</summary>
		public Guid Id { get; private set; }

		/// <summary>User who signed in.</summary>
		public Guid UserId { get; private set; }

		/// <summary>Hash of the secret in use.</summary>
		public string SecretHash { get; private set; }

		/// <summary>Hash of the secret replaced by the last renewal.</summary>
		public string? PreviousSecretHash { get; private set; }

		/// <summary>When the secret was last replaced (UTC).</summary>
		public DateTime RenewedAt { get; private set; }

		/// <summary>When the session ends for good (UTC).</summary>
		public DateTime ExpiresAt { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>New session that starts now.</summary>
		public RememberedSession(Guid userId, string secretHash, DateTime now, TimeSpan lifetime)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(secretHash);
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(lifetime, TimeSpan.Zero);

			UserId = userId;
			SecretHash = secretHash;
			RenewedAt = now;
			ExpiresAt = now.Add(lifetime);
		}

		/// <summary>Rehydrates a stored session.</summary>
		public RememberedSession(Guid id, Guid userId, string secretHash, string? previousSecretHash, DateTime renewedAt, DateTime expiresAt)
		{
			Id = id;
			UserId = userId;
			SecretHash = secretHash;
			PreviousSecretHash = previousSecretHash;
			RenewedAt = renewedAt;
			ExpiresAt = expiresAt;
		}

		/// <summary>Whether it has reached its end.</summary>
		public bool IsExpired(DateTime now) => now >= ExpiresAt;

		/// <summary>Whether <paramref name="secretHash"/> is the secret replaced a moment ago.</summary>
		public bool IsJustReplaced(string secretHash, DateTime now)
			=> PreviousSecretHash == secretHash && now - RenewedAt <= PreviousSecretGrace;

		/// <summary>Replaces the secret. The end of the session does not move.</summary>
		public void Renew(string secretHash, DateTime now)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(secretHash);

			PreviousSecretHash = SecretHash;
			SecretHash = secretHash;
			RenewedAt = now;
		}
	}
}
