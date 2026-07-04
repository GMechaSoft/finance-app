using Finance.Infrastructure.Extensions;
using Finance.Infrastructure.Settings;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Extensions
{
	public static class InfrastructureProvider
	{
		public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration, out AppSettings outAppSettings)
		{
			// WebApi settings
			services.AddWebApiSettings(configuration, out AppSettings appSettings);
			outAppSettings = appSettings;
			services
				.AddEntityFrameworkContext(appSettings)
				.AddRepositories()
				.AddDomainServices()
				.AddAplicationHandlers()
				.AddWebApiAutenticacionToken(appSettings)
				.AddAutoMapperProfiles()
				.AddWebApiCorsPolicies(appSettings);
			return services;
		}

		public static IApplicationBuilder WebApiPosBuild(this IApplicationBuilder app, IServiceProvider serviceProvider, AppSettings appSettings)
		{
			serviceProvider.MigrarBaseDatos(appSettings);
			app.AddPosBuildWebApiCorsPolicies(appSettings);
			return app;
		}

		internal static IServiceCollection AddWebApiSettings(this IServiceCollection services, IConfiguration configuration, out AppSettings appSettings)
		{
			appSettings = new AppSettings();
			var builder = new ConfigurationBuilder();
			var combinedConfiguration = builder.AddConfiguration(configuration)
				.AddJsonFile(Constants.FILE_CONFIGURATION_PATH, false, true)
#if (DEBUG)
				.AddJsonFile(Constants.DEVELOPMENT_FILE_CONFIGURATION_PATH, true, true)
#endif
				.AddEnvironmentVariables()
				.Build();
			combinedConfiguration.Bind(appSettings);
			services.AddSingleton(appSettings);
			return services;
		}
	}
}
