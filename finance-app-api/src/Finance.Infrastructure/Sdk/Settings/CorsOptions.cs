namespace Finance.Infrastructure.Sdk.Settings
{
	/// <summary>
	/// Represents CORS configuration options. <see cref="Name"/> and <see cref="Origin"/> are required for each
	/// policy; unconfigured keys stay <see langword="null"/>.
	/// </summary>
	public class CorsOptions
	{
		/// <summary>Name of the CORS policy (required).</summary>
		public string? Name { get; private set; }

		/// <summary>Allowed origin for the CORS policy (required).</summary>
		public string? Origin { get; private set; }

		/// <summary>Allowed HTTP methods; any method when not configured.</summary>
		public string[]? Methods { get; private set; }
	}
}
