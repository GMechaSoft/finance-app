using AutoMapper;
using Clean.Sdk.Application.Handlers;
using Clean.Sdk.Domain.Ports;
using Finance.Application.Dtos;
using Finance.Application.Util;
using Finance.Application.ValidationRules;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;

namespace Finance.Application.Handlers.Usuarios
{
    [AplicacionHandler]
    public sealed class RegistrarUsuarioHandler : Handler
    {
        private IUsuarioService UsuarioService => _usuarioService.Value;
        private readonly Lazy<IUsuarioService> _usuarioService;

        public RegistrarUsuarioHandler(Lazy<IUsuarioService> usuarioService, Lazy<ILoggerService> logger, IMapper mapper) : base(logger, mapper)
        {
            _usuarioService = usuarioService;
        }

        public async Task<UsuarioDto> RegistrarUsuarioAsync(
            RegistrarUsuarioRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var validator = new UsuarioDtoValrul();
            validator.ValidarParaCrearORomper(request);

            // Hash the password BEFORE mapping to domain model
            var hashedPassword = Hasher.ToSha256(request.Contrasenia);
            // Map Request → Domain Model (with hashed password)
            var usuario = Mapper.Map<RegistrarUsuarioRequest, Usuario>(request);
            // Override password with hashed version
            var usuarioConHash = new Usuario(
                usuario.Nombre,
                usuario.NombreUsuario,
                usuario.Email,
                hashedPassword,
                esActivo: true);

            // Delegate to domain service
            var usuarioRegistrado = await UsuarioService.RegistrarUsuarioAsync(usuarioConHash, cancellationToken);

            // Map Domain → DTO (password stripped by AutoMapper reverse map)
            return Mapper.Map<Usuario, UsuarioDto>(usuarioRegistrado);
        }
    }
}
