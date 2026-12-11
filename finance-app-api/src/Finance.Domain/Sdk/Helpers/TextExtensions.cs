namespace Finance.Domain.Sdk.Helpers
{
	/// <summary>Normalization of text that arrives from outside the domain.</summary>
	public static class TextExtensions
	{
		/// <summary>
		/// Trims the text; blank text counts as missing, so it becomes <see langword="null"/>.
		/// There is a single way to say "no value": <see langword="null"/>, never an empty string.
		/// </summary>
		public static string? TrimToNull(this string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}
}
