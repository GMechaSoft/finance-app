namespace Finance.Application.Features.Usuarios;

/// <summary>Minimum data of a user that the client may see. It never carries the password.</summary>
public sealed record PerfilUsuarioDto
{
	/// <summary>User id.</summary>
	public Guid Id { get; init; }
	/// <summary>Display name.</summary>
	public string Name { get; init; } = string.Empty;
	/// <summary>User name; it never contains '@'.</summary>
	public string UserName { get; init; } = string.Empty;
	/// <summary>Email address.</summary>
	public string Email { get; init; } = string.Empty;
}
