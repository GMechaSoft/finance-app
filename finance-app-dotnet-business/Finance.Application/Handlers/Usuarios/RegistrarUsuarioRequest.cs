using Finance.Application.Dtos;

namespace Finance.Application.Handlers.Usuarios
{
    public record RegistrarUsuarioRequest : UsuarioDto
    {
        public string ConfirmContrasenia { get; init; }

        public RegistrarUsuarioRequest(Guid id, string name, string userName, string email, string contrasenia, string confirmContrasenia)
        : base(id, name, userName, email, contrasenia)
        {
            ConfirmContrasenia = confirmContrasenia;
        }
    }
}
