using Finance.Infrastructure.Sdk.Providers;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Finance.Infrastructure.Sdk.Extensions
{
	/// <summary>
	/// Provider for Web API related configurations.
	/// </summary>
	internal static class WebApiExtension
	{
		/// <summary>
		/// Adds JWT bearer authentication, validated with the same options that <see cref="JwtTokenProvider"/> signs with,
		/// and an authorization fallback policy: every endpoint requires an authenticated user unless it is marked
		/// <c>[AllowAnonymous]</c>. There are no roles.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <param name="appSettings">The application settings containing authentication options.</param>
		/// <returns>The updated service collection.</returns>
		/// <exception cref="Exceptions.ConfigurationException">The authentication options are incomplete or the key is too short.</exception>
		internal static IServiceCollection AddWebApiAutenticacionToken(this IServiceCollection services, AppSettings appSettings)
		{
			AuthOptions options = appSettings.GetAuthOptions();
			SymmetricSecurityKey signingKey = JwtTokenProvider.CreateSigningKey(options);

			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
			{
				// Keep the claim names of the token ("sub", "unique_name"): HttpContextCurrentUserProvider reads "sub".
				o.MapInboundClaims = false;
				o.TokenValidationParameters = new TokenValidationParameters()
				{
					ValidateIssuer = true,
					ValidIssuer = options.Issuer,
					ValidateAudience = true,
					ValidAudience = options.Audience,
					ValidateIssuerSigningKey = true,
					IssuerSigningKey = signingKey,
					ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
					ValidateLifetime = true,
					RequireExpirationTime = true,
					ClockSkew = TimeSpan.FromMinutes(1),
					NameClaimType = JwtRegisteredClaimNames.UniqueName,
				};
			});

			services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder()
				.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
				.RequireAuthenticatedUser()
				.Build());
			return services;
		}

		/// <summary>
		/// Adds CORS policies to the service collection based on the application settings.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <param name="appSettings">The application settings containing CORS policies.</param>
		/// <returns>The updated service collection.</returns>
		/// <exception cref="Exceptions.ConfigurationException">A policy has no name or no origin.</exception>
		internal static IServiceCollection AddWebApiCorsPolicies(this IServiceCollection services, AppSettings appSettings)
		{
			// Checked here, at startup: AddCors runs its configuration lazily, on the first request.
			var policies = appSettings.CorsPolicies.Select((corPolicy, index) => (
				Name: RequiredSetting.Get(corPolicy.Name, $"{nameof(AppSettings.AllowCors)}:{index}:{nameof(CorsOptions.Name)}"),
				Origin: RequiredSetting.Get(corPolicy.Origin, $"{nameof(AppSettings.AllowCors)}:{index}:{nameof(CorsOptions.Origin)}"),
				corPolicy.Methods)).ToArray();

			return services.AddCors(options =>
			{
				// Registered by name: AddPosBuildWebApiCorsPolicies applies them by name.
				foreach (var (name, origin, methods) in policies)
				{
					options.AddPolicy(name, builder =>
					{
						var policy = builder.WithOrigins(origin)
						.AllowAnyMethod()
						.AllowAnyHeader()
						.AllowCredentials();

						if (methods?.Any() ?? false)
						{
							policy.WithMethods(methods);
						}
					});
				}
			});
		}

		/// <summary>
		/// Configures the application to use CORS policies after the build process.
		/// </summary>
		/// <param name="app">The application builder.</param>
		/// <param name="appSettings">The application settings containing CORS policies.</param>
		/// <returns>The updated application builder.</returns>
		internal static IApplicationBuilder AddPosBuildWebApiCorsPolicies(this IApplicationBuilder app, AppSettings appSettings)
		{
			app.UseCors(builder =>
			{
				builder.AllowAnyOrigin()
				.AllowAnyMethod()
				.AllowAnyHeader();
			});

			// Names were checked when the policies were registered (AddWebApiCorsPolicies).
			foreach (var corPolicy in appSettings.CorsPolicies)
			{
				app.UseCors(RequiredSetting.Get(corPolicy.Name, $"{nameof(AppSettings.AllowCors)}:{nameof(CorsOptions.Name)}"));
			}
			return app;
		}
	}
}
