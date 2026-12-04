using MediatR;

namespace Finance.Application.Features.Usuarios;

/// <summary>Checks the credentials of a user and issues an access token.</summary>
public sealed record IniciarSesionCommand : IRequest<SesionDto>
{
	/// <summary>User name or email, in any case.</summary>
	public string Identificador { get; init; } = string.Empty;

	/// <summary>The plaintext password.</summary>
	public string Contrasenia { get; init; } = string.Empty;
}
