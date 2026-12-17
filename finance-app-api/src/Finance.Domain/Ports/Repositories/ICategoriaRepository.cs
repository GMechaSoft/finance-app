using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>Lists come ordered by name.</remarks>
	public interface ICategoriaRepository : IRepository<Categoria>, IRepositorioPorUsuario<Categoria>
	{
		/// <summary>Tells whether another one of the same user has that name, ignoring case.</summary>
		/// <param name="usuarioId">The user.</param>
		/// <param name="nombre">The name to look for.</param>
		/// <param name="idExcluido">The one being renamed; <see cref="Guid.Empty"/> for a new one.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task<bool> ExisteNombreAsync(Guid usuarioId, string nombre, Guid idExcluido, CancellationToken cancellationToken = default);
	}
}
