namespace Finance.Domain.Sdk.Ports.Providers
{
	/// <summary>Random secrets that a client keeps and the server only stores hashed.</summary>
	public interface ISecretProvider
	{
		/// <summary>Length of <see cref="Hash"/>.</summary>
		public const int HashLength = 64;

		/// <summary>New secret, safe to put in a cookie.</summary>
		string Create();

		/// <summary>
		/// Fingerprint of a secret. A plain hash is enough: the secret is long and random, so it cannot be guessed.
		/// </summary>
		string Hash(string secret);
	}
}
