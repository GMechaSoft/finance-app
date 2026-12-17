using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>User use cases: registration, authentication and lookup.</summary>
	public interface IUsuarioService
	{
		/// <summary>
		/// Registers a new user: checks that the user name and email are not taken and stores it
		/// together with its initial categories (<see cref="Categoria.NombresIniciales"/>).
		/// </summary>
		/// <param name="usuario">The user, whose password is already hashed.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The stored user, with its id.</returns>
		/// <exception cref="ConflictException">When the user name or email already exists.</exception>
		Task<Usuario> RegistrarUsuarioAsync(Usuario usuario, CancellationToken cancellationToken = default);

		/// <summary>
		/// Checks the credentials of a user.
		/// </summary>
		/// <param name="identificador">User name or email, in any case; missing means the credentials are invalid.</param>
		/// <param name="contrasenia">The plaintext password; missing means the credentials are invalid.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The authenticated user.</returns>
		/// <exception cref="UnauthorizedException">
		/// The user does not exist, is inactive or the password is wrong. The message is the same in every case.
		/// </exception>
		Task<Usuario> AutenticarAsync(string? identificador, string? contrasenia, CancellationToken cancellationToken = default);

		/// <summary>Gets a user.</summary>
		/// <exception cref="NotFoundException">The user does not exist.</exception>
		Task<Usuario> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
	}
}
