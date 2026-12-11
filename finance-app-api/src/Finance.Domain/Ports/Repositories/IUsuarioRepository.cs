using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <summary>Persistence port of users.</summary>
	public interface IUsuarioRepository : IRepository<Usuario>
	{
		/// <summary>
		/// Gets the user whose user name or email equals <paramref name="identificador"/>, already normalized
		/// with <see cref="Usuario.NormalizarIdentificador"/>; <see langword="null"/> if there is none.
		/// </summary>
		Task<Usuario?> ObtenerPorIdentificadorAsync(string identificador, CancellationToken cancellationToken = default);
		/// <summary>Activates the user and stores the change.</summary>
		Task HabilitarAsync(Guid id, CancellationToken cancellationToken = default);
		/// <summary>Deactivates the user and stores the change.</summary>
		Task DeshabilitarAsync(Guid id, CancellationToken cancellationToken = default);
		/// <summary>Whether a user with <paramref name="nombreUsuario"/> exists.</summary>
		Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default);
		/// <summary>Whether a user with <paramref name="email"/> exists.</summary>
		Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default);
	}
}
