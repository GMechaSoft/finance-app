using Finance.Domain.Models;

namespace Finance.Application.Features.EntidadesFinancieras;

/// <summary>An entry of the catalog of financial entities, as the API returns it.</summary>
public sealed record EntidadFinancieraDto
{
	/// <summary>Id to send as <c>idEntidadFinanciera</c> of an account.</summary>
	public Guid Id { get; init; }
	/// <summary>Name to show to the user.</summary>
	public required string Nombre { get; init; }
	/// <summary>Bank, digital wallet, cash or other.</summary>
	public TipoEntidadFinanciera Tipo { get; init; }
}
