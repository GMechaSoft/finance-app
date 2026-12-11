using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Finance.Data.EfCore.MMSQL
{
	/// <summary>Design-time factory for <c>dotnet ef</c>: reads the connection string <c>migrations-connection-db</c> from <c>appsettings.json</c> in the current directory.</summary>
	public class MSSQLDbContextFactory : IDesignTimeDbContextFactory<MSSQLDbContext>
	{
		/// <inheritdoc />
		public MSSQLDbContext CreateDbContext(string[] args)
		{
			var optionsBuilder = new DbContextOptionsBuilder<MSSQLDbContext>();
			var rooConnectionString = BuildConfiguration().GetConnectionString(CONNECTION_DB_NAME);
			optionsBuilder.UseSqlServer(rooConnectionString);
			return new MSSQLDbContext(optionsBuilder.Options);
		}

		private const string CONNECTION_DB_NAME = "migrations-connection-db";
		private const string FILE_CONFIGURATION_PATH = "appsettings.json";

		private static IConfigurationRoot BuildConfiguration()
		{
			var configurationResult = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile(FILE_CONFIGURATION_PATH, optional: false, reloadOnChange: true)
				.Build();
			return configurationResult;
		}
	}
}

