namespace Finance.Domain.Sdk.Exceptions
{
	/// <summary>
	/// Exception thrown when the caller is not authenticated: wrong credentials, an inactive account
	/// or a request without a valid identity. The API maps it to 401.
	/// </summary>
	public class UnauthorizedException : AppException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="UnauthorizedException"/> class with a specified error message.
		/// </summary>
		/// <param name="message">The message that describes the failure. It must not tell which credential was wrong.</param>
		public UnauthorizedException(string message)
			: base(message)
		{
		}
	}
}
