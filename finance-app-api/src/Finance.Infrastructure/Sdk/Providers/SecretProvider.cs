using System.Security.Cryptography;
using System.Text;
using Finance.Domain.Sdk.Ports.Providers;
using Microsoft.IdentityModel.Tokens;

namespace Finance.Infrastructure.Sdk.Providers
{
	/// <summary>Secrets of 256 random bits, stored as SHA-256.</summary>
	public sealed class SecretProvider : ISecretProvider
	{
		private const int SECRET_BYTES = 32;

		/// <inheritdoc />
		public string Create() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(SECRET_BYTES));

		/// <inheritdoc />
		public string Hash(string secret)
		{
			ArgumentNullException.ThrowIfNull(secret);
			return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret))).ToLowerInvariant();
		}
	}
}
