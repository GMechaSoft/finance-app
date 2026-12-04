namespace Finance.Domain.Sdk.Ports.Providers
{
	/// <summary>
	/// Hashes passwords with a salted, slow key-derivation function and checks a password against a stored hash.
	/// </summary>
	public interface IHasherProvider
	{
		/// <summary>
		/// Hashes a password with a new random salt. The result carries the algorithm, its cost and the salt,
		/// so <see cref="Verify"/> needs nothing else.
		/// </summary>
		/// <param name="password">The plaintext password.</param>
		/// <returns>The encoded hash, at most <see cref="MaxHashLength"/> characters.</returns>
		/// <exception cref="ArgumentException">The password is null or empty.</exception>
		string Hash(string password);

		/// <summary>
		/// Checks a plaintext password against a hash produced by <see cref="Hash"/>, in constant time.
		/// </summary>
		/// <param name="password">The plaintext password.</param>
		/// <param name="hash">The stored hash.</param>
		/// <returns><see langword="true"/> if they match; <see langword="false"/> otherwise, also for a malformed hash.</returns>
		bool Verify(string password, string hash);

		/// <summary>Longest hash <see cref="Hash"/> can produce.</summary>
		const int MaxHashLength = 128;
	}
}
