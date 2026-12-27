using Finance.Infrastructure.Sdk.Providers;
using Finance.Infrastructure.Sdk.Settings;
using Finance.Infrastructure.Sdk.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Finance.Api.XUnit.Infrastructure;

public class SessionCookieTests
{
	private static AuthOptions Options(params (string Key, string Value)[] values)
	{
		var options = new AuthOptions();
		new ConfigurationBuilder()
			.AddInMemoryCollection(values.ToDictionary(v => v.Key, v => (string?)v.Value))
			.Build()
			.Bind(options, o => o.BindNonPublicProperties = true);
		return options;
	}

	private static string Written(SessionCookie cookie)
	{
		var context = new DefaultHttpContext();
		cookie.Write(context.Response, "token", new DateTime(2027, 1, 2, 3, 4, 5, DateTimeKind.Utc));
		return context.Response.Headers.SetCookie.ToString().ToLowerInvariant();
	}

	[Fact]
	public void Write_WhenNothingIsConfigured_ShouldUseTheSafeValues()
	{
		var cookie = new SessionCookie(Options());

		string header = Written(cookie);

		Assert.StartsWith("session=token;", header);
		Assert.Contains("httponly", header);
		Assert.Contains("secure", header);
		Assert.Contains("samesite=strict", header);
		Assert.Contains("path=/api/auth", header);
		Assert.Contains("expires=sat, 02 jan 2027 03:04:05 gmt", header);
		Assert.Equal(TimeSpan.FromDays(7), cookie.Lifetime);
	}

	[Fact]
	public void Write_WhenConfiguredForPlainHttp_ShouldUseThoseValues()
	{
		var cookie = new SessionCookie(Options(("CookieName", "session.real"), ("SecureCookie", "false"),
			("RememberedSessionLifetime", "1.00:00:00")));

		string header = Written(cookie);

		Assert.StartsWith("session.real=token;", header);
		Assert.DoesNotContain("secure", header);
		Assert.Contains("httponly", header);
		Assert.Equal(TimeSpan.FromDays(1), cookie.Lifetime);
	}

	[Fact]
	public void Constructor_WhenLifetimeIsNotPositive_ShouldThrow()
		=> Assert.ThrowsAny<ApplicationException>(() => new SessionCookie(Options(("RememberedSessionLifetime", "00:00:00"))));

	[Fact]
	public void SecretProvider_WhenCreatingSecrets_ShouldGiveLongDistinctOnesWithAStableHash()
	{
		var secrets = new SecretProvider();

		string one = secrets.Create(), other = secrets.Create();

		Assert.NotEqual(one, other);
		Assert.Equal(43, one.Length);
		Assert.DoesNotContain('.', one);
		Assert.Equal(64, secrets.Hash(one).Length);
		Assert.Equal(secrets.Hash(one), secrets.Hash(one));
	}
}
