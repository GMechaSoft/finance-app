namespace Gbso.Finanzas.Infrastructure.Setting
{
	public class AppSettings
	{
		public DbType DbType { get; set; }
		public Dictionary<string, string> ConnectionStrings { get; set; }
		public AuthOptions AuthOptions { get; set; }
		public CorsOptions[] AllowCors { get; set; }
		public Environments Environments { get; set; }

		public AppSettings()
		{
			ConnectionStrings = new Dictionary<string, string>();
			AuthOptions = new AuthOptions();
			AllowCors = Array.Empty<CorsOptions>();
			Environments = new Environments();
		}

		public string? GetConnectionString(string connection)
		{
			return ConnectionStrings[connection];
		}
	}
}
