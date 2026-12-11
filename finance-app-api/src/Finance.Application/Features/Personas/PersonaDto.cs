namespace Finance.Application.Features.Personas;

/// <summary>A stored person, as the API returns it. Optional names are <see langword="null"/> when the person has none.</summary>
public sealed record PersonaDto
{
	/// <summary>Person id, assigned by persistence.</summary>
	public Guid Id { get; init; }
	/// <summary>First name.</summary>
	public required string Nombre { get; init; }
	/// <summary>Middle name; <see langword="null"/> if the person has none.</summary>
	public string? SegundoNombre { get; init; }
	/// <summary>First surname.</summary>
	public required string PrimerApellido { get; init; }
	/// <summary>Second surname; <see langword="null"/> if the person has none.</summary>
	public string? SegundoApellido { get; init; }
}
