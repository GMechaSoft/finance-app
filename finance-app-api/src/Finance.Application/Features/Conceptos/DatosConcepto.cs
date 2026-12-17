namespace Finance.Application.Features.Conceptos;

/// <summary>Data of a concept received from the client. Any field may be missing: the validators and the domain report it.</summary>
public abstract record DatosConcepto
{
	/// <summary>Id; only used to update (the route sets it), ignored on create.</summary>
	public Guid Id { get; init; }
	/// <summary>Name (required).</summary>
	public string? Nombre { get; init; }
	/// <summary>Category it belongs to (required on create); ignored on update, a concept never changes its category.</summary>
	public Guid? CategoriaId { get; init; }
}
