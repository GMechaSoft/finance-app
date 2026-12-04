using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	public interface IUsuarioRepository : IRepository<Usuario>
	{
		/// <summary>
		/// Gets the user whose user name or email equals <paramref name="identificador"/>, already normalized
		/// with <see cref="Usuario.NormalizarIdentificador"/>; <see langword="null"/> if there is none.
		/// </summary>
		Task<Usuario?> ObtenerPorIdentificadorAsync(string identificador, CancellationToken cancellationToken = default);
		Task HabilitarAsync(Guid id, CancellationToken cancellationToken = default);
		Task DeshabilitarAsync(Guid id, CancellationToken cancellationToken = default);
		Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default);
		Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default);
	}
}
