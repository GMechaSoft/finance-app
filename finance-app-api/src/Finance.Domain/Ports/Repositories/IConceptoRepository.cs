using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>A concept belongs to the user that owns its category. Lists come ordered by name.</remarks>
	public interface IConceptoRepository : IRepository<Concepto>, IRepositorioPorUsuario<Concepto>
	{
		/// <summary>Gets the concepts of a category.</summary>
		Task<Concepto[]> ObtenerPorCategoriaIdAsync(Guid categoriaId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether another one of the same category has that name, ignoring case.</summary>
		/// <param name="categoriaId">The category.</param>
		/// <param name="nombre">The name to look for.</param>
		/// <param name="idExcluido">The one being renamed; <see cref="Guid.Empty"/> for a new one.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task<bool> ExisteNombreAsync(Guid categoriaId, string nombre, Guid idExcluido, CancellationToken cancellationToken = default);
	}
}
