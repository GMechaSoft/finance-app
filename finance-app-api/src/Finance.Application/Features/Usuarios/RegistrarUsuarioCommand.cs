using MediatR;

namespace Finance.Application.Features.Usuarios
{
	public record RegistrarUsuarioCommand : UsuarioDto, IRequest<UsuarioDto>
	{
		public string ConfirmContrasenia { get; init; }
	}
}
