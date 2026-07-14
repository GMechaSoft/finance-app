using Finance.Application.Dtos;

namespace Finance.Application.Handlers.Usuarios
{
    public record RegistrarUsuarioRequest : UsuarioDto
    {
        public string ConfirmContrasenia { get; init; } = string.Empty;

        public RegistrarUsuarioRequest() : base()
        {
        }
    }
}
