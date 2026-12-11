using System.Runtime.CompilerServices;

namespace Finance.Domain.Sdk.Validations
{
	/// <summary>
	/// Reads values that a <see cref="ValidationSet"/> already checked as present, so a model can assign a nullable
	/// input to a non-nullable property without suppressing the compiler. If the check was skipped, it throws
	/// instead of storing <see langword="null"/>: that is a bug in the caller, not bad input.
	/// </summary>
	public static class Validated
	{
		/// <summary>Returns a reference value that was validated as required.</summary>
		/// <exception cref="InvalidOperationException">The value is <see langword="null"/>: it was not validated first.</exception>
		public static T Required<T>(T? value, [CallerArgumentExpression(nameof(value))] string? expression = null) where T : class
			=> value ?? throw NotValidated(expression);

		/// <summary>Returns a value-type value that was validated as required.</summary>
		/// <exception cref="InvalidOperationException">The value is <see langword="null"/>: it was not validated first.</exception>
		public static T Required<T>(T? value, [CallerArgumentExpression(nameof(value))] string? expression = null) where T : struct
			=> value ?? throw NotValidated(expression);

		private static InvalidOperationException NotValidated(string? expression)
			=> new($"'{expression}' is null: it must be validated as required before it is read.");
	}
}
