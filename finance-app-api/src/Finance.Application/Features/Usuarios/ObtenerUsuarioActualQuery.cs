using MediatR;

namespace Finance.Application.Features.Usuarios;

/// <summary>Gets the profile of the authenticated user.</summary>
public sealed record ObtenerUsuarioActualQuery : IRequest<PerfilUsuarioDto>;
