using Finance.Infrastructure.Sdk.Exceptions;
using Finance.Infrastructure.Sdk.Extensions;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Api.XUnit.Infrastructure;

/// <summary>Only the configured origins get CORS headers, through the same registration and middleware the API uses.</summary>
public class CorsPolicyTests
{
	private const string AllowedOrigin = "http://localhost:4200";

	private static AppSettings Bind(Dictionary<string, string?> values)
	{
		var settings = new AppSettings();
		new ConfigurationBuilder().AddInMemoryCollection(values).Build().Bind(settings, o => o.BindNonPublicProperties = true);
		return settings;
	}

	private static Dictionary<string, string?> OnePolicy(string origin, string? method = null)
	{
		var values = new Dictionary<string, string?> { ["AllowCors:0:Name"] = "finance-ui", ["AllowCors:0:Origin"] = origin };
		if (method is not null)
		{
			values["AllowCors:0:Methods:0"] = method;
		}
		return values;
	}

	private static async Task<HttpResponse> PreflightAsync(AppSettings settings, string origin, string method = "POST")
	{
		var services = new ServiceCollection().AddLogging();
		services.AddWebApiCorsPolicies(settings);
		IServiceProvider provider = services.BuildServiceProvider();

		var app = new ApplicationBuilder(provider);
		app.AddPosBuildWebApiCorsPolicies();
		app.Run(context =>
		{
			// Stands for the rest of the pipeline: a preflight that reaches it was not answered by CORS.
			context.Response.StatusCode = StatusCodes.Status401Unauthorized;
			return Task.CompletedTask;
		});

		var context = new DefaultHttpContext { RequestServices = provider };
		context.Request.Method = HttpMethods.Options;
		context.Request.Headers.Origin = origin;
		context.Request.Headers.AccessControlRequestMethod = method;
		await app.Build()(context);
		return context.Response;
	}

	[Fact]
	public async Task Preflight_WhenOriginIsConfigured_ShouldAllowIt()
	{
		// Act
		HttpResponse response = await PreflightAsync(Bind(OnePolicy(AllowedOrigin)), AllowedOrigin);

		// Assert
		Assert.Equal(StatusCodes.Status204NoContent, response.StatusCode);
		Assert.Equal(AllowedOrigin, response.Headers.AccessControlAllowOrigin);
		Assert.False(response.Headers.ContainsKey("Access-Control-Allow-Credentials"));
	}

	[Fact]
	public async Task Preflight_WhenOriginIsNotConfigured_ShouldNotAllowIt()
	{
		// Act
		HttpResponse response = await PreflightAsync(Bind(OnePolicy(AllowedOrigin)), "https://evil.example");

		// Assert
		Assert.False(response.Headers.ContainsKey("Access-Control-Allow-Origin"));
	}

	[Fact]
	public async Task Preflight_WhenNoPolicyIsConfigured_ShouldNotAllowAnyOrigin()
	{
		// Act
		HttpResponse response = await PreflightAsync(Bind([]), AllowedOrigin);

		// Assert
		Assert.False(response.Headers.ContainsKey("Access-Control-Allow-Origin"));
	}

	[Fact]
	public async Task Preflight_WhenMethodIsNotConfigured_ShouldNotAllowIt()
	{
		// Act
		HttpResponse response = await PreflightAsync(Bind(OnePolicy(AllowedOrigin, "GET")), AllowedOrigin, "DELETE");

		// Assert: the preflight lists only the configured methods; the browser then refuses DELETE.
		Assert.Equal("GET", response.Headers.AccessControlAllowMethods);
	}

	[Theory]
	[InlineData("*")]
	[InlineData("https://*.example.com")]
	public void AddWebApiCorsPolicies_WhenOriginIsWildcard_ShouldThrowConfigurationException(string origin)
	{
		// Act & Assert
		var exception = Assert.Throws<ConfigurationException>(() => new ServiceCollection().AddWebApiCorsPolicies(Bind(OnePolicy(origin))));
		Assert.Contains("AllowCors:0:Origin", exception.Message);
	}

	[Fact]
	public void AddWebApiCorsPolicies_WhenOriginIsMissing_ShouldThrowConfigurationException()
	{
		// Arrange
		AppSettings settings = Bind(new() { ["AllowCors:0:Name"] = "finance-ui" });

		// Act & Assert
		var exception = Assert.Throws<ConfigurationException>(() => new ServiceCollection().AddWebApiCorsPolicies(settings));
		Assert.Contains("AllowCors:0:Origin", exception.Message);
	}
}
