namespace Finance.Infrastructure.Sdk.Settings
{
	/// <summary>
	/// Represents a database connection configuration. Unconfigured keys stay <see langword="null"/>;
	/// registering the persistence provider rejects an incomplete connection at startup.
	/// </summary>
	public class DbConnection
	{
		/// <summary>Database engine (required).</summary>
		public virtual DbType? DbType { get; private set; }

		/// <summary>Connection string (required).</summary>
		public virtual string? ConnectionString { get; private set; }
	}
}
