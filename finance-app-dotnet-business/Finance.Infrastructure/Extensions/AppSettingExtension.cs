using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Finance.Infrastructure.Extensions
{
	public static class AppSettingExtension
	{

		private const string DEVELOPMENT_APPSETTINGS_PATH = "appsettings.Development.json";

		/// <summary>
		/// 
		/// </summary>
		/// <param name="builder"></param>
		/// <returns></returns>
		public static IHostApplicationBuilder AddConfiguratonSources(this IHostApplicationBuilder builder)
		{
			//builder.Configuration.AddAzureKeyVaultConfiguration();

			builder.Configuration.AddEnvironmentVariables();

			if (builder.Environment.IsDevelopment())
			{
				builder.Configuration.AddJsonFile(DEVELOPMENT_APPSETTINGS_PATH, optional: true, reloadOnChange: true);
			}

			return builder;
		}


	}
}
