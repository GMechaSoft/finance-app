using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>User use cases: registration, authentication and lookup.</summary>
	public interface IUserService
	{
		/// <summary>
		/// Registers a new user: checks that the user name and email are not taken and stores it
		/// together with its initial categories (<see cref="Category.InitialNames"/>).
		/// </summary>
		/// <param name="user">The user, whose password is already hashed.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The stored user, with its id.</returns>
		/// <exception cref="ConflictException">When the user name or email already exists.</exception>
		Task<User> RegisterUserAsync(User user, CancellationToken cancellationToken = default);

		/// <summary>
		/// Checks the credentials of a user.
		/// </summary>
		/// <param name="identifier">User name or email, in any case; missing means the credentials are invalid.</param>
		/// <param name="password">The plaintext password; missing means the credentials are invalid.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The authenticated user.</returns>
		/// <exception cref="UnauthorizedException">
		/// The user does not exist, is inactive or the password is wrong. The message is the same in every case.
		/// </exception>
		Task<User> AuthenticateAsync(string? identifier, string? password, CancellationToken cancellationToken = default);

		/// <summary>Gets a user.</summary>
		/// <exception cref="NotFoundException">The user does not exist.</exception>
		Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	}
}
