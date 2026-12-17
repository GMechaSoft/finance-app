using MediatR;

namespace Finance.Application.Features.Categories;

/// <summary>Deletes a category without notes.</summary>
public sealed record DeleteCategoryCommand(Guid Id) : IRequest;
