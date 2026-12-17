using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categories;

internal sealed class ListCategoriesQueryHandler : IRequestHandler<ListCategoriesQuery, CategoryDto[]>
{
	private readonly ICategoryService _categoryService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public ListCategoriesQueryHandler(ICategoryService categoryService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_categoryService = categoryService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<CategoryDto[]> Handle(ListCategoriesQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<CategoryDto[]>(await _categoryService.ListAsync(_currentUser.UserId, cancellationToken));
}
