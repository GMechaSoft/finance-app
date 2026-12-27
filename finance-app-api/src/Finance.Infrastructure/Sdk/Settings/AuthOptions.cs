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

		/// <summary>How long a kept session lasts from the sign in; 7 days when unset.</summary>
		public TimeSpan? RememberedSessionLifetime { get; private set; }

		/// <summary>Name of the session cookie. Instances that share a host need different ones.</summary>
		public string? CookieName { get; private set; }

		/// <summary>
		/// Whether the cookie only travels over HTTPS; yes when unset. Turning it off is for a web app served over plain
		/// HTTP, where the browser would otherwise not keep the cookie.
		/// </summary>
		public bool? SecureCookie { get; private set; }
	}
}
