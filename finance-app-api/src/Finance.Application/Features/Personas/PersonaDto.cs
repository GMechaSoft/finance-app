namespace Finance.Application.Features.Personas;

/// <summary>A stored person, as the API returns it. Optional names are <see langword="null"/> when the person has none.</summary>
public record PersonaDto
{
	/// <summary>Person id, assigned by persistence.</summary>
	public Guid Id { get; init; }
	/// <summary>First name.</summary>
	public string Nombre { get; init; } = string.Empty;
	/// <summary>Middle name; <see langword="null"/> if the person has none.</summary>
	public string SegundoNombre { get; init; } = string.Empty;
	/// <summary>First surname.</summary>
	public string PrimerApellido { get; init; } = string.Empty;
	/// <summary>Second surname; <see langword="null"/> if the person has none.</summary>
	public string SegundoApellido { get; init; } = string.Empty;
}
