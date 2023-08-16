using FluentValidation.Results;
using System.Runtime.Serialization;

namespace Gbso.Finanzas.Application.Exceptiones
{
	internal sealed class ValidationRuleException : Exception
	{
		public ValidationRuleException()
		{
		}

		public ValidationRuleException(string? mensaje) : base(mensaje)
		{
		}

		public ValidationRuleException(string? mensaje, Exception? innerException) : base(mensaje, innerException)
		{
		}

		public ValidationRuleException(string? mensaje, params ValidationResult[] validaciones) : base(mensaje)
		{

		}

		public ValidationRuleException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}