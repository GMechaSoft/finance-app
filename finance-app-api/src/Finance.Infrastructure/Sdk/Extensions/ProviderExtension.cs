using Finance.Domain.Sdk.Ports.Providers;
using Finance.Infrastructure.Sdk.Providers;
using Finance.Infrastructure.Sdk.Settings;
using Finance.Infrastructure.Sdk.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Finance.Domain.Sdk.Ports;

namespace Finance.Infrastructure.Sdk.Extensions
{
	/// <summary>
	/// Registers the infrastructure implementations of the domain provider ports.
	/// </summary>
	public static class ProviderExtension
	{
		/// <summary>
		/// Adds <see cref="ILoggerService"/>, <see cref="IDateTimeProvider"/>, <see cref="IHasherProvider"/>,
		/// <see cref="ITokenProvider"/> and <see cref="ICurrentUserProvider"/> implementations.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <returns>The updated service collection.</returns>
		public static IServiceCollection AddProviders(this IServiceCollection services)
		{
			services.AddScoped<ILoggerService, LoggerService>();
			services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
			services.AddSingleton<IHasherProvider, Hasher>();
			// AppSettings, not IOptions<AuthOptions>: the [AppSettingProvider] scan only covers the Domain assembly,
			// so AuthOptions is bound as part of AppSettings.
			services.AddSingleton<ITokenProvider>(provider => new JwtTokenProvider(
				provider.GetRequiredService<IOptions<AppSettings>>().Value.GetAuthOptions(),
				provider.GetRequiredService<IDateTimeProvider>()));
			services.AddSingleton<ISecretProvider, SecretProvider>();
			services.AddSingleton(provider => new SessionCookie(
				provider.GetRequiredService<IOptions<AppSettings>>().Value.GetAuthOptions()));
			services.AddSingleton<ISessionPolicy>(provider => provider.GetRequiredService<SessionCookie>());
			services.AddHttpContextAccessor();
			services.AddScoped<ICurrentUserProvider, HttpContextCurrentUserProvider>();
			return services;
		}
	}
}
