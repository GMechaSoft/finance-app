namespace Finance.Application.Features.Conceptos;

/// <summary>A stored concept, as the API returns it.</summary>
public sealed record ConceptoDto
{
	/// <summary>Id, assigned by persistence.</summary>
	public Guid Id { get; init; }
	/// <summary>Category it belongs to.</summary>
	public Guid CategoriaId { get; init; }
	/// <summary>Name.</summary>
	public required string Nombre { get; init; }
	/// <summary>Whether it can be chosen for a note.</summary>
	public bool EsActivo { get; init; }
}
