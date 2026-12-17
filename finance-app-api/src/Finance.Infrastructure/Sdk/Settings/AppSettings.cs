using Finance.Domain.Sdk.Attributes;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Resources;
using Finance.Infrastructure.Sdk.Exceptions;

namespace Finance.Infrastructure.Sdk.Settings
{
	/// <summary>
	/// Represents the application settings, bound from configuration. A section or key that is not configured
	/// stays <see langword="null"/>; the <c>Get…</c> methods report it when the setting is actually needed.
	/// </summary>
	[AppSettingProvider()]
	public class AppSettings
	{
		/// <summary>Name of the main database connection, a key of <see cref="DbConnections"/>.</summary>
		public string? MainDbConnectionName { get; private set; }

		/// <summary>Database connections by name.</summary>
		public Dictionary<string, DbConnection>? DbConnections { get; private set; }

		/// <summary>Authentication options; required to start the API.</summary>
		public AuthOptions? AuthOptions { get; private set; }

		/// <summary>CORS policies; <see langword="null"/> when none is configured.</summary>
		public CorsPolicySettings[]? AllowCors { get; private set; }

		/// <summary>The CORS policies to register: none when the section is not configured.</summary>
		public IReadOnlyList<CorsPolicySettings> CorsPolicies => AllowCors ?? [];

		/// <summary>Gets the connection named by <see cref="MainDbConnectionName"/>.</summary>
		/// <exception cref="ConfigurationException"><see cref="MainDbConnectionName"/> is not configured.</exception>
		/// <exception cref="AppException">No connection has that name.</exception>
		public DbConnection GetMainConnection()
			=> GetConnection(RequiredSetting.Get(MainDbConnectionName, nameof(MainDbConnectionName)));

		/// <summary>
		/// Gets a database connection by its name.
		/// </summary>
		/// <param name="name">The name of the database connection.</param>
		/// <returns>The <see cref="DbConnection"/> with the specified name.</returns>
		/// <exception cref="AppException">Thrown when a database connection with the specified name is not found.</exception>
		public DbConnection GetConnection(string name)
		{
			if (DbConnections is not null && DbConnections.TryGetValue(name, out DbConnection? connection))
				return connection;
			throw new AppException(string.Format(Messages.DbConnectionNotFound, name));
		}

		/// <summary>Gets the authentication options.</summary>
		/// <exception cref="ConfigurationException">The <c>AuthOptions</c> section is not configured.</exception>
		public AuthOptions GetAuthOptions()
			=> AuthOptions ?? throw new ConfigurationException($"Settings section '{nameof(AuthOptions)}' is required.");
	}
}
