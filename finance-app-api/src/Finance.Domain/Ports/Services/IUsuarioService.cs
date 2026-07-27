using Finance.Domain.Models;

namespace Finance.Domain.Ports.Services
{
	public interface IUsuarioService
	{
		/// <summary>
		/// Registers a new user. Hashes the password, validates uniqueness,
		/// and persists the user via the repository.
		/// </summary>
		/// <param name="usuario">The user domain model with plaintext password.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		/// <returns>The persisted user with hashed password.</returns>
		/// <exception cref="InvalidOperationException">When username or email already exists.</exception>
		Task<Usuario> RegistrarUsuarioAsync(Usuario usuario, CancellationToken cancellationToken = default);
	}
}
