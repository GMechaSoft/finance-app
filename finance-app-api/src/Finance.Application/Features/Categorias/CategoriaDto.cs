namespace Finance.Application.Features.Categorias;

/// <summary>A stored category, as the API returns it.</summary>
public sealed record CategoriaDto
{
	/// <summary>Id, assigned by persistence.</summary>
	public Guid Id { get; init; }
	/// <summary>Name.</summary>
	public required string Nombre { get; init; }
	/// <summary>Whether it can be chosen for a note.</summary>
	public bool EsActiva { get; init; }
}
