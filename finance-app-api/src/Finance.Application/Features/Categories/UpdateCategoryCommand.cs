using MediatR;

namespace Finance.Application.Features.Categories;

/// <summary>Renames a category.</summary>
public sealed record UpdateCategoryCommand : CategoryInput, IRequest<CategoryDto>;
