using MediatR;

namespace Finance.Application.Features.Categories;

/// <summary>Activates or deactivates a category.</summary>
public sealed record ChangeCategoryStatusCommand(Guid Id, bool Activate) : IRequest<CategoryDto>;
