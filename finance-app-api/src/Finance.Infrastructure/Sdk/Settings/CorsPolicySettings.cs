namespace Finance.Infrastructure.Sdk.Settings
{
	/// <summary>
	/// One <c>AllowCors</c> entry: the CORS policy for a single origin. <see cref="Name"/> and <see cref="Origin"/>
	/// are required; unconfigured keys stay <see langword="null"/>. Not named <c>CorsOptions</c>, which ASP.NET Core
	/// already defines in <c>Microsoft.AspNetCore.Cors.Infrastructure</c>.
	/// </summary>
	public class CorsPolicySettings
	{
		/// <summary>Name of the CORS policy (required).</summary>
		public string? Name { get; private set; }

		/// <summary>Allowed origin for the CORS policy (required).</summary>
		public string? Origin { get; private set; }

		/// <summary>Allowed HTTP methods; any method when not configured.</summary>
		public string[]? Methods { get; private set; }
	}
}
