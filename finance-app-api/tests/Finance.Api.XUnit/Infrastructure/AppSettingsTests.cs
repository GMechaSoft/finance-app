using Finance.Domain.Sdk.Exceptions;
using Finance.Infrastructure.Sdk.Exceptions;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.Extensions.Configuration;

namespace Finance.Api.XUnit.Infrastructure;

/// <summary>Settings are bound as the API binds them; what is not configured stays null and is reported when needed.</summary>
public class AppSettingsTests
{
	private static AppSettings Bind(Dictionary<string, string?> values)
	{
		var settings = new AppSettings();
		new ConfigurationBuilder().AddInMemoryCollection(values).Build().Bind(settings, o => o.BindNonPublicProperties = true);
		return settings;
	}

	[Fact]
	public void Bind_WhenNothingIsConfigured_ShouldLeaveEverySettingNull()
	{
		// Act
		AppSettings settings = Bind([]);

		// Assert
		Assert.Null(settings.MainDbConnectionName);
		Assert.Null(settings.DbConnections);
		Assert.Null(settings.AuthOptions);
		Assert.Null(settings.AllowCors);
		Assert.Empty(settings.CorsPolicies);
	}

	[Fact]
	public void GetMainConnection_WhenNameIsNotConfigured_ShouldThrowConfigurationException()
	{
		// Act & Assert
		Assert.Throws<ConfigurationException>(() => Bind([]).GetMainConnection());
	}

	[Fact]
	public void GetMainConnection_WhenNameMatchesNoConnection_ShouldThrowAppException()
	{
		// Act & Assert
		Assert.Throws<AppException>(() => Bind(new() { ["MainDbConnectionName"] = "main" }).GetMainConnection());
	}

	[Fact]
	public void GetMainConnection_WhenConfigured_ShouldReturnItWithItsValues()
	{
		// Arrange
		AppSettings settings = Bind(new()
		{
			["MainDbConnectionName"] = "main",
			["DbConnections:main:DbType"] = "PostgreSql",
			["DbConnections:main:ConnectionString"] = "Host=db",
		});

		// Act
		DbConnection connection = settings.GetMainConnection();

		// Assert
		Assert.Equal(DbType.PostgreSql, connection.DbType);
		Assert.Equal("Host=db", connection.ConnectionString);
	}

	[Fact]
	public void GetAuthOptions_WhenSectionIsNotConfigured_ShouldThrowConfigurationException()
	{
		// Act & Assert
		Assert.Throws<ConfigurationException>(() => Bind([]).GetAuthOptions());
	}
}
