using Finance.Domain.Sdk.Ports.Providers;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.AspNetCore.Http;

namespace Finance.Infrastructure.Sdk.Web
{
	/// <summary>
	/// The cookie of a kept session and its limits. Scripts cannot read it (<c>HttpOnly</c>), other sites do not send it
	/// (<c>SameSite=Strict</c>) and it only travels to the authentication endpoints.
	/// </summary>
	public sealed class SessionCookie : ISessionPolicy
	{
		/// <summary>
		/// Header that the requests authenticated by the cookie must carry. A page of another origin cannot add it
		/// without a preflight, which CORS rejects: that is what stops forged requests.
		/// </summary>
		public const string RequiredHeader = "X-Session-Request";

		/// <summary>Cookies are not separated by port: instances on one host need their own name.</summary>
		private const string DEFAULT_NAME = "session";
		private const string PATH = "/api/Auth";
		private static readonly TimeSpan DefaultLifetime = TimeSpan.FromDays(7);

		private readonly string _name;
		private readonly bool _secure;

		/// <summary>Reads the settings; what is missing takes the safe value.</summary>
		public SessionCookie(AuthOptions options)
		{
			ArgumentNullException.ThrowIfNull(options);
			_name = string.IsNullOrWhiteSpace(options.CookieName) ? DEFAULT_NAME : options.CookieName;
			_secure = options.SecureCookie ?? true;
			Lifetime = options.RememberedSessionLifetime ?? DefaultLifetime;
			if (Lifetime <= TimeSpan.Zero)
				throw new Exceptions.ConfigurationException(
					$"Setting '{nameof(AuthOptions)}:{nameof(AuthOptions.RememberedSessionLifetime)}' must be positive.");
		}

		/// <inheritdoc />
		public TimeSpan Lifetime { get; }

		/// <summary>Token that the browser sent, or <c>null</c>.</summary>
		public string? Read(HttpRequest request)
		{
			ArgumentNullException.ThrowIfNull(request);
			return request.Cookies[_name];
		}

		/// <summary>Gives the browser the token, to keep until <paramref name="expiresAt"/> (UTC).</summary>
		public void Write(HttpResponse response, string token, DateTime expiresAt)
		{
			ArgumentNullException.ThrowIfNull(response);
			CookieOptions options = Options();
			options.Expires = new DateTimeOffset(DateTime.SpecifyKind(expiresAt, DateTimeKind.Utc));
			response.Cookies.Append(_name, token, options);
		}

		/// <summary>Tells the browser to forget the token.</summary>
		public void Delete(HttpResponse response)
		{
			ArgumentNullException.ThrowIfNull(response);
			response.Cookies.Delete(_name, Options());
		}

		private CookieOptions Options() => new()
		{
			HttpOnly = true,
			Secure = _secure,
			SameSite = SameSiteMode.Strict,
			Path = PATH,
			IsEssential = true,
		};
	}
}
