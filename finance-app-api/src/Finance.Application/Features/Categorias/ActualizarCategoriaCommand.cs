using MediatR;

namespace Finance.Application.Features.Categorias;

/// <summary>Renames a category.</summary>
public sealed record ActualizarCategoriaCommand : DatosCategoria, IRequest<CategoriaDto>;
