using FluentValidation;

namespace Finance.Application.Sdk.Validations;

/// <summary>
/// Helpers to run a validator the way every handler does.
/// </summary>
public static class ValidatorExtensions
{
	/// <summary>
	/// Validates <paramref name="instance"/> with the given rule set and throws when it fails.
	/// Rules outside the rule set do not run.
	/// </summary>
	/// <exception cref="ValidationException">The instance does not pass the rule set.</exception>
	public static Task ValidateAndThrowAsync<T>(this IValidator<T> validator, T instance, string ruleSet, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(validator);
		ArgumentNullException.ThrowIfNull(instance);
		return validator.ValidateAsync(instance, options =>
		{
			options.IncludeRuleSets(ruleSet);
			options.ThrowOnFailures();
		}, cancellationToken);
	}
}
