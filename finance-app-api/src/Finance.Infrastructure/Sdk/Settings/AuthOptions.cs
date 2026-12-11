using Finance.Domain.Sdk.Attributes;

namespace Finance.Infrastructure.Sdk.Settings
{
	/// <summary>
	/// Represents authentication configuration options. Unconfigured keys stay <see langword="null"/>;
	/// <see cref="Providers.JwtTokenProvider.CreateSigningKey"/> rejects incomplete options at startup.
	/// </summary>
	[AppSettingProvider(nameof(AuthOptions))]
	public class AuthOptions
	{
		/// <summary>Issuer of the authentication token (required).</summary>
		public string? Issuer { get; private set; }

		/// <summary>Audience of the authentication token (required).</summary>
		public string? Audience { get; private set; }

		/// <summary>Key that signs the authentication token (required, at least 32 bytes).</summary>
		public string? SigningKey { get; private set; }

		/// <summary>Roles allowed in the application. Not used: the API has no roles (ADR-0008).</summary>
		public string[]? Roles { get; private set; }

		/// <summary>Lifetime of the authentication token (required, positive).</summary>
		public TimeSpan? ExpireTimeSpan { get; private set; }
	}
}
