using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Sdk.Ports.Providers
{
	/// <summary>
	/// Identity of the user who makes the current request.
	/// </summary>
	public interface ICurrentUserProvider
	{
		/// <summary>
		/// Gets the id of the authenticated user.
		/// </summary>
		/// <exception cref="UnauthorizedException">The request has no authenticated user.</exception>
		Guid UserId { get; }
	}
}
