using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Finance.Domain.Sdk.Ports.Providers;

namespace Finance.Infrastructure.Sdk.Providers
{
	/// <summary>
	/// Password hashing with PBKDF2-HMAC-SHA256, a random 128-bit salt per password and 600,000 iterations
	/// (OWASP Password Storage Cheat Sheet). The hash is stored as
	/// <c>pbkdf2-sha256.{iterations}.{salt (Base64)}.{hash (Base64)}</c>, so the cost can be raised later
	/// without breaking the hashes already stored.
	/// </summary>
	public sealed class Hasher : IHasherProvider
	{
		private const string Algorithm = "pbkdf2-sha256";
		private const char Separator = '.';
		private const int SaltSize = 16;
		private const int HashSize = 32;
		private const int MaxIterations = 10_000_000;

		/// <summary>Iterations used for new hashes.</summary>
		public const int Iterations = 600_000;

		/// <inheritdoc />
		public string Hash(string password)
		{
			ArgumentException.ThrowIfNullOrEmpty(password);
			byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
			byte[] hash = Derive(password, salt, Iterations);
			return string.Join(Separator, Algorithm, Iterations.ToString(CultureInfo.InvariantCulture),
				Convert.ToBase64String(salt), Convert.ToBase64String(hash));
		}

		/// <inheritdoc />
		public bool Verify(string password, string hash)
		{
			if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash)) return false;

			string[] parts = hash.Split(Separator);
			if (parts.Length != 4 || parts[0] != Algorithm) return false;
			if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations)
				|| iterations is < 1 or > MaxIterations) return false;

			try
			{
				byte[] salt = Convert.FromBase64String(parts[2]);
				byte[] expected = Convert.FromBase64String(parts[3]);
				if (salt.Length == 0 || expected.Length == 0) return false;
				byte[] actual = Derive(password, salt, iterations, expected.Length);
				return CryptographicOperations.FixedTimeEquals(actual, expected);
			}
			catch (FormatException)
			{
				return false;
			}
		}

		private static byte[] Derive(string password, byte[] salt, int iterations, int length = HashSize)
			=> Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256, length);
	}
}
