using System.Reflection;
using Finance.Domain.Sdk.Ports;
using Finance.Infrastructure.Sdk.Exceptions;
using Finance.Infrastructure.Sdk.Providers;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Finance.Api.XUnit.Infrastructure;

/// <summary>The issued token validates with the same parameters the API uses, and bad options fail at startup.</summary>
public class JwtTokenProviderTests
{
	private sealed class FixedClock : IDateTimeProvider
	{
		public TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
		public DateTime UtcNow { get; init; } = DateTime.UtcNow;
		public DateTime Now => UtcNow;
		public DateTime Today => UtcNow.Date;
	}

	private const string Key = "clave-de-pruebas-con-al-menos-32-bytes!";

	/// <summary>AuthOptions has private setters (it is bound from configuration with BindNonPublicProperties).</summary>
	private static AuthOptions Options(string key = Key, string issuer = "finance-api", string audience = "finance-ui", TimeSpan? expires = null)
		=> Bound(key, issuer, audience, expires ?? TimeSpan.FromHours(1));

	/// <summary>Options as the binder leaves them: a key that is not configured stays null.</summary>
	private static AuthOptions Bound(string? key, string? issuer, string? audience, TimeSpan? expires)
	{
		var options = new AuthOptions();
		void Set(string name, object? value) => typeof(AuthOptions).GetProperty(name, BindingFlags.Public | BindingFlags.Instance)!.SetValue(options, value);
		Set(nameof(AuthOptions.SigningKey), key);
		Set(nameof(AuthOptions.Issuer), issuer);
		Set(nameof(AuthOptions.Audience), audience);
		Set(nameof(AuthOptions.ExpireTimeSpan), expires);
		return options;
	}

	private static TokenValidationParameters Validation(AuthOptions options) => new()
	{
		ValidIssuer = options.Issuer,
		ValidAudience = options.Audience,
		IssuerSigningKey = JwtTokenProvider.CreateSigningKey(options),
		ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
		ClockSkew = TimeSpan.Zero,
	};

	[Fact]
	public async Task CreateToken_WhenValidatedWithSameOptions_ShouldCarryUserIdAsSubject()
	{
		// Arrange
		AuthOptions options = Options();
		var provider = new JwtTokenProvider(options, new FixedClock());
		var userId = Guid.NewGuid();

		// Act
		var token = provider.CreateToken(userId, "anaperez");
		TokenValidationResult result = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token, Validation(options));

		// Assert
		Assert.True(result.IsValid, result.Exception?.Message);
		Assert.Equal(userId.ToString(), result.Claims[JwtRegisteredClaimNames.Sub]);
		Assert.Equal("anaperez", result.Claims[JwtRegisteredClaimNames.UniqueName]);
	}

	[Fact]
	public async Task CreateToken_WhenLifetimeHasPassed_ShouldNotValidate()
	{
		// Arrange: issued two hours ago with a one-hour lifetime.
		AuthOptions options = Options();
		var provider = new JwtTokenProvider(options, new FixedClock { UtcNow = DateTime.UtcNow.AddHours(-2) });

		// Act
		var token = provider.CreateToken(Guid.NewGuid(), "anaperez");
		TokenValidationResult result = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token, Validation(options));

		// Assert
		Assert.False(result.IsValid);
		Assert.IsType<SecurityTokenExpiredException>(result.Exception);
	}

	[Fact]
	public async Task CreateToken_WhenValidatedWithAnotherKey_ShouldNotValidate()
	{
		// Arrange
		var token = new JwtTokenProvider(Options(), new FixedClock()).CreateToken(Guid.NewGuid(), "anaperez");

		// Act
		TokenValidationResult result = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token,
			Validation(Options(key: "otra-clave-de-pruebas-de-32-bytes-o-mas")));

		// Assert
		Assert.False(result.IsValid);
	}

	[Theory]
	[InlineData("corta", "finance-api", "finance-ui", 1)]
	[InlineData(Key, "", "finance-ui", 1)]
	[InlineData(Key, "finance-api", "", 1)]
	[InlineData(Key, "finance-api", "finance-ui", 0)]
	public void Constructor_WhenOptionsAreIncomplete_ShouldThrowConfigurationException(string key, string issuer, string audience, int hours)
	{
		// Act & Assert
		Assert.Throws<ConfigurationException>(() =>
			new JwtTokenProvider(Options(key, issuer, audience, TimeSpan.FromHours(hours)), new FixedClock()));
	}

	[Theory]
	[InlineData(null, "finance-api", "finance-ui", 1)]
	[InlineData(Key, null, "finance-ui", 1)]
	[InlineData(Key, "finance-api", null, 1)]
	[InlineData(Key, "finance-api", "finance-ui", null)]
	public void Constructor_WhenOptionIsNotConfigured_ShouldThrowConfigurationException(string? key, string? issuer, string? audience, int? hours)
	{
		// Act & Assert: a missing setting is reported at startup, not replaced by an empty default.
		Assert.Throws<ConfigurationException>(() =>
			new JwtTokenProvider(Bound(key, issuer, audience, hours is null ? null : TimeSpan.FromHours(hours.Value)), new FixedClock()));
	}
}
