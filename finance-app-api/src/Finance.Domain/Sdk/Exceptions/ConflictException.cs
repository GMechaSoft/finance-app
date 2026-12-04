namespace Finance.Domain.Sdk.Exceptions
{
	/// <summary>
	/// Exception thrown when a request conflicts with the current state of a resource,
	/// such as a duplicate unique value or deleting a resource that others depend on.
	/// </summary>
	public class ConflictException : AppException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="ConflictException"/> class with a specified error message.
		/// </summary>
		/// <param name="message">The message that describes the conflict.</param>
		public ConflictException(string message)
			: base(message)
		{
		}
	}
}
