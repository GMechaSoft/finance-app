namespace Finance.Application.Features.Usuarios;

/// <summary>Minimum data of a user that the client may see. It never carries the password.</summary>
public sealed record PerfilUsuarioDto
{
	public Guid Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public string UserName { get; init; } = string.Empty;
	public string Email { get; init; } = string.Empty;
}
