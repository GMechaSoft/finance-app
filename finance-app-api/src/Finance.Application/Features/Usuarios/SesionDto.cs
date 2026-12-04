namespace Finance.Application.Features.Usuarios;

/// <summary>A started session: the access token and the user it belongs to.</summary>
public sealed record SesionDto
{
	/// <summary>Access token, to send as <c>Authorization: Bearer {Token}</c>.</summary>
	public string Token { get; init; } = string.Empty;

	/// <summary>When the token expires, in UTC.</summary>
	public DateTime ExpiraEn { get; init; }

	/// <summary>The authenticated user, without the password.</summary>
	public PerfilUsuarioDto Usuario { get; init; } = new();
}
