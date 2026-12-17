using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categories;

internal sealed class ChangeCategoryStatusCommandHandler : IRequestHandler<ChangeCategoryStatusCommand, CategoryDto>
{
	private readonly ICategoryService _categoryService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public ChangeCategoryStatusCommandHandler(ICategoryService categoryService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_categoryService = categoryService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<CategoryDto> Handle(ChangeCategoryStatusCommand command, CancellationToken cancellationToken)
		=> _mapper.Map<CategoryDto>(await _categoryService.ChangeStatusAsync(_currentUser.UserId, command.Id, command.Activate, cancellationToken));
}
