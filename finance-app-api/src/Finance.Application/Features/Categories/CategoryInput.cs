namespace Finance.Application.Features.Categories;

/// <summary>Data of a category received from the client. Any field may be missing: the validators and the domain report it.</summary>
public abstract record CategoryInput
{
	/// <summary>Id; only used to update (the route sets it), ignored on create.</summary>
	public Guid Id { get; init; }
	/// <summary>Name (required).</summary>
	public string? Name { get; init; }
}
