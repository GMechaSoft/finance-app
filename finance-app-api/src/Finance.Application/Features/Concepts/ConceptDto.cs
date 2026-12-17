namespace Finance.Application.Features.Concepts;

/// <summary>A stored concept, as the API returns it.</summary>
public sealed record ConceptDto
{
	/// <summary>Id, assigned by persistence.</summary>
	public Guid Id { get; init; }
	/// <summary>Category it belongs to.</summary>
	public Guid CategoryId { get; init; }
	/// <summary>Name.</summary>
	public required string Name { get; init; }
	/// <summary>Whether it can be chosen for a note.</summary>
	public bool IsActive { get; init; }
}
