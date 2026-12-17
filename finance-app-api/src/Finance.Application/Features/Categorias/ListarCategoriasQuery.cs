using MediatR;

namespace Finance.Application.Features.Categorias;

/// <summary>Gets every category of the authenticated user, active or not. Ordered by name.</summary>
public sealed record ListarCategoriasQuery : IRequest<CategoriaDto[]>;
