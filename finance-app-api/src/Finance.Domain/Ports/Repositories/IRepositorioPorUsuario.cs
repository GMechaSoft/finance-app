using Finance.Domain.Sdk.Model;

namespace Finance.Domain.Ports.Repositories
{
	/// <summary>
	/// Lookups restricted to the data a user owns. A record of another user is treated as missing,
	/// so a caller can never tell whether someone else's id exists.
	/// </summary>
	/// <typeparam name="TModel">The domain model.</typeparam>
	public interface IRepositorioPorUsuario<TModel>
		where TModel : class, IDomainModel
	{
		/// <summary>Gets a record by id if it belongs to the user; <see langword="null"/> otherwise.</summary>
		Task<TModel?> ObtenerDelUsuarioAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Gets every record of the user.</summary>
		Task<TModel[]> ListarDelUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
	}
}
