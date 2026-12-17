using AutoMapper;
using Finance.Domain.Models;

namespace Finance.Application.Features.Categories;

/// <summary>AutoMapper map from <see cref="Category"/> to <see cref="CategoryDto"/>.</summary>
public class CategoryMapProfile : Profile
{
	/// <summary>Registers the map.</summary>
	public CategoryMapProfile()
	{
		CreateMap<Category, CategoryDto>();
	}
}
