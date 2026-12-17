using MediatR;

namespace Finance.Application.Features.Categorias;

/// <summary>Activates or deactivates a category.</summary>
public sealed record CambiarEstadoCategoriaCommand(Guid Id, bool Activar) : IRequest<CategoriaDto>;
