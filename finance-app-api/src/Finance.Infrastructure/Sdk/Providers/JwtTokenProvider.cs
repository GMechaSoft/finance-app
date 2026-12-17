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
	/// <see cref="AuthOptions"/>. The same options validate them (see <c>WebApiExtension.AddWebApiTokenAuthentication</c>).
	/// </summary>
	public sealed class JwtTokenProvider : ITokenProvider
	{
		/// <summary>Shortest signing key HMAC-SHA256 accepts: 256 bits.</summary>
		public const int MinSigningKeyBytes = 32;

		private const string IssuerKey = $"{nameof(AuthOptions)}:{nameof(AuthOptions.Issuer)}";
		private const string AudienceKey = $"{nameof(AuthOptions)}:{nameof(AuthOptions.Audience)}";
		private const string ExpireTimeSpanKey = $"{nameof(AuthOptions)}:{nameof(AuthOptions.ExpireTimeSpan)}";
		private const string SigningKeyKey = $"{nameof(AuthOptions)}:{nameof(AuthOptions.SigningKey)}";

		private readonly string _issuer;
		private readonly string _audience;
		private readonly TimeSpan _expireTimeSpan;
		private readonly IDateTimeProvider _clock;
		private readonly SigningCredentials _credentials;
		private readonly JsonWebTokenHandler _handler = new();

		/// <summary>Initializes the provider and checks the options.</summary>
		/// <exception cref="ConfigurationException">The options are incomplete or the key is too short.</exception>
		public JwtTokenProvider(AuthOptions options, IDateTimeProvider clock)
		{
			ArgumentNullException.ThrowIfNull(options);
			ArgumentNullException.ThrowIfNull(clock);
			_credentials = new SigningCredentials(CreateSigningKey(options), SecurityAlgorithms.HmacSha256);
			// CreateSigningKey has rejected missing values: these reads cannot fail.
			_issuer = RequiredSetting.Get(options.Issuer, IssuerKey);
			_audience = RequiredSetting.Get(options.Audience, AudienceKey);
			_expireTimeSpan = RequiredSetting.Get(options.ExpireTimeSpan, ExpireTimeSpanKey);
			_clock = clock;
		}

		/// <inheritdoc />
		public AccessToken CreateToken(Guid userId, string userName)
		{
			DateTime now = _clock.UtcNow;
			DateTime expires = now.Add(_expireTimeSpan);
			var descriptor = new SecurityTokenDescriptor
			{
				Issuer = _issuer,
				Audience = _audience,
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
			RequiredSetting.Get(options.Issuer, IssuerKey);
			RequiredSetting.Get(options.Audience, AudienceKey);
			if (RequiredSetting.Get(options.ExpireTimeSpan, ExpireTimeSpanKey) <= TimeSpan.Zero)
				throw new ConfigurationException($"Setting '{ExpireTimeSpanKey}' must be positive.");

			byte[] key = Encoding.UTF8.GetBytes(RequiredSetting.Get(options.SigningKey, SigningKeyKey));
			if (key.Length < MinSigningKeyBytes)
				throw new ConfigurationException($"Setting '{SigningKeyKey}' must have at least {MinSigningKeyBytes} bytes.");
			return new SymmetricSecurityKey(key);
		}
	}
}
