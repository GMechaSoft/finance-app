using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categories;

internal sealed class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
	private readonly ICategoryService _categoryService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public CreateCategoryCommandHandler(ICategoryService categoryService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_categoryService = categoryService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<CategoryDto> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
	{
		await new CategoryValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		// The owner comes from the session, not from the request.
		var category = new Category(_currentUser.UserId, command.Name);
		return _mapper.Map<CategoryDto>(await _categoryService.CreateAsync(category, cancellationToken));
	}
}
