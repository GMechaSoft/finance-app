using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categories;

internal sealed class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
	private readonly ICategoryService _categoryService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public UpdateCategoryCommandHandler(ICategoryService categoryService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_categoryService = categoryService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<CategoryDto> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
	{
		await new CategoryValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);
		return _mapper.Map<CategoryDto>(await _categoryService.UpdateAsync(_currentUser.UserId, command.Id, command.Name, cancellationToken));
	}
}
