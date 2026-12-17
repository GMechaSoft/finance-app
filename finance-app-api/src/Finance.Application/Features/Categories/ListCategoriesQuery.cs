using MediatR;

namespace Finance.Application.Features.Categories;

/// <summary>Gets every category of the authenticated user, active or not. Ordered by name.</summary>
public sealed record ListCategoriesQuery : IRequest<CategoryDto[]>;
