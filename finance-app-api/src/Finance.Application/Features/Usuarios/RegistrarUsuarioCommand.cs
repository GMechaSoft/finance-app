using MediatR;

namespace Finance.Application.Features.Usuarios
{
	public record RegistrarUsuarioCommand : UsuarioDto, IRequest<PerfilUsuarioDto>
	{
		public string ConfirmContrasenia { get; init; }
	}
}
