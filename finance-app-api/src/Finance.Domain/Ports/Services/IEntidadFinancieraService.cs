using Finance.Domain.Models;

namespace Finance.Domain.Ports.Services
{
	/// <summary>Use cases of the catalog of <see cref="EntidadFinanciera"/>, shared by every user.</summary>
	public interface IEntidadFinancieraService
	{
		/// <summary>Gets the whole catalog, ordered by type and then by name.</summary>
		Task<EntidadFinanciera[]> ListarAsync(CancellationToken cancellationToken = default);
	}
}
