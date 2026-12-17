using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categories;

internal sealed class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
{
	private readonly ICategoryService _categoryService;
	private readonly ICurrentUserProvider _currentUser;

	public DeleteCategoryCommandHandler(ICategoryService categoryService, ICurrentUserProvider currentUser)
	{
		_categoryService = categoryService;
		_currentUser = currentUser;
	}

	public Task Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
		=> _categoryService.DeleteAsync(_currentUser.UserId, command.Id, cancellationToken);
}
