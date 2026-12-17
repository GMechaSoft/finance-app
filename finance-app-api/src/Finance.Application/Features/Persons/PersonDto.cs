namespace Finance.Application.Features.Persons;

/// <summary>A stored person, as the API returns it. Optional names are <see langword="null"/> when the person has none.</summary>
public sealed record PersonDto
{
	/// <summary>Person id, assigned by persistence.</summary>
	public Guid Id { get; init; }
	/// <summary>First name.</summary>
	public required string Name { get; init; }
	/// <summary>Middle name; <see langword="null"/> if the person has none.</summary>
	public string? MiddleName { get; init; }
	/// <summary>First surname.</summary>
	public required string FirstSurname { get; init; }
	/// <summary>Second surname; <see langword="null"/> if the person has none.</summary>
	public string? SecondSurname { get; init; }
}
