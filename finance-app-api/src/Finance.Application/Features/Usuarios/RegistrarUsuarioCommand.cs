using MediatR;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>Registers a user. The handler hashes the plaintext password before it reaches the domain.</summary>
	public sealed record RegistrarUsuarioCommand : UsuarioDto, IRequest<PerfilUsuarioDto>
	{
		/// <summary>Repeats <see cref="UsuarioDto.Contrasenia"/>; both must match.</summary>
		public string? ConfirmContrasenia { get; init; }
	}
}
