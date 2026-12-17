using Microsoft.Data.SqlClient;

namespace Finance.Data.Dapper.MSSQL.Sdk
{
	/// <summary>
	/// Creates SQL Server connections with the configured connection string.
	/// </summary>
	internal sealed class SqlConnectionFactory
	{
		private readonly string _connectionString;

		public SqlConnectionFactory(string connectionString)
		{
			if (string.IsNullOrWhiteSpace(connectionString))
				throw new ArgumentException("The Dapper connection string cannot be empty", nameof(connectionString));
			_connectionString = connectionString;
		}

		public SqlConnection Create() => new SqlConnection(_connectionString);
	}
}
