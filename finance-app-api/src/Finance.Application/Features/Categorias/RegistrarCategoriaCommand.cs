using MediatR;

namespace Finance.Application.Features.Categorias;

/// <summary>Creates a category of the authenticated user.</summary>
public sealed record RegistrarCategoriaCommand : DatosCategoria, IRequest<CategoriaDto>;
