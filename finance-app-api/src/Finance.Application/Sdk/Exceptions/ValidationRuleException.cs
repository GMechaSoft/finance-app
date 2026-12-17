using FluentValidation.Results;
using System.Runtime.Serialization;

namespace Finance.Application.Sdk.Exceptions
{
	internal sealed class ValidationRuleException : Exception
	{
		public ValidationRuleException()
		{
		}

		public ValidationRuleException(string? message) : base(message)
		{
		}

		public ValidationRuleException(string? message, Exception? innerException) : base(message, innerException)
		{
		}

		public ValidationRuleException(string? message, params ValidationResult[] validations) : base(message)
		{

		}

		public ValidationRuleException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}