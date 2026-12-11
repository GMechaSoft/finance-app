using Finance.Infrastructure.Sdk.Exceptions;

namespace Finance.Infrastructure.Sdk.Settings
{
	/// <summary>
	/// Reads settings that must be configured. A missing setting stays <see langword="null"/> after binding;
	/// it is reported here, at startup, instead of being replaced by an empty default.
	/// </summary>
	internal static class RequiredSetting
	{
		/// <summary>Returns the text setting; blank counts as missing.</summary>
		/// <param name="value">The bound value.</param>
		/// <param name="key">The configuration key, for the message (e.g. <c>AuthOptions:Issuer</c>).</param>
		/// <exception cref="ConfigurationException">The setting is missing or blank.</exception>
		public static string Get(string? value, string key)
			=> string.IsNullOrWhiteSpace(value) ? throw new ConfigurationException($"Setting '{key}' is required.") : value;

		/// <summary>Returns the setting.</summary>
		/// <param name="value">The bound value.</param>
		/// <param name="key">The configuration key, for the message.</param>
		/// <exception cref="ConfigurationException">The setting is missing.</exception>
		public static T Get<T>(T? value, string key) where T : struct
			=> value ?? throw new ConfigurationException($"Setting '{key}' is required.");
	}
}
