using Microsoft.Data.SqlClient;

namespace Finance.Data.Dapper.MSSQL.Sdk
{
	/// <summary>
	/// Crea conexiones de SQL Server con la cadena de conexión configurada.
	/// </summary>
	internal sealed class SqlConnectionFactory
	{
		private readonly string _connectionString;

		public SqlConnectionFactory(string connectionString)
		{
			if (string.IsNullOrWhiteSpace(connectionString))
				throw new ArgumentException("La cadena de conexión de Dapper no puede estar vacía", nameof(connectionString));
			_connectionString = connectionString;
		}

		public SqlConnection Create() => new SqlConnection(_connectionString);
	}
}
