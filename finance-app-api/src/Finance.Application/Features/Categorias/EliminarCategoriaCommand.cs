using MediatR;

namespace Finance.Application.Features.Categorias;

/// <summary>Deletes a category without notes.</summary>
public sealed record EliminarCategoriaCommand(Guid Id) : IRequest;
