namespace Finance.Application.Sdk.Exceptions
{
	internal sealed class HandledException : Exception
	{
		public HandledException()
		{
		}

		public HandledException(string? message) : base(message)
		{
		}

		public HandledException(string? message, Exception? innerException) : base(message, innerException)
		{
		}
	}
}
