namespace Finance.Application.Features.Usuarios;

/// <summary>Minimum data of a user that the client may see. It never carries the password.</summary>
public sealed record PerfilUsuarioDto
{
	/// <summary>User id.</summary>
	public Guid Id { get; init; }
	/// <summary>Display name.</summary>
	public required string Name { get; init; }
	/// <summary>User name; it never contains '@'.</summary>
	public required string UserName { get; init; }
	/// <summary>Email address.</summary>
	public required string Email { get; init; }
}
