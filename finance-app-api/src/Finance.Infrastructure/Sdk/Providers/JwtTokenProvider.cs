using System.Security.Claims;
using System.Text;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Infrastructure.Sdk.Exceptions;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Finance.Infrastructure.Sdk.Providers
{
	/// <summary>
	/// Issues JWT access tokens signed with HMAC-SHA256, with the issuer, audience, key and lifetime of
	/// <see cref="AuthOptions"/>. The same options validate them (see <c>WebApiExtension.AddWebApiAutenticacionToken</c>).
	/// </summary>
	public sealed class JwtTokenProvider : ITokenProvider
	{
		/// <summary>Shortest signing key HMAC-SHA256 accepts: 256 bits.</summary>
		public const int MinSigningKeyBytes = 32;

		private readonly AuthOptions _options;
		private readonly IDateTimeProvider _clock;
		private readonly SigningCredentials _credentials;
		private readonly JsonWebTokenHandler _handler = new();

		/// <summary>Initializes the provider and checks the options.</summary>
		/// <exception cref="ConfigurationException">The options are incomplete or the key is too short.</exception>
		public JwtTokenProvider(AuthOptions options, IDateTimeProvider clock)
		{
			ArgumentNullException.ThrowIfNull(options);
			ArgumentNullException.ThrowIfNull(clock);
			_options = options;
			_clock = clock;
			_credentials = new SigningCredentials(CreateSigningKey(options), SecurityAlgorithms.HmacSha256);
		}

		/// <inheritdoc />
		public AccessToken CreateToken(Guid userId, string userName)
		{
			DateTime now = _clock.UtcNow;
			DateTime expires = now.Add(_options.ExpireTimeSpan);
			var descriptor = new SecurityTokenDescriptor
			{
				Issuer = _options.Issuer,
				Audience = _options.Audience,
				IssuedAt = now,
				NotBefore = now,
				Expires = expires,
				SigningCredentials = _credentials,
				Subject = new ClaimsIdentity(
				[
					new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
					new Claim(JwtRegisteredClaimNames.UniqueName, userName),
					new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				]),
			};
			return new AccessToken(_handler.CreateToken(descriptor), expires);
		}

		/// <summary>
		/// Checks the options and builds the key that signs and validates the tokens.
		/// </summary>
		/// <exception cref="ConfigurationException">The options are incomplete or the key is too short.</exception>
		public static SymmetricSecurityKey CreateSigningKey(AuthOptions options)
		{
			ArgumentNullException.ThrowIfNull(options);
			if (string.IsNullOrWhiteSpace(options.Issuer) || string.IsNullOrWhiteSpace(options.Audience))
				throw new ConfigurationException($"{nameof(AuthOptions)}: {nameof(AuthOptions.Issuer)} and {nameof(AuthOptions.Audience)} are required");
			if (options.ExpireTimeSpan <= TimeSpan.Zero)
				throw new ConfigurationException($"{nameof(AuthOptions)}: {nameof(AuthOptions.ExpireTimeSpan)} must be positive");

			byte[] key = Encoding.UTF8.GetBytes(options.SigningKey ?? string.Empty);
			if (key.Length < MinSigningKeyBytes)
				throw new ConfigurationException($"{nameof(AuthOptions)}: {nameof(AuthOptions.SigningKey)} must have at least {MinSigningKeyBytes} bytes");
			return new SymmetricSecurityKey(key);
		}
	}
}
