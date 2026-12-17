using MediatR;

namespace Finance.Application.Features.Categories;

/// <summary>Creates a category of the authenticated user.</summary>
public sealed record CreateCategoryCommand : CategoryInput, IRequest<CategoryDto>;
