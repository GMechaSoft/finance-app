namespace Finance.Application.Features.Personas;

/// <summary>
/// Person data received from the client. Any field may be missing (<see langword="null"/>): the validators and
/// the domain report which ones are required, instead of the request carrying made-up defaults.
/// </summary>
public abstract record DatosPersona
{
	/// <summary>Person id; only used to update (the route sets it), ignored on create.</summary>
	public Guid Id { get; init; }
	/// <summary>First name (required).</summary>
	public string? Nombre { get; init; }
	/// <summary>Middle name (optional).</summary>
	public string? SegundoNombre { get; init; }
	/// <summary>First surname (required).</summary>
	public string? PrimerApellido { get; init; }
	/// <summary>Second surname (optional).</summary>
	public string? SegundoApellido { get; init; }
}
