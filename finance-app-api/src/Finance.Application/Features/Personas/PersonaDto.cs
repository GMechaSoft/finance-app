namespace Finance.Application.Features.Personas;

public record PersonaDto
{
	public Guid Id { get; init; }
	public string Nombre { get; init; } = string.Empty;
	public string SegundoNombre { get; init; } = string.Empty;
	public string PrimerApellido { get; init; } = string.Empty;
	public string SegundoApellido { get; init; } = string.Empty;
}
