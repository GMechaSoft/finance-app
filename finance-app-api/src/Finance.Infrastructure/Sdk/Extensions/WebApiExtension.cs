using Finance.Infrastructure.Sdk.Exceptions;
using Finance.Infrastructure.Sdk.Providers;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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
		internal static IServiceCollection AddWebApiTokenAuthentication(this IServiceCollection services, AppSettings appSettings)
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
		/// Registers the configured CORS policies, one per origin, and <see cref="OriginCorsPolicyProvider"/> to pick
		/// them by the request's origin. Without <c>AllowCors</c> no cross-origin request is allowed.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <param name="appSettings">The application settings containing CORS policies.</param>
		/// <returns>The updated service collection.</returns>
		/// <exception cref="Exceptions.ConfigurationException">A policy has no name or no origin, or its origin is a wildcard.</exception>
		internal static IServiceCollection AddWebApiCorsPolicies(this IServiceCollection services, AppSettings appSettings)
		{
			// Built here, at startup, so a bad policy stops the API instead of failing on the first request.
			CorsPolicy[] policies = appSettings.CorsPolicies.Select(BuildCorsPolicy).ToArray();

			services.AddCors();
			services.Replace(ServiceDescriptor.Singleton<ICorsPolicyProvider>(new OriginCorsPolicyProvider(policies)));
			return services;
		}

		/// <summary>
		/// Builds the policy of one <c>AllowCors</c> entry: its exact origin, its methods (any when none is configured)
		/// and any header. Credentials are not allowed: the clients send the JWT in the <c>Authorization</c> header.
		/// </summary>
		/// <param name="settings">The configured entry.</param>
		/// <param name="index">Its position in <c>AllowCors</c>, for the configuration key in error messages.</param>
		/// <returns>The built policy.</returns>
		/// <exception cref="Exceptions.ConfigurationException">The entry has no name or no origin, or its origin is a wildcard.</exception>
		internal static CorsPolicy BuildCorsPolicy(CorsPolicySettings settings, int index)
		{
			string key = $"{nameof(AppSettings.AllowCors)}:{index}";
			RequiredSetting.Get(settings.Name, $"{key}:{nameof(CorsPolicySettings.Name)}");
			string origin = RequiredSetting.Get(settings.Origin, $"{key}:{nameof(CorsPolicySettings.Origin)}");
			if (origin.Contains('*'))
			{
				throw new ConfigurationException($"Setting '{key}:{nameof(CorsPolicySettings.Origin)}' must be an exact origin, not a wildcard.");
			}

			var builder = new CorsPolicyBuilder().WithOrigins(origin).AllowAnyHeader();
			if (settings.Methods is { Length: > 0 } methods)
			{
				builder.WithMethods(methods);
			}
			else
			{
				builder.AllowAnyMethod();
			}
			return builder.Build();
		}

		/// <summary>
		/// Adds the CORS middleware, once: <see cref="OriginCorsPolicyProvider"/> picks the policy for each request.
		/// </summary>
		/// <param name="app">The application builder.</param>
		/// <returns>The updated application builder.</returns>
		internal static IApplicationBuilder AddPosBuildWebApiCorsPolicies(this IApplicationBuilder app)
			=> app.UseCors();
	}
}
